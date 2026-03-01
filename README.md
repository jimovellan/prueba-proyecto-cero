# PruebaProyecto - Clean Architecture con .NET 10

## 📋 Descripción

Este es un proyecto base desarrollado siguiendo los principios de **Clean Architecture** utilizando **ASP.NET Core 10** con **Entity Framework Core** y **Swagger** para documentación interactiva.

## 🏗️ Estructura del Proyecto

```
PruebaProyecto/
├── src/
│   ├── PruebaProyecto.Domain/
│   │   ├── Models/              # Entidades del dominio
│   │   └── Repositories/        # Interfaces de repositorio
│   │
│   ├── PruebaProyecto.Application/
│   │   ├── ExternalServices/    # Interfaces de servicios externos
│   │   └── UsesCases/           # Lógica de negocio / Casos de uso
│   │
│   ├── PruebaProyecto.Infrastructure/
│   │   └── DataAccess/          # Contexto de EF Core e implementaciones
│   │
│   └── PruebaProyecto.Api/
│       ├── Configuration/       # Configuración (StartBootstrap.cs)
│       ├── Controllers/         # Controladores REST
│       ├── Dtos/               # Data Transfer Objects
│       ├── Program.cs          # Punto de entrada
│       ├── appsettings.json    # Configuración
│       └── appsettings.Development.json
│
├── test/
│   ├── PruebaProyecto.UnitTest/
│   └── PruebaProyecto.IntegrationTest/
│
├── VERSION                      # Archivo de versión
└── PruebaProyecto.sln          # Solución Visual Studio

```

## 🔗 Referencias entre Proyectos

```
PruebaProyecto.Application
    └── referencia → PruebaProyecto.Domain

PruebaProyecto.Infrastructure
    ├── referencia → PruebaProyecto.Application
    └── referencia → PruebaProyecto.Domain

PruebaProyecto.Api
    ├── referencia → PruebaProyecto.Infrastructure
    └── referencia → PruebaProyecto.Application

Test Projects
    ├── referencia → Domain y Application (UnitTest)
    └── referencia → Api e Infrastructure (IntegrationTest)
```

## ⚙️ Configuración

### Parámetro de Prefijo de Rutas

El proyecto soporta un prefijo configurable para todas las rutas de la API. Este se define en el archivo de configuración:

**appsettings.json:**
```json
{
  "ApiSettings": {
    "Path": ""
  }
}
```

- Dejar **vacío** para sin prefijo: `/api/health`
- Establecer a un valor: `/api/v1` → rutas serán `/api/v1/health`

### Swagger

Swagger está **habilitado solo en desarrollo** y respeta el parámetro `Path`:

- **Desarrollo**: Accesible en `/swagger` o `/{path}/swagger`
- **Producción**: No disponible

## 🚀 Primeros Pasos

### 1. Restaurar dependencias
```bash
dotnet restore
```

### 2. Compilar el proyecto
```bash
dotnet build
```

### 3. Ejecutar la aplicación
```bash
dotnet run --project src/PruebaProyecto.Api/PruebaProyecto.Api.csproj
```

### 4. Acceder a Swagger
```
https://localhost:5001/swagger
```

## 🧪 Tests

### Ejecutar tests unitarios
```bash
dotnet test test/PruebaProyecto.UnitTest/
```

### Ejecutar tests de integración
```bash
dotnet test test/PruebaProyecto.IntegrationTest/
```

### Ejecutar todos los tests
```bash
dotnet test
```

## 📦 NuGet Packages Inclusos

- **Swashbuckle.AspNetCore** - Swagger/OpenAPI
- **Microsoft.EntityFrameworkCore** - ORM
- **Microsoft.EntityFrameworkCore.SqlServer** - SQL Server Provider
- **xunit** - Framework de testing
- **Moq** - Mocking library

## 🏛️ Principios de Clean Architecture

### 1. **Domain Layer** (PruebaProyecto.Domain)
- Contiene las entidades y la lógica pura del dominio
- No tiene dependencias de otras capas
- Interfaces de repositorios

### 2. **Application Layer** (PruebaProyecto.Application)
- Implementa los casos de uso
- Orquesta las operaciones
- No tiene referencias directas a infraestructura
- Define interfaces para servicios externos

### 3. **Infrastructure Layer** (PruebaProyecto.Infrastructure)
- Implementa EntityFramework
- Implementa repositorios
- Implementa servicios externos

### 4. **API Layer** (PruebaProyecto.Api)
- Punto de entrada (API REST)
- Controladores
- DTOs para request/response
- Configuración centralizada en `StartBootstrap.cs`

## 🔧 Personalización

### Agregar un nuevo Modelo

1. **Domain/Models/**
```csharp
public class User : BaseEntity
{
    public string Name { get; set; }
    public string Email { get; set; }
}
```

2. **Domain/Repositories/**
```csharp
public interface IUserRepository : IRepository<User>
{
    Task<User?> GetByEmailAsync(string email, CancellationToken cancellationToken = default);
}
```

3. **Infrastructure/DataAccess/** - Implementar `IUserRepository`

4. **Application/UsesCases/** - Crear casos de uso

5. **Api/Controllers/** - Crear controlador
```csharp
[ApiController]
[Route("api/[controller]")]
public class UsersController : ControllerBase
{
    // Los use cases...
}
```

## 📝 Notas Importantes

- El archivo `StartBootstrap.cs` centraliza toda la configuración de servicios y middleware
- Swagger solo es visible en **desarrollo**
- Las migraciones de EF Core se pueden ejecutar con: `dotnet ef migrations add InitialCreate`
- Todos los namespaces siguen la estructura del proyecto
- El proyecto usa **nullable reference types** (habilitado por defecto)

## 📚 Enlaces Útiles

- [Clean Architecture - Robert C. Martin](https://blog.cleancoder.com/uncle-bob/2012/08/13/the-clean-architecture.html)
- [ASP.NET Core Documentation](https://docs.microsoft.com/aspnet/core)
- [Entity Framework Core](https://docs.microsoft.com/ef/core)
- [Swagger/OpenAPI](https://swagger.io)

---

**Creado**: Marzo 1, 2026 | **Framework**: .NET 10 | **Arquitectura**: Clean Architecture
