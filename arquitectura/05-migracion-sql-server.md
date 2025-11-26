# Migración de JSON a SQL Server

## Objetivo

Migrar la aplicación de usar archivos JSON como base de datos a usar **SQL Server**. :
- Crear un DbContext con Entity Framework Core
- Configurar SQL Server con Docker
- Realizar migraciones
- Actualizar el servicio para usar la base de datos

## Paso 1: Instalar los Paquetes Necesarios

Necesitamos instalar Entity Framework Core y el proveedor de SQL Server:

```bash
# En App.Data
cd App.Data
dotnet add package Microsoft.EntityFrameworkCore
dotnet add package Microsoft.EntityFrameworkCore.SqlServer
dotnet add package Microsoft.EntityFrameworkCore.Design

# En App.Api (necesario para las migraciones)
cd ../App.Api
dotnet add package Microsoft.EntityFrameworkCore.Design
```

## Paso 2: Crear el DbContext

Crea el archivo `App.Data/AppDbContext.cs`:

```bash
cat > App.Data/AppDbContext.cs << 'EOF'
using Microsoft.EntityFrameworkCore;
using App.Core.Models;

namespace App.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
    {
    }

    public DbSet<User> Users { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        // Configuración de la entidad User
        modelBuilder.Entity<User>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.Property(e => e.Name)
                  .IsRequired()
                  .HasMaxLength(100);
            entity.Property(e => e.Email)
                  .IsRequired()
                  .HasMaxLength(255);
            entity.Property(e => e.CreatedAt)
                  .IsRequired();
        });
    }
}
EOF
```

## Paso 3: Configurar la Cadena de Conexión

Actualiza `App.Api/appsettings.json`:

```bash
cat > App.Api/appsettings.json << 'EOF'
{
  "Logging": {
    "LogLevel": {
      "Default": "Information",
      "Microsoft.AspNetCore": "Warning"
    }
  },
  "AllowedHosts": "*",
  "ConnectionStrings": {
    "DefaultConnection": "Server=localhost,1433;Database=AppDb;User Id=sa;Password=YourStrong@Passw0rd;TrustServerCertificate=True;"
  }
}
EOF
```

**Nota:** Cambia `YourStrong@Passw0rd` por la contraseña que uses en tu contenedor Docker.

## Paso 4: Crear Docker Compose para SQL Server

Crea un archivo `docker-compose.yml` en la raíz del proyecto (fuera de `App.Api`):

```bash
# Asegúrate de estar en el directorio arquitectura
cat > docker-compose.yml << 'EOF'
version: '3.8'

services:
  sqlserver:
    image: mcr.microsoft.com/mssql/server:2022-latest
    container_name: app-sqlserver
    environment:
      - ACCEPT_EULA=Y
      - SA_PASSWORD=YourStrong@Passw0rd
      - MSSQL_PID=Developer
    ports:
      - "1433:1433"
    volumes:
      - sqlserver_data:/var/opt/mssql
    restart: unless-stopped

volumes:
  sqlserver_data:
EOF
```

## Paso 5: Iniciar SQL Server con Docker

```bash
# Iniciar el contenedor
docker-compose up -d

# Verificar que está corriendo
docker ps

# Ver los logs
docker logs app-sqlserver
```

**Comandos útiles:**
- `docker-compose up -d` - Inicia el contenedor en segundo plano
- `docker-compose down` - Detiene y elimina el contenedor
- `docker-compose logs -f sqlserver` - Ver logs en tiempo real
- `docker-compose restart sqlserver` - Reiniciar el contenedor

## Paso 6: Configurar Program.cs para usar DbContext

Actualiza `App.Api/Program.cs`:

```bash
cat > App.Api/Program.cs << 'EOF'
using App.Core.Interfaces;
using App.Services;
using App.Api.Middleware;
using App.Data;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container
builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

// Configure DbContext
var connectionString = builder.Configuration.GetConnectionString("DefaultConnection");
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlServer(connectionString));

// Register services
builder.Services.AddScoped<IUserService, UserService>();

var app = builder.Build();

// Configure the HTTP request pipeline
app.UseMiddleware<ErrorHandlingMiddleware>();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();
app.UseAuthorization();
app.MapControllers();

app.Run();
EOF
```

## Paso 7: Crear la Primera Migración

```bash
# Asegúrate de estar en el directorio de la solución (arquitectura)
# Crear la migración inicial
dotnet ef migrations add InitialCreate --project App.Data --startup-project App.Api

# Aplicar la migración a la base de datos
dotnet ef database update --project App.Data --startup-project App.Api
```

