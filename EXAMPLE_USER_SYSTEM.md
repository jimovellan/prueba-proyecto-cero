# EJEMPLO COMPLETO - Sistema de Usuarios

Este documento muestra cómo implementar un sistema de gestión de usuarios siguiendo Clean Architecture.

## Estructura de Archivos

```
src/
├── PruebaProyecto.Domain/
│   ├── Models/
│   │   └── User.cs
│   └── Repositories/
│       └── IUserRepository.cs
│
├── PruebaProyecto.Application/
│   └── UsesCases/
│       ├── CreateUserUseCase.cs
│       ├── GetUserByIdUseCase.cs
│       └── GetAllUsersUseCase.cs
│
├── PruebaProyecto.Infrastructure/
│   └── DataAccess/
│       ├── AppDbContext.cs
│       └── UserRepository.cs
│
└── PruebaProyecto.Api/
    ├── Controllers/
    │   └── UsersController.cs
    └── Dtos/
        ├── CreateUserDto.cs
        └── UserResponseDto.cs
```

## 1. Domain Layer

### Models/User.cs
```csharp
namespace PruebaProyecto.Domain.Models
{
    public class User : BaseEntity
    {
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public string Email { get; set; }
        public string PhoneNumber { get; set; }
    }
}
```

### Repositories/IUserRepository.cs
```csharp
namespace PruebaProyecto.Domain.Repositories
{
    public interface IUserRepository : IRepository<User>
    {
        Task<User?> GetByEmailAsync(string email, CancellationToken cancellationToken = default);
        Task<IEnumerable<User>> GetByLastNameAsync(string lastName, CancellationToken cancellationToken = default);
    }
}
```

## 2. Application Layer

### UsesCases/CreateUserUseCase.cs
```csharp
namespace PruebaProyecto.Application.UsesCases
{
    public class CreateUserUseCase : IUseCase<CreateUserRequest, UserResponse>
    {
        private readonly IUserRepository _userRepository;

        public CreateUserUseCase(IUserRepository userRepository)
        {
            _userRepository = userRepository;
        }

        public async Task<UserResponse> ExecuteAsync(CreateUserRequest request, CancellationToken cancellationToken = default)
        {
            // Validar que el usuario no existe
            var existing = await _userRepository.GetByEmailAsync(request.Email, cancellationToken);
            if (existing != null)
            {
                throw new InvalidOperationException(\"El usuario ya existe\");
            }

            // Crear nuevo usuario
            var user = new User
            {
                FirstName = request.FirstName,
                LastName = request.LastName,
                Email = request.Email,
                PhoneNumber = request.PhoneNumber,
                CreatedAt = DateTime.UtcNow
            };

            await _userRepository.AddAsync(user, cancellationToken);

            return new UserResponse
            {
                Id = user.Id,
                FirstName = user.FirstName,
                LastName = user.LastName,
                Email = user.Email
            };
        }
    }
}
```

### UsesCases/GetUserByIdUseCase.cs
```csharp
namespace PruebaProyecto.Application.UsesCases
{
    public class GetUserByIdUseCase : IUseCase<int, UserResponse>
    {
        private readonly IUserRepository _userRepository;

        public GetUserByIdUseCase(IUserRepository userRepository)
        {
            _userRepository = userRepository;
        }

        public async Task<UserResponse> ExecuteAsync(int userId, CancellationToken cancellationToken = default)
        {
            var user = await _userRepository.GetByIdAsync(userId, cancellationToken);
            
            if (user == null)
            {
                throw new KeyNotFoundException(\"Usuario no encontrado\");
            }

            return new UserResponse
            {
                Id = user.Id,
                FirstName = user.FirstName,
                LastName = user.LastName,
                Email = user.Email
            };
        }
    }
}
```

## 3. Infrastructure Layer

