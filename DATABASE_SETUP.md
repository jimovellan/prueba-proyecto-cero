# Configuración de Base de Datos - PruebaProyecto

## 📦 Requisitos

- SQL Server (localdb o remoto)
- .NET 10 SDK

## ⚙️ Pasos de Configuración

### 1. Connection String

Edita `appsettings.json` con tu conexión a SQL Server:

```json
{
  \"ConnectionStrings\": {
    \"DefaultConnection\": \"Server=(localdb)\\\\mssqllocaldb;Database=PruebaProyectoDB;Trusted_Connection=true;\"
  }
}
```

### 2. ConfigurarDbContext

En `Infrastructure/DataAccess/AppDbContext.cs`:

```csharp
protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
{
    if (!optionsBuilder.IsConfigured)
    {
        optionsBuilder.UseSqlServer(\"Server=(localdb)\\\\mssqllocaldb;Database=PruebaProyectoDB;Trusted_Connection=true;\");
    }
}
```

### 3. Registrar DbContext en StartBootstrap

```csharp
services.AddDbContext<AppDbContext>(options =>
    options.UseSqlServer(
        configuration.GetConnectionString(\"DefaultConnection\"),
        sqlOptions => sqlOptions.MigrationsAssembly(\"PruebaProyecto.Infrastructure\")));
```

### 4. Crear Primera Migración

```bash
dotnet ef migrations add InitialCreate \\
  --project src/PruebaProyecto.Infrastructure \\
  --startup-project src/PruebaProyecto.Api
```

Este comando:
- Crea una carpeta `Migrations` en Infrastructure
- Genera el archivo de migración con los cambios

### 5. Aplicar Migración

```bash
dotnet ef database update \\
  --project src/PruebaProyecto.Infrastructure \\
  --startup-project src/PruebaProyecto.Api
```

## 📝 Ejemplo de Migración

Archivo generado: `Migrations/20260301120000_InitialCreate.cs`

```csharp
using System;
using Microsoft.EntityFrameworkCore.Migrations;

namespace PruebaProyecto.Infrastructure.Migrations
{
    public partial class InitialCreate : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: \"Users\",
                columns: table => new
                {
                    Id = table.Column<int>(type: \"int\", nullable: false)
                        .Annotation(\"SqlServer:Identity\", \"1, 1\"),
                    FirstName = table.Column<string>(type: \"nvarchar(100)\", maxLength: 100, nullable: false),
                    LastName = table.Column<string>(type: \"nvarchar(100)\", maxLength: 100, nullable: false),
                    Email = table.Column<string>(type: \"nvarchar(255)\", maxLength: 255, nullable: false),
                    PhoneNumber = table.Column<string>(type: \"nvarchar(max)\", nullable: true),
                    CreatedAt = table.Column<DateTime>(type: \"datetime2\", nullable: false),
                    UpdatedAt = table.Column<DateTime>(type: \"datetime2\", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey(\"PK_Users\", x => x.Id);
                });

            migrationBuilder.CreateIndex(
                name: \"IX_Users_Email\",
                table: \"Users\",
                column: \"Email\",
                unique: true);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(name: \"Users\");
        }
    }
}
```

## 🔍 Comandos Útiles

### Listar Migraciones
```bash
dotnet ef migrations list \\
  --project src/PruebaProyecto.Infrastructure \\
  --startup-project src/PruebaProyecto.Api
```

### Eliminar Base de Datos
```bash
dotnet ef database drop \\
  --project src/PruebaProyecto.Infrastructure \\
  --startup-project src/PruebaProyecto.Api
```

### Script SQL de Migración
```bash
dotnet ef migrations script InitialCreate \\
  --project src/PruebaProyecto.Infrastructure \\
  --startup-project src/PruebaProyecto.Api \\
  --output migration.sql
```

### Deshacer Última Migración
```bash
dotnet ef migrations remove \\
  --project src/PruebaProyecto.Infrastructure \\
  --startup-project src/PruebaProyecto.Api
```

## 📊 Alternativas de Base de Datos

### PostgreSQL
```bash
dotnet add package Npgsql.EntityFrameworkCore.PostgreSQL
```

```csharp
services.AddDbContext<AppDbContext>(options =>
    options.UseNpgsql(configuration.GetConnectionString(\"DefaultConnection\")));
```

### MySQL/MariaDB
```bash
dotnet add package Pomelo.EntityFrameworkCore.MySql
```

```csharp
services.AddDbContext<AppDbContext>(options =>
    options.UseMySql(
        configuration.GetConnectionString(\"DefaultConnection\"),
        ServerVersion.AutoDetect(configuration.GetConnectionString(\"DefaultConnection\"))));
```

### SQLite
```bash
dotnet add package Microsoft.EntityFrameworkCore.Sqlite
```

```csharp
services.AddDbContext<AppDbContext>(options =>
    options.UseSqlite(configuration.GetConnectionString(\"DefaultConnection\")));
```

## 🆘 Solución de Problemas

### Error: \"No database provider found\"
```csharp
// Asegúrate de agregar el provider en ConfigureServices
services.AddDbContext<AppDbContext>(options =>
    options.UseSqlServer(...));
```

### Error: \"The Entity Framework Core tools version doesn't match\"
```bash
dotnet tool update --global dotnet-ef
```

### Error: \"One or more validations failed\"
Incrementa el nivel de logging:
```bash
dotnet ef database update --verbose
```

### Migraciones conflictivas
```bash
# Revertir a una migración específica
dotnet ef database update NombreMigracion
```

## 📚 Mejor Práctica

```csharp
// En Program.cs, aplicar migraciones automáticamente
using (var scope = app.Services.CreateScope())
{
    var dbContext = scope.ServiceProvider.GetRequiredService<AppDbContext>();
    await dbContext.Database.MigrateAsync();
}
```
