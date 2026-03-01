# Phase 1 Design: Quick Start Guide

**Date**: 2026-03-01  
**Feature**: [spec.md](./spec.md) | **Plan**: [plan.md](./plan.md)

## What This Feature Does

Proporciona validación automática de la arquitectura en capas para el proyecto PruebaProyecto. Verifica que:

✓ El proyecto `Domain` NO referencia `Infrastructure`  
✓ El proyecto `Application` NO referencia `Infrastructure`  
✓ Solo `Api` y proyectos de `Test` pueden referenciar `Infrastructure`

## Quick Start: Running Tests

### 1. Run All Tests (including architecture validation)

```bash
cd /Users/joseignaciomovellan/develop/dotnet/prueba-proyecto-cero
dotnet test
```

El output mostrará algo como:
```
Starting test execution, please wait...
  Discovering: PruebaProyecto.IntegrationTest
  Discovered: PruebaProyecto.IntegrationTest (X tests)
  
  ArchitectureValidationTests
    ✓ Domain_Should_Not_Reference_Infrastructure
    ✓ Application_Should_Not_Reference_Infrastructure
```

### 2. Run Only Architecture Tests

```bash
dotnet test --filter "Category=Architecture"
```

### 3. Run with Verbose Output (useful for debugging)

```bash
dotnet test --logger "console;verbosity=detailed" --filter "Category=Architecture"
```

### 4. Run a Single Architecture Test

```bash
dotnet test --filter "Name=Domain_Should_Not_Reference_Infrastructure"
```

## Quick Start: Understanding Failures

### Example: Architecture Violation

Si alguien accidentalmente agrega una referencia a Infrastructure en Domain:

```xml
<!-- Domain.csproj - WRONG! -->
<ItemGroup>
  <ProjectReference Include="../PruebaProyecto.Infrastructure/..." />
</ItemGroup>
```

El test fallará con:
```
FAILED: Domain_Should_Not_Reference_Infrastructure

Violation Details:
  Source: PruebaProyecto.Domain
  File: src/PruebaProyecto.Domain/PruebaProyecto.Domain.csproj
  Reference: PruebaProyecto.Infrastructure
  
Architecture Rule Violated:
  "Domain layer must never reference Infrastructure"
  
Why This Matters:
  The Domain layer represents pure business logic that has no
  knowledge of technical details like databases or external services.
  When Domain references Infrastructure, the core business logic
  becomes tightly coupled to implementation details, violating the
  Clean Architecture principle.

How to Fix:
  1. Remove the <ProjectReference> to Infrastructure from Domain.csproj
  2. If you need infrastructure functionality in Domain, you violated
     the separation of concerns. Instead:
     - Define Repository interfaces in Domain
     - Implement them in Infrastructure
     - Inject them into Application layer use cases
     
See: DEVELOPMENT_GUIDE.md#clean-architecture-layers
```

## Architecture Validation Process

El test ejecuta los siguientes pasos:

```
1. Discover Solution
   └─> Scan for all .csproj files in solution

2. For Each Project (Domain, Application, etc.)
   ├─> Load .csproj file
   ├─> Parse <ProjectReference> elements
   └─> Extract target project names

3. Apply Architecture Rules
   ├─> Domain cannot reference: [Infrastructure, Application, Api]
   ├─> Application cannot reference: [Infrastructure]
   └─> Infrastructure can only be referenced by: [Api, *Test]

4. Report Results
   ├─> ✓ PASS: All rules satisfied
   └─> ✗ FAIL: List each violation with details
```

## Test File Location & Structure

Los tests están en:
```
test/PruebaProyecto.IntegrationTest/
└── ArchitectureTests.cs
```

Estructura básica:
```csharp
[Trait("Category", "Architecture")]
public class ArchitectureValidationTests
{
    [Fact]
    public void Domain_Should_Not_Reference_Infrastructure()
    {
        // Arrange: Define regla
        var rule = new ArchitectureRule
        {
            AppliedToProjects = new[] { "Domain" },
            ForbiddenTargets = new[] { "Infrastructure" }
        };
        
        // Act: Validar proyecto Domain contra regla
        var validation = ArchitectureValidator.Validate(
            projectName: "PruebaProyecto.Domain",
            rule: rule
        );
        
        // Assert: Debe cumplir
        Assert.True(validation.IsCompliant, validation.DiagnosticsMessage);
    }
    
    [Fact]
    public void Application_Should_Not_Reference_Infrastructure()
    {
        // Similar test para Application
    }
}
```

