# Phase 1 Design: Data Model & Entities

**Date**: 2026-03-01  
**Feature**: [spec.md](./spec.md) | **Plan**: [plan.md](./plan.md) | **Research**: [research.md](./research.md)

## Overview

Define los modelos de datos y estructuras que usarán los tests de validación arquitectónica. Estos modelos representan las reglas arquitectónicas y cómo se validan contra los proyectos.

## Core Entities

### 1. ArchitectureRule

**Purpose**: Define una regla de arquitectura que debe validarse

**Definition**:
```
ArchitectureRule {
  string RuleName                    // Identificador único: "DomainNoInfra", "AppNoInfra"
  string Description                 // Descripción legible: "Domain layer must not reference Infrastructure"
  string[] ForbiddenTargets          // Proyectos que NO pueden ser referenciados: ["Infrastructure"]
  string[] AppliedToProjects         // Proyectos a los que se aplica: ["Domain", "Application"]
  string ReferenceDocumentation      // URL/ruta a documentación: "/DEVELOPMENT_GUIDE.md#architecture"
  DateTime CreatedDate               // Cuándo se creó la regla
  string Rationale                   // **WHY** esta regla existe
}
```

**Examples**:
- RuleName: "Domain.NoInfrastructure"
- AppliedToProjects: ["Domain"]  
- ForbiddenTargets: ["Infrastructure"]

- RuleName: "Application.NoInfrastructure"
- AppliedToProjects: ["Application"]
- ForbiddenTargets: ["Infrastructure"]

**Relationships**:
- Una ArchitectureRule se valida contra muchos ProjectReferences

---

### 2. ProjectReference

**Purpose**: Representa una referencia explícita de un proyecto .NET a otro

**Definition**:
```
ProjectReference {
  string SourceProjectName           // Proyecto que contiene la referencia: "PruebaProyecto.Domain"
  string SourceProjectFile           // Path al .csproj: "src/PruebaProyecto.Domain/..."
  string TargetProjectName           // Proyecto referenciado: "PruebaProyecto.Infrastructure"
  string TargetProjectFile           // Path al .csproj dell target
  string ReferencePath               // Ruta en el XML: `<ProjectReference Include="..." />`
  bool IsValid                       // ¿Cumple con todas las reglas?
  string ValidationError             // Mensaje de error si IsValid=false
}
```

**Validation**:
- IsValid = SourceProjectName no viola ninguna ArchitectureRule respecto a TargetProjectName

**Relationships**:
- Tiene muchos para ProjectDependency

---

### 3. ProjectDependencyValidation

**Purpose**: Resultado de validar todos los proyectos contra todas las reglas

**Definition**:
```
ProjectDependencyValidation {
  string ProjectFile                 // Path al .csproj validado
  DateTime ValidatedAt               // Timestamp de validación
  ProjectReference[] ReferencesToProjects  // Todas las referencias encontradas
  ArchitectureViolation[] Violations // Reglas violadas (puede estar vacío)
  bool IsCompliant                   // ¿Cumple arquitectura?: true si Violations.Count == 0
  string DiagnosticsMessage          // Resumen de validación para logs/output
}
```

**Example Output** (cuando pasa):
```
Validated: Domain (05 refs) ✓ COMPLIANT
Validated: Application (03 refs) ✓ COMPLIANT
```

**Example Output** (cuando falla):
```
Validated: Domain (05 refs) ✗ VIOLATION DETECTED
  - References Infrastructure at line 42
```

---

### 4. ArchitectureViolation

**Purpose**: Representa una regla arquitectónica violada

**Definition**:
```
ArchitectureViolation {
  string ViolatedRuleName            // Qué regla se violó: "Domain.NoInfrastructure"
  string SourceProject               // Quién violó: "Domain"
  string BadReference                // Referencia prohibida: "Infrastructure"
  string CsprojPath                  // Dónde violó: "src/PruebaProyecto.Domain/..."
  int LineNumber                     // Número de línea en .csproj (aproximado)
  string Reason                      // Por qué es un problema (de ArchitectureRule.Rationale)
  string SuggestedFix                // Cómo arreglarlo
}
```

**Relationships**:
- Pertenece a una ArchitectureRule
- Encontrado en una ProjectDependencyValidation
- Se reporta en ArchitectureTestResult

