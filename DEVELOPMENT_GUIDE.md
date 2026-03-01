# GUÍA DE DESARROLLO - PruebaProyecto

## 📌 Convenciones de Código

### Naming
- **Espacios de nombres**: PascalCase - `PruebaProyecto.Domain.Models`
- **Clases**: PascalCase - `UserService`
- **Métodos**: PascalCase - `GetUserById`
- **Propiedades**: PascalCase - `UserName`
- **Variables locales**: camelCase - `userName`
- **Constantes**: UPPER_SNAKE_CASE - `MAX_USERS`
- **Interfaces**: Prefijo `I` + PascalCase - `IUserService`

### Estructura de Carpetas
```
Feature/
├── Commands/          (Comandos para modificar datos)
├── Queries/           (Consultas para obtener datos)
├── Models/            (Modelos de datos)
├── Validators/        (Validadores)
└── Dto/               (Data Transfer Objects)
```

## 📂 Agregando Nuevas Características

### 1. Crear Modelo en Domain

**Archivo**: `src/PruebaProyecto.Domain/Models/Product.cs`

```csharp
namespace PruebaProyecto.Domain.Models
{
    public class Product : BaseEntity
    {
        public string Name { get; set; }
        public string Description { get; set; }
        public decimal Price { get; set; }
    }
}
```

### 2. Crear Repositorio en Domain

**Archivo**: `src/PruebaProyecto.Domain/Repositories/IProductRepository.cs`

```csharp
namespace PruebaProyecto.Domain.Repositories
{
    public interface IProductRepository : IRepository<Product>
    {
        Task<IEnumerable<Product>> GetByPriceRangeAsync(
            decimal minPrice, 
            decimal maxPrice, 
            CancellationToken cancellationToken = default);
    }
}
```

### 3. Crear Use Case en Application

**Archivo**: `src/PruebaProyecto.Application/UsesCases/GetProductByIdUseCase.cs`

```csharp
namespace PruebaProyecto.Application.UsesCases
{
    public class GetProductByIdUseCase : IUseCase<int, ProductDto>
    {
        private readonly IProductRepository _repository;

        public GetProductByIdUseCase(IProductRepository repository)
        {
            _repository = repository;
        }

        public async Task<ProductDto> ExecuteAsync(int productId, CancellationToken cancellationToken = default)
        {
            var product = await _repository.GetByIdAsync(productId, cancellationToken);
            // Mapear y retornar
        }
    }
}
```

### 4. Crear Controlador en API

**Archivo**: `src/PruebaProyecto.Api/Controllers/ProductsController.cs`

```csharp
namespace PruebaProyecto.Api.Controllers
{
    [ApiController]
    [Route(\"api/[controller]\")]
    public class ProductsController : ControllerBase
    {
        private readonly GetProductByIdUseCase _getProductUseCase;

        public ProductsController(GetProductByIdUseCase getProductUseCase)
        {
            _getProductUseCase = getProductUseCase;
        }

        [HttpGet(\"{id}\")]
        public async Task<IActionResult> GetById(int id, CancellationToken cancellationToken)
        {
            var result = await _getProductUseCase.ExecuteAsync(id, cancellationToken);
            return Ok(result);
        }
    }
}
```

### 5. Registrar Dependencias

En `StartBootstrap.cs`, agregar en `AddApplicationServices`:

```csharp
services.AddScoped<GetProductByIdUseCase>();
services.AddScoped<IProductRepository, ProductRepository>();
```

## 🧪 Testing

### Unit Test

```csharp
public class GetProductByIdUseCaseTests
{
    [Fact]
    public async Task Execute_WithValidId_ReturnsProduct()
    {
        // Arrange
        var mockRepository = new Mock<IProductRepository>();
        var useCase = new GetProductByIdUseCase(mockRepository.Object);

        // Act
        var result = await useCase.ExecuteAsync(1);

        // Assert
        Assert.NotNull(result);
    }
}
```

