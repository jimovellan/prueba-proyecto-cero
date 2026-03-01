# Implementation Plan: Crear Test de Validación de Arquitectura en Capas

**Branch**: `001-first-test` | **Date**: 2026-03-01 | **Spec**: [spec.md](./spec.md)
**Input**: Feature specification from `/specs/001-first-test/spec.md`

**Note**: Implementation plan for validating Clean Architecture principles through automated testing.

## Summary

Crear una suite de tests unitarios que valida automáticamente que los proyectos Domain y Application no tienen referencias directas a Infrastructure. Esta validación es fundamental para garantizar la integridad de la arquitectura en capas y prevenir acoplamiento entre capas.

**Enfoque técnico**: Los tests analizarán los archivos .csproj de Domain y Application, inspeccionarán el XML para detectar `<ProjectReference>` a Infrastructure, y fallarán con mensajes claros si se detectan violaciones.

## Technical Context

**Language/Version**: .NET 10, C# 14  
**Primary Dependencies**: xUnit 2.x, System.Xml para parsing de .csproj  
**Storage**: N/A (no tiene estado persistente)  
**Testing**: xUnit - los propios tests usan xUnit  
**Target Platform**: .NET 10.0 (net10.0)  
**Project Type**: Unit Test - validación arquitectónica  
**Performance Goals**: Test execution < 2 segundos  
**Constraints**: Solo utilizar .NET SDK (no herramientas externas), sin dependencias externas  
**Scale/Scope**: Validar 4 proyectos principales (Domain, Application, Infrastructure, Api)

## Constitution Check

*GATE: Must pass before Phase 0 research. Re-check after Phase 1 design.*

Este feature IMPLEMENTA directamente los principios de la constitución:

✅ **Principle I - Clean Architecture Discipline**: SUPPORTED
- Este feature es una barrera de calidad que valida exactamente la regla: "Cross-layer dependencies MUST flow unidirectional from outer layers to inner layers only"
- Automatiza la validación que Domain y Application no violan esta regla

✅ **Principle II - Test-First Development**: SUPPORTED  
- El feature sigue TDD: se escriben tests de validación arquitectónica primero
- Otros desarrolladores escribirán las features sabiendo que los tests arquitectónicos los protegen

✅ **Principle III - API Documentation & Contracts**: N/A
- No aplica a esta feature (no expone endpoints API)

✅ **Principle IV - Semantic Versioning**: N/A
- No aplica (esto es un cambio de desarrollo/test, no un release)

✅ **Principle V - Code Conventions & Observability**: SUPPORTED
- Los tests seguirán convenciones de nomenclatura C# (PascalCase para clases/métodos)
- Los mensajes de error incluirán info clara para debugging

**Gate Assessment**: ✅ PASS - Feature apoya los principios de Clean Architecture y TDD sin conflictos

## Project Structure

### Documentation (this feature)

```text
specs/001-first-test/
├── plan.md              # This file (current)
├── spec.md              # Feature specification ✅ (COMPLETE)
├── research.md          # Phase 0 - Research findings (TO BE GENERATED)
├── data-model.md        # Phase 1 - Data model and entities (TO BE GENERATED)
├── quickstart.md        # Phase 1 - Quick start guide (TO BE GENERATED)
├── contracts/           # Phase 1 - Interface contracts (TO BE GENERATED if needed)
└── checklists/
    └── requirements.md  # Quality validation ✅ (COMPLETE)
```

### Source Code (repository root)

```text
test/
├── PruebaProyecto.IntegrationTest/
│   ├── ExampleIntegrationTest.cs  (existing)
│   └── ArchitectureTests.cs       (NEW - tests for layer dependencies)
└── PruebaProyecto.UnitTest/
    ├── ExampleUnitTest.cs         (existing)
    └── [architecture tests also here if needed]

src/
├── PruebaProyecto.Domain/         (to be validated)
├── PruebaProyecto.Application/    (to be validated)
├── PruebaProyecto.Infrastructure/ (exists, must not be referenced by Domain/Application)
└── PruebaProyecto.Api/            (may reference Infrastructure legitimately)
```

**Structure Decision**: Usar el proyecto existente PruebaProyecto.IntegrationTest como contenedor para ArchitectureTests.cs. Esta es la ubicación lógica ya que los arquitectura tests son "tests de integración" entre capas que validan contrato arquitectónico.

## Complexity Tracking

> **Fill ONLY if Constitution Check has violations that must be justified**

| Violation | Why Needed | Simpler Alternative Rejected Because |
|-----------|------------|-------------------------------------|
| (none) | N/A | N/A |