---

### 5. ArchitectureTestResult

**Purpose**: Resultado agregado de ejecutar todos los tests de arquitectura

**Definition**:
```
ArchitectureTestResult {
  int TotalRulesValidated            // Cuantas reglas se ejecutaron
  int TotalProjectsValidated         // Cuantos proyectos se analizaron
  int ViolationsFound                // Cuantas violaciones
  ArchitectureViolation[] Violations // Detalle de cada violación
  bool AllTestsPassed                // ¿Resultado exitoso?
  TimeSpan ExecutionTime             // Cuánto tardó la validación
  
  // Methods:
  string GetFailureMessage()         // Mensaje de fallo para xUnit Assert
  string GetPassMessage()            // Mensaje de éxito para logs
}
```

---

## Validation Rules (Constraints)

### Regla 1: Domain Layer Isolation
```
WHEN SourceProject == "Domain"
THEN TargetProject != "Infrastructure" 
  AND TargetProject != "Application"
  AND TargetProject != "Api"
```
**Rationale**: Domain contiene solo lógica de negocio pura; nunca debe conocer cualquier otra capa.

### Regla 2: Application Layer Isolation from Infrastructure
```
WHEN SourceProject == "Application"
THEN TargetProject != "Infrastructure"
```
**Rationale**: Application contiene orquestación de casos de uso agnóstica a implementación.

### Regla 3: Infrastructure May Be Referenced By Outer Layers
```
WHEN TargetProject == "Infrastructure"
THEN SourceProject IN ["Api", "IntegrationTest", "UnitTest"]
```
**Rationale**: Solo las capas exteriores y tests pueden conocer detalles de infraestructura.

---

## State Diagram

Estado de un proyecto durante validación:

```
┌─────────────────┐
│  NOT VALIDATED  │
└────────┬────────┘
         │ LoadCsprojFile()
         ▼
┌─────────────────┐
│  CSPROJ LOADED  │
└────────┬────────┘
         │ ParseProjectReferences()
         ▼
┌──────────────────────┐
│  REFS PARSED         │
│  (May be empty)      │
└────────┬─────────────┘
         │ ValidateAgainstRules()
         ▼
    ┌────┴─────┐
    │           │
    ▼           ▼
┌─────────┐  ┌──────────┐
│ VALID   │  │ INVALID  │
│ ✓ PASS  │  │ ✗ FAIL   │
└─────────┘  └──────────┘
```

---

## Implementation Notes

### Parsing XML .csproj

El archivo `.csproj` es XML. Estructura relevante:

```xml
<Project Sdk="Microsoft.NET.Sdk">
  <PropertyGroup>
    <TargetFramework>net10.0</TargetFramework>
  </PropertyGroup>
  
  <!-- References a otros proyectos -->
  <ItemGroup>
    <ProjectReference Include="../PruebaProyecto.Domain/..." />
  </ItemGroup>
</Project>
```

**Parsing Logic**:
1. Load .csproj as XDocument
2. XPath query: `//ProjectReference/@Include`
3. Extract project name from path attribute
4. Compare con forbidden list por cada regla

### Performance Expectations

- Cargar .csproj: ~1ms
- Parse XML: ~2ms
- Validate against rules: ~1ms
- Total por proyecto: ~5ms
- Total para 4 proyectos: ~20ms + xUnit overhead (~500ms) = ~520ms

---

## Enumeration Types

### ProjectType
```
enum ProjectType {
  Domain,
  Application,
  Infrastructure,
  Api,
  Test          // IntegrationTest, UnitTest, etc.
}
```

### ValidationStatus
```
enum ValidationStatus {
  NotValidated,
  ValidatingCsproj,
  ParsingReferences,
  ValidatingRules,
  Passed,
  Failed
}
```

---

## Cardinality Summary

| Entity | Role | Cardinality |
|--------|------|------------|
| ArchitectureRule | Defines constraints | 1:N (one rule, many projects validated) |
| ProjectReference | Instance of reference | 1:N (one project, many references) |
| ArchitectureViolation | Result when rule fails | 0:N (zero or more violations per validation) |
| ProjectDependencyValidation | Validation result | 1:1 (one per project validated) |
| ArchitectureTestResult | Aggregation | 1:1 (un resultado final per test run) |