**Explicación:**
- `dotnet ef migrations add InitialCreate` - Crea los archivos de migración
- `dotnet ef database update` - Aplica las migraciones a la base de datos

## Paso 8: Actualizar UserService para usar DbContext

Ahora necesitamos modificar `UserService` para usar Entity Framework en lugar de JSON:

```bash
cat > App.Services/UserService.cs << 'EOF'
using App.Core.DTOs;
using App.Core.Interfaces;
using App.Core.Models;
using App.Data;
using Microsoft.EntityFrameworkCore;

namespace App.Services;

public class UserService : IUserService
{
    private readonly AppDbContext _context;

    public UserService(AppDbContext context)
    {
        _context = context;
    }

    public async Task<IEnumerable<UserDto>> GetAllUsersAsync()
    {
        var users = await _context.Users.ToListAsync();
        return users.Select(MapToDto);
    }

    public async Task<UserDto?> GetUserByIdAsync(int id)
    {
        var user = await _context.Users.FindAsync(id);
        return user == null ? null : MapToDto(user);
    }

    public async Task<UserDto> CreateUserAsync(CreateUserDto createUserDto)
    {
        var user = new User
        {
            Name = createUserDto.Name,
            Email = createUserDto.Email,
            CreatedAt = DateTime.UtcNow
        };

        _context.Users.Add(user);
        await _context.SaveChangesAsync();
        return MapToDto(user);
    }

    public async Task<UserDto?> UpdateUserAsync(int id, UpdateUserDto updateUserDto)
    {
        var user = await _context.Users.FindAsync(id);
        if (user == null)
        {
            return null;
        }

        user.Name = updateUserDto.Name;
        user.Email = updateUserDto.Email;
        user.UpdatedAt = DateTime.UtcNow;

        await _context.SaveChangesAsync();
        return MapToDto(user);
    }

    public async Task<bool> DeleteUserAsync(int id)
    {
        var user = await _context.Users.FindAsync(id);
        if (user == null)
        {
            return false;
        }

        _context.Users.Remove(user);
        await _context.SaveChangesAsync();
        return true;
    }

    private static UserDto MapToDto(User user)
    {
        return new UserDto
        {
            Id = user.Id,
            Name = user.Name,
            Email = user.Email,
            CreatedAt = user.CreatedAt,
            UpdatedAt = user.UpdatedAt
        };
    }
}
EOF
```

## Paso 9: Actualizar las Referencias del Proyecto

Asegúrate de que `App.Services` tenga referencia a `App.Data`:

```bash
cd App.Services
dotnet add reference ../App.Data/App.Data.csproj
```

## Paso 10: Compilar y Probar

```bash
# Compilar
dotnet build

# Ejecutar
cd App.Api
dotnet run
```

## Comandos Útiles de Migraciones

```bash
# Crear una nueva migración
dotnet ef migrations add NombreMigracion --project App.Data --startup-project App.Api

# Aplicar migraciones pendientes
dotnet ef database update --project App.Data --startup-project App.Api

# Revertir la última migración
dotnet ef database update NombreMigracionAnterior --project App.Data --startup-project App.Api

# Eliminar la última migración (sin aplicar)
dotnet ef migrations remove --project App.Data --startup-project App.Api

# Ver el script SQL de una migración
dotnet ef migrations script --project App.Data --startup-project App.Api
```

## Verificar la Base de Datos

Conectarte a SQL Server usando herramientas como:
- **Azure Data Studio** (gratuito, multiplataforma)
- **SQL Server Management Studio (SSMS)** (Windows)
- **DBeaver** (gratuito, multiplataforma)

**Datos de conexión:**
- Server: `localhost,1433`
- Username: `sa`
- Password: `YourStrong@Passw0rd`
- Database: `AppDb`

## Troubleshooting

### Error: "Cannot open database"
- Verifica que el contenedor Docker esté corriendo: `docker ps`
- Verifica la cadena de conexión en `appsettings.json`
- Asegúrate de haber ejecutado `dotnet ef database update`

### Error: "Login failed for user 'sa'"
- Verifica la contraseña en `docker-compose.yml` y `appsettings.json`
- Reinicia el contenedor: `docker-compose restart sqlserver`

### Error: "Port 1433 is already in use"
- Cambia el puerto en `docker-compose.yml`: `"1434:1433"`
- Actualiza la cadena de conexión: `Server=localhost,1434`


