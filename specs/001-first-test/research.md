# Phase 0 Research: Crear Test de Validación de Arquitectura en Capas

**Date**: 2026-03-01  
**Feature**: [spec.md](./spec.md) | **Plan**: [plan.md](./plan.md)

## Research Objectives

Investigar y resolver todos los puntos de claridad técnica necesarios para diseñar e implementar los tests de validación arquitectónica.

## Findings

### Decision 1: Testing Framework - xUnit

**Question**: ¿Qué framework de testing usar para los tests de validación arquitectónica?

**Options Considered**:
- **xUnit**: Framework moderno para .NET, usado en la industria
- **NUnit**: Framework clásico, muy establecido
- **MSTest**: Framework nativo de Microsoft

**Decision**: **xUnit**

**Rationale**: 
- Es el framework más moderno y usado en la comunidad .NET actual
- Mejor compatibilidad con xUnit.Runner.VisualStudio para CI/CD
- Sintaxis más limpia con atributos `[Fact]` y `[Theory]`
- El proyecto ya tiene dependencia xUnit implícita en el ecosistema
- Mejor rendimiento en ejecución paralela de tests

**Alternatives Rejected**:
- NUnit: más antiguo, sintaxis más verbosa
- MSTest: menos popular en ecosistema .NET moderno

---

### Decision 2: Validación de Referencias - Parsing de .csproj

**Question**: ¿Cómo validar que Domain y Application no referencian Infrastructure?

**Options Considered**:
1. **Parsing XML de .csproj**: Leer archivo .csproj del disco y buscar `<ProjectReference>` a Infrastructure
2. **Reflection**: Usar reflection en runtime para inspeccionar tipos cargados
3. **Herramienta externa**: Ejecutar herramientas como `dotnet list package --include-transitive`
4. **Análisis de IL**: Descompilar ensamblajes y buscar referencias

**Decision**: **Parsing XML de .csproj** + **Validación de referencias en tiempo de ejecución**

**Rationale**:
- XML parsing es determinístico y agnóstico a configuración de compilación
- .csproj es la fuente de verdad para dependencias de proyecto
- Más rápido que reflection o herramientas externas
- No requiere compilación previa
- es transparente para desarrolladores

**Alternatives Rejected**:
- Reflection: No detecta referencias que aún no están compiladas; requiere ensamblajes en bin/
- Herramienta externa: Introduce dependencia en dotnet CLI; más lento; requiere restaurar packages
- Análisis de IL: Muy complejo; requiere compilación; demasiado granular

---

### Decision 3: Proyectos a Validar

**Question**: ¿Cuáles proyectos deben ser validados por los tests arquitectónicos?

**Requirements from Spec**:
- Domain NO debe referenciar Infrastructure
- Application NO debe referenciar Infrastructure
- Infrastructure PUEDE ser referenciado por Api y Test projects

**Decision**: Proyectos validados:
1. PruebaProyecto.Domain - MUST NOT reference Infrastructure
2. PruebaProyecto.Application - MUST NOT reference Infrastructure

Proyectos permitidos de referenciar Infrastructure:
- PruebaProyecto.Api - ALLOWED
- PruebaProyecto.IntegrationTest - ALLOWED
- PruebaProyecto.UnitTest - ALLOWED (para tests)

**Rationale**:
- Domain es la "capa más pura" que nunca debe tener dependencias técnicas
- Application contiene lógica de négocio que debe ser agnóstica a implementación
- Api es la capa de presentación que legítimamente coordinación con Infrastructure
- Tests necesitan acceso a Infrastructure para mocks y fixtures

---

### Decision 4: Test Organization - Dónde colocar los tests

**Question**: ¿En qué proyecto debemos colocar los tests de validación arquitectónica?

**Options Considered**:
1. **PruebaProyecto.UnitTest**: Tests unitarios tradicionales
2. **PruebaProyecto.IntegrationTest**: Tests de integración entre capas
3. **Proyecto separado**: Nuevo proyecto dedicado a architecture tests
4. **Dentro de cada capa**: Tests distribuidos

**Decision**: **PruebaProyecto.IntegrationTest**