### DataAccess/AppDbContext.cs
```csharp
using Microsoft.EntityFrameworkCore;
using PruebaProyecto.Domain.Models;

namespace PruebaProyecto.Infrastructure.DataAccess
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
        {
        }

        public DbSet<User> Users { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // Configurar User
            modelBuilder.Entity<User>(entity =>
            {
                entity.HasKey(e => e.Id);
                
                entity.Property(e => e.FirstName)
                    .IsRequired()
                    .HasMaxLength(100);

                entity.Property(e => e.LastName)
                    .IsRequired()
                    .HasMaxLength(100);

                entity.Property(e => e.Email)
                    .IsRequired()
                    .HasMaxLength(255);

                entity.HasIndex(e => e.Email)
                    .IsUnique();
            });
        }
    }
}
```

### DataAccess/UserRepository.cs
```csharp
using Microsoft.EntityFrameworkCore;
using PruebaProyecto.Domain.Models;
using PruebaProyecto.Domain.Repositories;

namespace PruebaProyecto.Infrastructure.DataAccess
{
    public class UserRepository : IUserRepository
    {
        private readonly AppDbContext _context;

        public UserRepository(AppDbContext context)
        {
            _context = context;
        }

        public async Task<User?> GetByIdAsync(int id, CancellationToken cancellationToken = default)
        {
            return await _context.Users.FirstOrDefaultAsync(u => u.Id == id, cancellationToken);
        }

        public async Task<IEnumerable<User>> GetAllAsync(CancellationToken cancellationToken = default)
        {
            return await _context.Users.ToListAsync(cancellationToken);
        }

        public async Task AddAsync(User entity, CancellationToken cancellationToken = default)
        {
            await _context.Users.AddAsync(entity, cancellationToken);
            await _context.SaveChangesAsync(cancellationToken);
        }

        public async Task UpdateAsync(User entity, CancellationToken cancellationToken = default)
        {
            _context.Users.Update(entity);
            await _context.SaveChangesAsync(cancellationToken);
        }

        public async Task DeleteAsync(User entity, CancellationToken cancellationToken = default)
        {
            _context.Users.Remove(entity);
            await _context.SaveChangesAsync(cancellationToken);
        }

        public async Task<User?> GetByEmailAsync(string email, CancellationToken cancellationToken = default)
        {
            return await _context.Users.FirstOrDefaultAsync(u => u.Email == email, cancellationToken);
        }

        public async Task<IEnumerable<User>> GetByLastNameAsync(string lastName, CancellationToken cancellationToken = default)
        {
            return await _context.Users
                .Where(u => u.LastName == lastName)
                .ToListAsync(cancellationToken);
        }
    }
}
```

## 4. API Layer

### Dtos/CreateUserDto.cs
```csharp
namespace PruebaProyecto.Api.Dtos
{
    public class CreateUserDto
    {
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public string Email { get; set; }
        public string PhoneNumber { get; set; }
    }
}
```

### Dtos/UserResponseDto.cs
```csharp
namespace PruebaProyecto.Api.Dtos
{
    public class UserResponseDto
    {
        public int Id { get; set; }
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public string Email { get; set; }
    }
}
```

