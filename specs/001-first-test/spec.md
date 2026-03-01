# Feature Specification: Crear Test de Validación de Arquitectura en Capas

**Feature Branch**: `001-first-test`  
**Created**: 1 de marzo de 2026  
**Status**: Draft  
**Input**: User description: "crearemos nuestro primer test Nunca debe haber referencias de Infrastructura en el proyecto domain, Nunca debe haber referencias al proyecto de infrastuctura en Application"

## User Scenarios & Testing *(mandatory)*

### User Story 1 - Desarrollador valida que Domain no tiene referencias a Infrastructure (Priority: P1)

Como desarrollador, necesito verificar que el proyecto Domain nunca tenga referencias directas a Infrastructure, para garantizar que la capa de dominio permanece agnóstica a los detalles de implementación.

**Why this priority**: Es la línea roja más crítica en arquitectura limpia. Si Domain depende de Infrastructure, toda la inversión en arquitectura en capas colapsa. Esto es un bloqueo de calidad.

**Independent Test**: Se puede probar completamente analizando las referencias del proyecto Domain (.csproj) y verificando que ningún `<ProjectReference>` apunte a Infrastructure. Implementar solo esto genera valor inmediato.

**Acceptance Scenarios**:

1. **Given** el proyecto PruebaProyecto.Domain está compilado, **When** se analizan sus referencias de proyecto, **Then** no debe haber ninguna referencia a PruebaProyecto.Infrastructure
2. **Given** un desarrollador agrega una referencia a Infrastructure en Domain, **When** se ejecuta el test, **Then** el test falla claramente indicando la violación arquitectónica
3. **Given** el proyecto Domain solo referencia a bibliotecas estándar de .NET, **When** se ejecuta el test, **Then** el test pasa exitosamente

---

### User Story 2 - Desarrollador valida que Application no tiene referencias a Infrastructure (Priority: P1)

Como desarrollador, necesito verificar que el proyecto Application nunca tenga referencias directas a Infrastructure, para mantener la capa de aplicación desacoplada de detalles de implementación y permitir múltiples implementaciones de la infraestructura.

**Why this priority**: La Application debe contener lógica de orquestación agnóstica. Si Application depende de Infrastructure, las reglas de negocio quedan acopladas a implementaciones específicas, violando SOLID.

**Independent Test**: Se puede probar completamente analizando las referencias del proyecto Application (.csproj) y verificando que ningún `<ProjectReference>` apunte a Infrastructure. Esto es independiente del test anterior.

**Acceptance Scenarios**:

1. **Given** el proyecto PruebaProyecto.Application está compilado, **When** se analizan sus referencias de proyecto, **Then** no debe haber ninguna referencia a PruebaProyecto.Infrastructure
2. **Given** un desarrollador intenta agregar una referencia a Infrastructure en Application, **When** se ejecuta el test, **Then** el test falla indicando la violación
3. **Given** el proyecto Application solo referencia a Domain y bibliotecas estándar, **When** se ejecuta el test, **Then** el test pasa

---

### User Story 3 - Desarrollador ejecuta tests como parte del pipeline de CI/CD (Priority: P2)

Como desarrollador, necesito que estos tests se ejecuten automáticamente en el pipeline, para garantizar que nadie pueda hacer un commit que viole las restricciones arquitectónicas.

**Why this priority**: Automatizar validaciones arquitectónicas previene regresiones. Sin este mecanismo, la calidad depende de revisión manual abierta a errores.

**Independent Test**: Se puede implementar agregando estos tests al proyecto de tests, y son independientes de los anteriores. Proporciona valor mediante automatización.

**Acceptance Scenarios**:

1. **Given** un desarrollador hace commit de cambios con violaciones arquitectónicas, **When** se ejecuta la suite de tests, **Then** los tests fallan impidiendo la integración
2. **Given** los tests de validación arquitectónica están integrados, **When** se ejecuta `dotnet test`, **Then** los tests se ejecutan junto con los demás
3. **Given** todos los cambios respetan la arquitectura, **When** se ejecuta la suite de tests, **Then** todos los tests pasan incluyendo los de validación arquitectónica

### Edge Cases

- ¿Qué pasa si alguien intenta agregar una referencia transitiva a través de otra librería? (El test debe fallar)
- ¿Cómo maneja el test aplicaciones con configuración de proyectos no estándar? (El test debe ser lo suficientemente robusto)
- ¿Qué ocurre si se agregan nuevos proyectos a la solución? (El test debe crecer para validar todos los proyectos)
- ¿Qué pasa si Infrastructure es referenciado legítimamente en la API o en Tests? (El test debe permitir esto específicamente)

## Requirements *(mandatory)*

### Functional Requirements

- **FR-001**: El sistema DEBE verificar que PruebaProyecto.Domain no tiene referencias de proyecto a PruebaProyecto.Infrastructure
- **FR-002**: El sistema DEBE verificar que PruebaProyecto.Application no tiene referencias de proyecto a PruebaProyecto.Infrastructure
- **FR-003**: El test DEBE ejecutarse como parte de la suite de tests unitarios e integración
- **FR-004**: El test DEBE fallar con un mensaje claro que identifique qué proyecto viola la restricción
- **FR-005**: El test DEBE pasar cuando no existen violaciones de arquitectura
- **FR-006**: El test DEBE ser agnóstico a cambios menores en estructura de carpetas o nombres de clases

### Key Entities

- **Proyecto Domain**: Capa que contiene modelos de negocio y lógica de dominio, no debe conocer detalles de infraestructura
- **Proyecto Application**: Capa de orquestación de casos de uso, no debe conocer detalles específicos de implementación
- **Proyecto Infrastructure**: Capa de implementación de detalles técnicos (bases de datos, servicios externos), no debe ser conocida por capas superiores
- **Restricción de Dependencia**: Regla arquitectónica que define qué proyecto puede referenciar a qué otro

## Success Criteria *(mandatory)*

### Measurable Outcomes

- **SC-001**: El test se ejecuta exitosamente en menos de 2 segundos
- **SC-002**: El test falla en 100% de los casos donde existe una violación de arquitectura (Domain o Application referencian Infrastructure)
- **SC-003**: El test pasa en 100% de los casos donde la arquitectura es correcta
- **SC-004**: El mensaje de error del test permite al desarrollador identificar la violación en menos de 30 segundos
- **SC-005**: El test se puede ejecutar independientemente de otros tests (`dotnet test --filter "category=architecture"`)

## Assumptions

- Se usa .NET y Visual Studio (msbuild) para las compilaciones
- Los proyectos utilizan el formato SDK-style (.csproj) estándar
- No hay referencias ocultas o dinámicas a Infrastructure (solo referencias explícitas en .csproj son validadas)
- Infrastructure puede ser referenciado legalmente en Api y en proyectos de Test
- La solución actual tiene exactamente 4 proyectos principales: Domain, Application, Infrastructure, Api