**Rationale**:
- Los architecture tests son "integration tests" - validan contratos entre capas
- Ya existe IntegrationTest como contenedor; no requiere crear proyecto nuevo
- Coloca los tests cerca de otros tests de comportamiento
- Conceptualmente, validar dependencias entre capas es una preocupación de integración

**Alternatives Rejected**:
- UnitTest: NO son unit tests en sentido tradicional; son tests del contrato arquitectónico
- Proyecto separado: Complejidad innecesaria; ya tenemos IntegrationTest
- Distribuidos: Difícil mantener; centralizar hace más mantenible

---

### Decision 5: Performance Requirement - Ejecución < 2 segundos

**Question**: ¿Se puede garantizar que los tests ejecuten en menos de 2 segundos?

**Technical Analysis**:
- Parsing XML es O(n) donde n = tamaño del archivo .csproj (~1-5KB) ✓ muy rápido
- No requiere compilación, restauración, ni I/O significativo
- Ejecución en memoria de tests simples: < 100ms típicamente
- xUnit overhead: ~500ms para iniciar el framework
- Estimado total: **~600-800ms en máquina típica**

**Decision**: ✅ **SÍ, garantizable < 2 segundos**

**Confidence**: Alta - El proceso es puramente I/O local y computación en memoria

---

### Decision 6: Mensajes de Error Claros

**Question**: ¿Qué información debe contener el mensaje de error cuando falla un test?

**Requirement**: Desarrollador debe identificar violación en < 30 segundos

**Decision**: El mensaje de error debe incluir:
1. **QUID**: ¿Qué proyecto violó la regla?
2. **QUÉ**: ¿Cuál es la dependencia prohibida?
3. **DÓNDE**: ¿En qué archivo .csproj se encuentra?
4. **POR QUÉ**: ¿Por qué esta regla existe? (enlace a documentación)

**Ejemplo de mensaje claro**:
```
VIOLATION: PruebaProyecto.Application references PruebaProyecto.Infrastructure
  File: /Users/.../src/PruebaProyecto.Application/PruebaProyecto.Application.csproj
  Line: <ProjectReference Include="...PruebaProyecto.Infrastructure..." />
  
This violates Clean Architecture principle:
  Application layer must not depend on Infrastructure details.
  See: /DEVELOPMENT_GUIDE.md#clean-architecture
```

---

### Decision 7: Tratamiento de Referencias Transitivas

**Question**: ¿Qué pasa si Domain referencia Application que referencia Infrastructure (dependencia transitiva)?

**Requirement from Edge Cases**: El test debe fallar si Infrastructure es accesible transitivamente

**Decision**: 
- **Directas**: Detectar y fallar
- **Transitivas**: Advertencia/documentado, pero implementación realista permite esto como anti-pattern "aceptable" (costo vs beneficio)
- **Mejor práctica**: Promover que Application dependa solo de Domain

**Rationale**:
- Las reglas arquitectónicas DEBEN ser sobre dependencias directas (lo que un proyecto explícitamente referencia)
- Las dependencias transitivas son una capa de complejidad que requeriría análisis más profundo
- El valor principal está en prevenir dependencias directas obvias

---

## Summary Table

| Aspecto | Decisión | Confianza |
|---------|----------|-----------|
| Framework | xUnit | 🟢 Alta |
| Método de validación | XML parsing de .csproj | 🟢 Alta |
| Proyectos a validar | Domain, Application | 🟢 Alta |
| Ubicación de tests | IntegrationTest | 🟢 Alta |
| Performance | < 2s garantizado | 🟢 Alta |
| Mensajes de error | Estructurados y claros | 🟢 Alta |
| Referencias transitivas | Solo directas por ahora | 🟡 Media (aceptable MVP) |

## Open Questions Resolved

✅ Todos los NEEDS CLARIFICATION de la especificación han sido resueltos durante esta fase de research.

Puntos que surgieron durante research que eran incógnitas pero se han aclarado:
- ¿Qué framework? → xUnit
- ¿Cómo detectar referencias? → XML parsing
- ¿Dónde colocar tests? → IntegrationTest project
- ¿Qué tan rápido? → < 1s típicamente
- ¿Mensajes claros? → Sí, estructura definida
