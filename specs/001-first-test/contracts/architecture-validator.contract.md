# Architecture Validator Contract

**Component**: Architecture Validation Engine  
**Language**: C# 14  
**Target Framework**: .NET 10.0

## Overview

Define el contrato público que expone el `ArchitectureValidator` - componente responsable de validar que los proyectos cumplen con restricciones arquitectónicas.

## Public Interface

### Class: `ArchitectureValidator`

**Namespace**: `PruebaProyecto.IntegrationTest.Architecture`

#### Method: `ValidateSolution()`

```csharp
public static ArchitectureTestResult ValidateSolution(string solutionPath)
```

**Purpose**: Valida todos los proyectos en una solución contra todas las reglas definidas.

**Parameters**:
- `solutionPath`: Ruta absoluta o relativa al archivo .sln (e.g., "PruebaProyecto.sln")

**Returns**: `ArchitectureTestResult` con status de validación completa

**Throws**:
- `FileNotFoundException`: Si el .sln no existe
- `InvalidOperationException`: Si la solución no puede ser parseada
- `ArchitectureValidationException`: Si hay error durante validación

**Example**:
```csharp
var result = ArchitectureValidator.ValidateSolution("PruebaProyecto.sln");
Assert.True(result.AllTestsPassed, result.GetFailureMessage());
```

---

#### Method: `ValidateProject()`

```csharp
public static ProjectDependencyValidation ValidateProject(
    string projectPath, 
    ArchitectureRule rule
)
```

**Purpose**: Valida un proyecto específico contra una regla específica.

**Parameters**:
- `projectPath`: Ruta al archivo .csproj
- `rule`: La ArchitectureRule a validar contra

**Returns**: `ProjectDependencyValidation` con detalles de validación

**Throws**: Same as `ValidateSolution()`

**Example**:
```csharp
var rule = new ArchitectureRule
{
    AppliedToProjects = new[] { "Domain" },
    ForbiddenTargets = new[] { "Infrastructure" }
};

var validation = ArchitectureValidator.ValidateProject(
    "src/PruebaProyecto.Domain/PruebaProyecto.Domain.csproj",
    rule
);

Assert.True(validation.IsCompliant);
```

---

## Data Contracts

### Class: `ArchitectureRule`

```csharp
public class ArchitectureRule
{
    /// <summary>
    /// Unique rule identifier (e.g., "Domain.NoInfrastructure")
    /// </summary>
    public string RuleName { get; set; }
    
    /// <summary>
    /// Human-readable rule description
    /// </summary>
    public string Description { get; set; }
    
    /// <summary>
    /// Projects this rule applies to (e.g., ["Domain", "Application"])
    /// </summary>
    public string[] AppliedToProjects { get; set; }
    
    /// <summary>
    /// Projects that AppliedToProjects cannot reference
    /// </summary>
    public string[] ForbiddenTargets { get; set; }
    
    /// <summary>
    /// Path or URL to documentation about why this rule exists
    /// </summary>
    public string ReferenceDocumentation { get; set; }
    
    /// <summary>
    /// Explanation of the architecture principle this rule enforces
    /// </summary>
    public string Rationale { get; set; }
}
```

---

### Class: `ArchitectureTestResult`

```csharp
public class ArchitectureTestResult
{
    /// <summary>
    /// Number of rules that were validated
    /// </summary>
    public int TotalRulesValidated { get; }
    
    /// <summary>
    /// Number of projects that were analyzed
    /// </summary>
    public int TotalProjectsValidated { get; }
    
    /// <summary>
    /// Number of violations found (0 = pass)
    /// </summary>
    public int ViolationsFound { get; }
    
    /// <summary>
    /// All violations discovered
    /// </summary>
    public IReadOnlyList<ArchitectureViolation> Violations { get; }
    
    /// <summary>
    /// Whether validation passed (ViolationsFound == 0)
    /// </summary>
    public bool AllTestsPassed { get; }
    
    /// <summary>
    /// Time taken to validate entire solution
    /// </summary>
    public TimeSpan ExecutionTime { get; }
    
    /// <summary>
    /// Get formatted error message for test failures
    /// Suitable for xUnit Assert.Fail() or similar
    /// </summary>
    public string GetFailureMessage() { ... }
    
    /// <summary>
    /// Get summary message for logging/output
    /// </summary>
    public string GetSummaryMessage() { ... }
}
```

---

### Class: `ArchitectureViolation`

```csharp
public class ArchitectureViolation
{
    /// <summary>
    /// Name of the violated rule
    /// </summary>
    public string ViolatedRuleName { get; set; }
    
    /// <summary>
    /// Project that violated the rule
    /// </summary>
    public string SourceProject { get; set; }
    
    /// <summary>
    /// What was incorrectly referenced
    /// </summary>
    public string ForbiddenReference { get; set; }
    
    /// <summary>
    /// Path to the .csproj file where violation was found
    /// </summary>
    public string CsprojPath { get; set; }
    
    /// <summary>
    /// Approximate line number in .csproj where ProjectReference exists
    /// </summary>
    public int LineNumber { get; set; }
    
    /// <summary>
    /// Why this is a problem (from the rule's Rationale)
    /// </summary>
    public string Reason { get; set; }
    
    /// <summary>
    /// How to fix this specific violation
    /// </summary>
    public string SuggestedFix { get; set; }
}
```