## 🔄 Flujo de Trabajo

1. **Crear rama**: `git checkout -b feature/nombre-feature`
2. **Implementar cambios** siguiendo Clean Architecture
3. **Escribir tests** (Unit + Integration si aplica)
4. **Compilar**: `dotnet build`
5. **Tests**: `dotnet test`
6. **Commit**: `git commit -m \"feat: descripcion\"`

## 📋 Configuración de Base de Datos

### Agregar Migraración

```bash
dotnet ef migrations add InitialCreate --project src/PruebaProyecto.Infrastructure
```

### Actualizar Base de Datos

```bash
dotnet ef database update --project src/PruebaProyecto.Infrastructure
```

## 🏗️ Validación de Arquitectura

### Propósito

Los tests de validación de arquitectura garantizan que nuestro proyecto mantenga una **arquitectura limpia en capas** donde las dependencias fluyen unidireccionalmente de capas externas a internas.

**Reglas de arquitectura principales**:
- ✗ Domain NO puede referenciar Infrastructure
- ✗ Domain NO puede referenciar Application
- ✗ Application NO puede referenciar Infrastructure
- ✓ Infrastructure SI puede referenciar Domain y Application
- ✓ Api SI puede referenciar todas las capas

### Ejecutar Tests de Arquitectura

```bash
# Ejecutar solo tests de arquitectura
dotnet test --filter "Category=Architecture"

# Ejecutar con output detallado
dotnet test --filter "Category=Architecture" --logger "console;verbosity=detailed"

# Ejecutar test específico
dotnet test --filter "Name=Domain_Should_Not_Reference_Infrastructure"

# Ejecutar todos los tests (incluyendo arquitectura)
dotnet test
```

### Interpretar Resultados

**Éxito** ✓:
```
Domain_Should_Not_Reference_Infrastructure PASSED
Application_Should_Not_Reference_Infrastructure PASSED
```

**Fallo** ✗:
```
Architecture Violation Detected
Rule Violated: Domain.NoInfrastructure
Source Project: PruebaProyecto.Domain
Forbidden Reference: PruebaProyecto.Infrastructure
Location: src/PruebaProyecto.Domain/PruebaProyecto.Domain.csproj:42
```

### Cómo Arreglar Violaciones

Si un test de arquitectura falla:

1. **Identifica** el proyecto que viola la regla (Source Project)
2. **Localiza** el .csproj del proyecto violador
3. **Remueve** la línea `<ProjectReference>` al proyecto prohibido
4. **Si necesitas funcionalidad** del proyecto prohibido:
   - Define interfaces de inyección en la capa interna (Domain)
   - Implementa estas interfaces en la capa prohibida (Infrastructure)
   - Inyecta las implementaciones en la capa depende (Api)

Ejemplo correcto:
```xml
<!-- Domain.csproj - Define contrato -->
<ItemGroup>
  <!-- No hay referencias a Infrastructure aquí -->
</ItemGroup>

<!-- Infrastructure.csproj - Implementa contrato -->
<ItemGroup>
  <ProjectReference Include="../PruebaProyecto.Domain/..." />
</ItemGroup>

<!-- Api.csproj - Inyecta implementación -->
<ItemGroup>
  <ProjectReference Include="../PruebaProyecto.Domain/..." />
  <ProjectReference Include="../PruebaProyecto.Infrastructure/..." />
</ItemGroup>
```

Para detalles completos, ver: [specs/001-first-test/quickstart.md](specs/001-first-test/quickstart.md)

## 🛡️ Mejores Prácticas

✅ **Hacer**:
- Mantener capas desacopladas
- Usar interfaces para inyección de dependencias
- Escribir tests unitarios
- Documentar métodos públicos
- Usar async/await

❌ **No hacer**:
- Acceso directo a la base de datos desde controladores
- Métodos muy largos (máximo 20 líneas)
- Comentarios innecesarios
- Ignorar warnings del compilador