### Controllers/UsersController.cs
```csharp
using Microsoft.AspNetCore.Mvc;
using PruebaProyecto.Api.Dtos;
using PruebaProyecto.Application.UsesCases;

namespace PruebaProyecto.Api.Controllers
{
    /// <summary>
    /// Controlador para la gestión de usuarios.
    /// </summary>
    [ApiController]
    [Route(\"api/[controller]\")]
    public class UsersController : ControllerBase
    {
        private readonly CreateUserUseCase _createUserUseCase;
        private readonly GetUserByIdUseCase _getUserByIdUseCase;
        private readonly GetAllUsersUseCase _getAllUsersUseCase;

        public UsersController(
            CreateUserUseCase createUserUseCase,
            GetUserByIdUseCase getUserByIdUseCase,
            GetAllUsersUseCase getAllUsersUseCase)
        {
            _createUserUseCase = createUserUseCase;
            _getUserByIdUseCase = getUserByIdUseCase;
            _getAllUsersUseCase = getAllUsersUseCase;
        }

        /// <summary>
        /// Obtiene todos los usuarios.
        /// </summary>
        [HttpGet]
        public async Task<ActionResult<IEnumerable<UserResponseDto>>> GetAll(CancellationToken cancellationToken)
        {
            var users = await _getAllUsersUseCase.ExecuteAsync(cancellationToken);
            return Ok(users);
        }

        /// <summary>
        /// Obtiene un usuario por ID.
        /// </summary>
        [HttpGet(\"{id}\")]
        public async Task<ActionResult<UserResponseDto>> GetById(int id, CancellationToken cancellationToken)
        {
            try
            {
                var user = await _getUserByIdUseCase.ExecuteAsync(id, cancellationToken);
                return Ok(user);
            }
            catch (KeyNotFoundException)
            {
                return NotFound();
            }
        }

        /// <summary>
        /// Crea un nuevo usuario.
        /// </summary>
        [HttpPost]
        public async Task<ActionResult<UserResponseDto>> Create([FromBody] CreateUserDto dto, CancellationToken cancellationToken)
        {
            try
            {
                var result = await _createUserUseCase.ExecuteAsync(
                    new CreateUserRequest 
                    { 
                        FirstName = dto.FirstName,
                        LastName = dto.LastName,
                        Email = dto.Email,
                        PhoneNumber = dto.PhoneNumber
                    }, 
                    cancellationToken);
                
                return CreatedAtAction(nameof(GetById), new { id = result.Id }, result);
            }
            catch (InvalidOperationException ex)
            {
                return BadRequest(ex.Message);
            }
        }
    }
}
```

## 5. Registrar en StartBootstrap.cs

```csharp
public static IServiceCollection AddApplicationServices(
    this IServiceCollection services, 
    IConfiguration configuration)
{
    // EF Core
    services.AddDbContext<AppDbContext>(options =>
        options.UseSqlServer(configuration.GetConnectionString(\"DefaultConnection\")));

    // Repositorios
    services.AddScoped<IUserRepository, UserRepository>();

    // Use Cases
    services.AddScoped<CreateUserUseCase>();
    services.AddScoped<GetUserByIdUseCase>();
    services.AddScoped<GetAllUsersUseCase>();

    // Controladores y otros servicios...
    services.AddControllers();
    AddSwaggerConfiguration(services, configuration);

    return services;
}
```

## 6. Tests Unitarios

```csharp
public class CreateUserUseCaseTests
{
    [Fact]
    public async Task Execute_WithValidData_CreatesUser()
    {
        // Arrange
        var mockRepository = new Mock<IUserRepository>();
        mockRepository
            .Setup(x => x.GetByEmailAsync(It.IsAny<string>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync((User)null);

        var useCase = new CreateUserUseCase(mockRepository.Object);
        var request = new CreateUserRequest 
        { 
            FirstName = \"John\",
            LastName = \"Doe\",
            Email = \"john@example.com\",
            PhoneNumber = \"1234567890\"
        };

        // Act
        var result = await useCase.ExecuteAsync(request);

        // Assert
        Assert.NotNull(result);
        Assert.Equal(\"John\", result.FirstName);
        mockRepository.Verify(x => x.AddAsync(It.IsAny<User>(), It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task Execute_WithExistingEmail_ThrowsException()
    {
        // Arrange
        var mockRepository = new Mock<IUserRepository>();
        mockRepository
            .Setup(x => x.GetByEmailAsync(It.IsAny<string>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(new User { Id = 1, Email = \"john@example.com\" });

        var useCase = new CreateUserUseCase(mockRepository.Object);

        // Act & Assert
        await Assert.ThrowsAsync<InvalidOperationException>(
            () => useCase.ExecuteAsync(new CreateUserRequest { Email = \"john@example.com\" }));
    }
}
```

## Próximos Pasos

1. Implementar validación con FluentValidation
2. Agregar logging con Serilog
3. Implementar paginación
4. Agregar filtros y búsqueda
5. Implementar autenticación y autorización