## Extending: Adding New Architecture Rules

### Example: Add Rule "Infrastructure Should Not Reference Domain"

1. **Update test file** (`ArchitectureTests.cs`):
```csharp
[Fact]
public void Infrastructure_Should_Not_Reference_Domain_Directly()
{
    // Infrastructure CAN reference Domain interfaces,
    // but should only implement them, not extend them
    var rule = new ArchitectureRule
    {
        RuleName = "Infrastructure.OnlyImplementsDomainInterfaces",
        AppliedToProjects = new[] { "Infrastructure" },
        ForbiddenTargets = new[] { "Domain" }, // Can reference, but only for implementation
        Rationale = "Infrastructure implements Domain interfaces only"
    };
    
    var validation = ArchitectureValidator.Validate(
        projectName: "PruebaProyecto.Infrastructure",
        rule: rule
    );
    
    Assert.True(validation.IsCompliant, validation.DiagnosticsMessage);
}
```

2. **Document in constitution**:
   - Actualizar [DEVELOPMENT_GUIDE.md](../../DEVELOPMENT_GUIDE.md#architecture-validation)

3. **Update spec** (si la regla es nueva):
   - Agregar nuevo User Story a [spec.md](./spec.md)

## Troubleshooting

### Problem: "MSBuild project file not found"

**Cause**: El test No puede encontrar la solución .sln  
**Fix**:
```bash
# Asegurate de estar en el repo root:
cd /Users/joseignaciomovellan/develop/dotnet/prueba-proyecto-cero
# Verifica que el archivo exista:
ls -la *.sln
```

### Problem: "ProjectReference parsing failed"

**Cause**: .csproj malformado XML  
**Fix**:
```bash
# Valida XML del .csproj:
xmllint src/PruebaProyecto.Domain/PruebaProyecto.Domain.csproj
```

### Problem: Test executes but doesn't find violations you expect

**Cause**: 
- El test solo valida referencias explícitas en .csproj
- No valida referencias en código ("using" statements)
- No valida referencias transitivas (A→B→C)

**What to check**:
1. ¿La referencia está en el \<ItemGroup\> de \<ProjectReference\>?
2. ¿O está en un \<PackageReference\>? (Package refs no se validan)

## Integration with CI/CD

### GitHub Actions / Azure Pipelines

```yaml
- name: Run Architecture Validation Tests
  run: dotnet test --filter "Category=Architecture" --verbosity normal
```

### Pre-commit Hook (opcional)

Si quieres validar arquitectura ANTES de hacer commit:

```bash
#!/bin/bash
# .git/hooks/pre-commit
dotnet test --filter "Category=Architecture" || exit 1
```

## Performance Expectations

| Operation | Time |
|-----------|------|
| Load solution & projects | ~100ms |
| Parse 4 .csproj files | ~20ms |
| Validate against rules | ~10ms |
| Total test execution | **< 1 second** |

**Goal**: < 2 seconds ✅

## Related Documentation

- [specification.md](./spec.md) - Feature requirements & acceptance criteria
- [research.md](./research.md) - Technical decisions & rationale
- [data-model.md](./data-model.md) - Data structures used by tests
- [DEVELOPMENT_GUIDE.md](../../DEVELOPMENT_GUIDE.md#architecture-validation) - Architecture guidelines
- [Constitution.md](../../.specify/memory/constitution.md#principle-i---clean-architecture-discipline) - Clean Architecture principle

## What's Next?

Una vez que estos tests estén implementados y pasando:

1. ✅ Todos los desarrolladores pueden confiar en que la arquitectura es respaldada por tests automáticos
2. ✅ Code reviews pueden enfocarse en lógica, no en violaciones arquitectónicas obvias
3. ✅ CI/CD puede fallar rápidamente si alguien viola la arquitectura
4. ✅ La constitución se refuerza técnicamente, no solo conceptualmente
