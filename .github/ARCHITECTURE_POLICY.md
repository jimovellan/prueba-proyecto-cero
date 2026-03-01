# Política de Validación de Arquitectura

## Requisito de CI/CD

Todos los cambios en el código fuente DEBEN pasar la validación de arquitectura antes de ser mergeados a las ramas protegidas.

## Comando de Validación

```bash
dotnet test --filter "Category=Architecture"
```

Este comando se ejecuta automáticamente en el pipeline de CI/CD para cada pull request.

## Reglas de Arquitectura Enforcement

### Capa Domain (Lógica de Negocio Pura)
- ❌ **NO** pode referenciar: Infrastructure, Application
- ✅ **PUEDE** referenciar: Nada externo (solo tipos internos)
- **Propósito**: Mantener aisla toda la lógica de negocio de detalles técnicos

### Capa Application (Orquestación de Casos de Uso)
- ❌ **NO** pode referenciar: Infrastructure
- ✅ **PUEDE** referenciar: Domain
- **Propósito**: Mantener la lógica de aplicación independiente de implementaciones específicas

### Capa Infrastructure (Detalles Técnicos)
- ✅ **PUEDE** referenciar: Domain, Application
- **Propósito**: Implementar interfaces definidas en capas internas

### Capa Api (Punto de Entrada)
- ✅ **PUEDE** referenciar: Todas las capas (es la orquestadora)
- **Propósito**: Ensamblar y orquestar toda la aplicación

## Por Qué Estas Reglas Importan

### Beneficios de Cumplimiento
1. **Mantenibilidad**: Código organizado en capas independientes
2. **Testabilidad**: Fácil mockear dependencias con interfaces
3. **Escalabilidad**: Nuevas features se agregan sin romper capas existentes
4. **Reutilización**: Domain puede usarse en múltiples aplicaciones

### Costos de Violación
- **Acoplamiento**: Cambios en base de datos rompen lógica de negocio
- **Dificultad de Testing**: Imposible testear Domain sin Infrastructure
- **Deuda Técnica**: Violaciones permiten más violaciones

## Procedimiento para Pull Requests

1. **Antes de crear PR**: Ejecuta `dotnet test --filter "Category=Architecture"` localmente
2. **En el PR**: El CI automáticamente valida arquitectura
3. **Si falla**: 
   - Los reviewers no pueden mergear
   - Debes arreglar las violaciones
   - Re-ejecutar tests y pushear cambios
4. **Si pasa**: PR puede ser mergeado (si otros checks también pasan)

## Excepciones

Las excepciones a estas reglas DEBEN:
1. Ser documentadas en archivo `.architecture-exception` en la raíz del proyecto
2. Incluir justificación técnica clara
3. Ser aprobadas por 2 arquitectos senior
4. Incluir plan de remediación

No hay excepciones temporales permitidas - toda excepción tiene duración indefinida una vez documentada.

## Recursos

- Especificación completa: [specs/001-first-test/spec.md](../specs/001-first-test/spec.md)
- Plan de implementación: [specs/001-first-test/plan.md](../specs/001-first-test/plan.md)
- Guía rápida: [specs/001-first-test/quickstart.md](../specs/001-first-test/quickstart.md)
- Guía de desarrollo: [DEVELOPMENT_GUIDE.md](../DEVELOPMENT_GUIDE.md#-validación-de-arquitectura)