---

### Class: `ProjectDependencyValidation`

```csharp
public class ProjectDependencyValidation
{
    /// <summary>
    /// Path to the .csproj file that was analyzed
    /// </summary>
    public string ProjectFile { get; }
    
    /// <summary>
    /// Project name extracted from .csproj (e.g., "PruebaProyecto.Domain")
    /// </summary>
    public string ProjectName { get; }
    
    /// <summary>
    /// When this project was validated
    /// </summary>
    public DateTime ValidatedAt { get; }
    
    /// <summary>
    /// All ProjectReferences found in this project
    /// </summary>
    public IReadOnlyList<ProjectReference> AllReferences { get; }
    
    /// <summary>
    /// Only violations (subset of AllReferences that violate rules)
    /// </summary>
    public IReadOnlyList<ArchitectureViolation> Violations { get; }
    
    /// <summary>
    /// Does this project comply with all rules? (Violations.Count == 0)
    /// </summary>
    public bool IsCompliant { get; }
    
    /// <summary>
    /// Diagnostic message including details about validation
    /// </summary>
    public string DiagnosticsMessage { get; }
}
```

---

## Exceptions

### `ArchitectureValidationException`

```csharp
public class ArchitectureValidationException : Exception
{
    public ArchitectureValidationException(string message) : base(message) { }
    public ArchitectureValidationException(string message, Exception inner) 
        : base(message, inner) { }
}
```

---

## Validation Rules (Constraints)

### Definidas en el Sistema

Estos son los rules que el código implementará:

**Rule 1: Domain Isolation**
```
{
    RuleName: "Domain.NoInfrastructure",
    AppliedToProjects: ["Domain"],
    ForbiddenTargets: ["Infrastructure", "Application", "Api"],
    Description: "Domain layer must never reference other layers",
    Rationale: "Domain contains pure business logic independent of implementation details"
}
```

**Rule 2: Application Isolation from Infrastructure**
```
{
    RuleName: "Application.NoInfrastructure",
    AppliedToProjects: ["Application"],
    ForbiddenTargets: ["Infrastructure"],
    Description: "Application layer must not reference Infrastructure",
    Rationale: "Application contains use cases that must be independent of data access implementation"
}
```

---

## Performance Contract

The validator MUST meet these performance criteria:

| Operation | Max Time | Actual Target |
|-----------|----------|---------------|
| Load solution | 100ms | ~50ms |
| Parse all .csproj files | 50ms | ~20ms |
| Validate against rules | 50ms | ~10ms |
| **Total per test execution** | **2000ms** | **< 1000ms** |

---

## Error Messages Format

Cuando un test falla, el mensaje DEBE seguir este formato:

```
VIOLATION FOUND: {RuleName}
  Source: {SourceProject}
  File: {CsprojPath}
  Line: {LineNumber}
  Forbidden Reference: {ForbiddenReference}
  
Reason: {Reason}

How to Fix: {SuggestedFix}

More Info: {ReferenceDocumentation}
```

**Example**:
```
VIOLATION FOUND: Domain.NoInfrastructure
  Source: PruebaProyecto.Domain  
  File: src/PruebaProyecto.Domain/PruebaProyecto.Domain.csproj
  Line: 42
  Forbidden Reference: PruebaProyecto.Infrastructure

Reason: Domain layer must never reference Infrastructure, It contains 
pure business logic that has no knowledge of technical implementation.

How to Fix: 1. Remove <ProjectReference> to Infrastructure from Domain.csproj
          2. If Infrastructure functionality is needed, define an interface 
             in Domain and implement it in Infrastructure layer.

More Info: https://github.com/{repo}/blob/main/DEVELOPMENT_GUIDE.md#architecture
```

---

## Usage Example: Complete Test

```csharp
[Trait("Category", "Architecture")]
public class ArchitectureValidationTests
{
    [Fact(DisplayName = "Domain should not reference Infrastructure")]
    public void DomainShouldNotReferenceInfrastructure()
    {
        // Arrange
        var domainRule = new ArchitectureRule
        {
            RuleName = "Domain.NoInfrastructure",
            Description = "Domain layer must not reference Infrastructure",
            AppliedToProjects = new[] { "Domain" },
            ForbiddenTargets = new[] { "Infrastructure" },
            ReferenceDocumentation = "DEVELOPMENT_GUIDE.md#architecture",
            Rationale = "Domain isolation ensures business logic is framework-agnostic"
        };
        
        // Act
        var result = ArchitectureValidator.ValidateProject(
            "src/PruebaProyecto.Domain/PruebaProyecto.Domain.csproj",
            domainRule
        );
        
        // Assert
        Assert.True(
            result.IsCompliant,
            result.DiagnosticsMessage
        );
    }
    
    [Fact(DisplayName = "Application should not reference Infrastructure")]
    public void ApplicationShouldNotReferenceInfrastructure()
    {
        // Similar structure...
    }
}
```
