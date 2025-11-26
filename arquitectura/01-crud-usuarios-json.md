# CRUD de Usuarios con JSON como Base de Datos

Esta guía te mostrará cómo implementar un CRUD completo de usuarios usando un archivo JSON como base de datos.

## Paso 1: Limpiar archivos de ejemplo

```bash
# Eliminar el controller de ejemplo (si existe)
rm -f App.Api/Controllers/WeatherForecastController.cs

# Eliminar el archivo WeatherForecast.cs (si existe)
rm -f App.Api/WeatherForecast.cs
```

## Paso 2: Crear el Model en Core

```bash
cat > App.Core/Models/User.cs << 'EOF'
namespace App.Core.Models;

public class User
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime? UpdatedAt { get; set; }
}
EOF
```

## Paso 3: Crear DTOs en Core

```bash
mkdir -p App.Core/DTOs

cat > App.Core/DTOs/UserDto.cs << 'EOF'
namespace App.Core.DTOs;

public class UserDto
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public DateTime CreatedAt { get; set; }
    public DateTime? UpdatedAt { get; set; }
}
EOF

cat > App.Core/DTOs/CreateUserDto.cs << 'EOF'
namespace App.Core.DTOs;

public class CreateUserDto
{
    public string Name { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
}
EOF

cat > App.Core/DTOs/UpdateUserDto.cs << 'EOF'
namespace App.Core.DTOs;

public class UpdateUserDto
{
    public string Name { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
}
EOF
```

## Paso 4: Crear Interface del Servicio en Core

```bash
cat > App.Core/Interfaces/IUserService.cs << 'EOF'
using App.Core.DTOs;

namespace App.Core.Interfaces;

public interface IUserService
{
    Task<IEnumerable<UserDto>> GetAllUsersAsync();
    Task<UserDto?> GetUserByIdAsync(int id);
    Task<UserDto> CreateUserAsync(CreateUserDto createUserDto);
    Task<UserDto?> UpdateUserAsync(int id, UpdateUserDto updateUserDto);
    Task<bool> DeleteUserAsync(int id);
}
EOF
```

## Paso 5: Implementar el Servicio

```bash
cat > App.Services/UserService.cs << 'EOF'
using System.Text.Json;
using App.Core.DTOs;
using App.Core.Interfaces;
using App.Core.Models;

namespace App.Services;

public class UserService : IUserService
{
    private readonly string _filePath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "users.json");
    private List<User> _users;

    public UserService() => _users = LoadUsers();

    private List<User> LoadUsers()
    {
        if (!File.Exists(_filePath))
        {
            return new List<User>();
        }

        var json = File.ReadAllText(_filePath);
        if (string.IsNullOrWhiteSpace(json))
        {
            return new List<User>();
        }

        return JsonSerializer.Deserialize<List<User>>(json) ?? new List<User>();
    }

    private void SaveUsers()
    {
        var json = JsonSerializer.Serialize(_users, new JsonSerializerOptions
        {
            WriteIndented = true
        });
        File.WriteAllText(_filePath, json);
    }

    public Task<IEnumerable<UserDto>> GetAllUsersAsync()
    {
        _users = LoadUsers();
        var users = _users.Select(MapToDto);
        return Task.FromResult(users);
    }

    public Task<UserDto?> GetUserByIdAsync(int id)
    {
        _users = LoadUsers();
        var user = _users.FirstOrDefault(u => u.Id == id);
        return Task.FromResult(user == null ? null : MapToDto(user));
    }

    public Task<UserDto> CreateUserAsync(CreateUserDto createUserDto)
    {
        _users = LoadUsers();
        var maxId = _users.Count > 0 ? _users.Max(u => u.Id) : 0;

        var user = new User
        {
            Id = maxId + 1,
            Name = createUserDto.Name,
            Email = createUserDto.Email,
            CreatedAt = DateTime.UtcNow
        };

        _users.Add(user);
        SaveUsers();
        return Task.FromResult(MapToDto(user));
    }

    public Task<UserDto?> UpdateUserAsync(int id, UpdateUserDto updateUserDto)
    {
        _users = LoadUsers();
        var existingUser = _users.FirstOrDefault(u => u.Id == id);
        if (existingUser == null)
        {
            return Task.FromResult<UserDto?>(null);
        }

        existingUser.Name = updateUserDto.Name;
        existingUser.Email = updateUserDto.Email;
        existingUser.UpdatedAt = DateTime.UtcNow;
        SaveUsers();
        return Task.FromResult<UserDto?>(MapToDto(existingUser));
    }

    public Task<bool> DeleteUserAsync(int id)
    {
        _users = LoadUsers();
        var user = _users.FirstOrDefault(u => u.Id == id);
        if (user == null)
        {
            return Task.FromResult(false);
        }

        _users.Remove(user);
        SaveUsers();
        return Task.FromResult(true);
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

## Paso 6: Crear el Controller

```bash
mkdir -p App.Api/Controllers

cat > App.Api/Controllers/UsersController.cs << 'EOF'
using Microsoft.AspNetCore.Mvc;
using App.Core.DTOs;
using App.Core.Interfaces;

namespace App.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class UsersController : ControllerBase
{
    private readonly IUserService _userService;

    public UsersController(IUserService userService)
    {
        _userService = userService;
    }

    // GET: api/users
    [HttpGet]
    public async Task<ActionResult<IEnumerable<UserDto>>> GetUsers()
    {
        var users = await _userService.GetAllUsersAsync();
        return Ok(users);
    }

    // GET: api/users/5
    [HttpGet("{id}")]
    public async Task<ActionResult<UserDto>> GetUser(int id)
    {
        var user = await _userService.GetUserByIdAsync(id);
        if (user == null)
        {
            return NotFound();
        }
        return Ok(user);
    }

    // POST: api/users
    [HttpPost]
    public async Task<ActionResult<UserDto>> CreateUser(CreateUserDto createUserDto)
    {
        var user = await _userService.CreateUserAsync(createUserDto);
        return CreatedAtAction(nameof(GetUser), new { id = user.Id }, user);
    }

    // PUT: api/users/5
    [HttpPut("{id}")]
    public async Task<IActionResult> UpdateUser(int id, UpdateUserDto updateUserDto)
    {
        var user = await _userService.UpdateUserAsync(id, updateUserDto);
        if (user == null)
        {
            return NotFound();
        }
        return NoContent();
    }

    // DELETE: api/users/5
    [HttpDelete("{id}")]
    public async Task<IActionResult> DeleteUser(int id)
    {
        var result = await _userService.DeleteUserAsync(id);
        if (!result)
        {
            return NotFound();
        }
        return NoContent();
    }
}
EOF
```

## Paso 7: Configurar Program.cs

Abre `App.Api/Program.cs` y reemplaza todo el contenido con:

```bash
cat > App.Api/Program.cs << 'EOF'
using App.Core.Interfaces;
using App.Services;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container
builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

// Register services
builder.Services.AddScoped<IUserService, UserService>();

var app = builder.Build();

// Configure the HTTP request pipeline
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

## Paso 8: Compilar y ejecutar

```bash
# Compilar la solución
dotnet build

# Ejecutar la API
cd App.Api
dotnet run
cd ..
```

## Paso 9: Probar en Swagger

1. Abre el navegador en: `https://localhost:5001/swagger` (o el puerto que muestre)
2. Prueba los endpoints:
   - **GET /api/users** - Obtener todos los usuarios
   - **POST /api/users** - Crear un usuario
   - **GET /api/users/{id}** - Obtener un usuario por ID
   - **PUT /api/users/{id}** - Actualizar un usuario
   - **DELETE /api/users/{id}** - Eliminar un usuario

## Estructura de archivos creados

```
App.Core/
├── Models/
│   └── User.cs
├── DTOs/
│   ├── UserDto.cs
│   ├── CreateUserDto.cs
│   └── UpdateUserDto.cs
└── Interfaces/
    └── IUserService.cs

App.Services/
└── UserService.cs

App.Api/
└── Controllers/
    └── UsersController.cs
```

## Notas

- El archivo `users.json` se creará automáticamente en el directorio de ejecución cuando crees el primer usuario
- El archivo JSON se guarda en el directorio `bin/Debug/net10.0/` cuando ejecutas la aplicación
- Cada DTO está en su propio archivo siguiendo buenas prácticas
- La lógica de almacenamiento JSON está directamente en el servicio, sin repositorio innecesario

## Nota sobre Sintaxis Moderna de C#

### 1. Inicialización Directa de Campos

El campo `_filePath` se inicializa directamente en su declaración:

```csharp
private readonly string _filePath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "users.json");
```

**Diferencia con la sintaxis tradicional:**

```csharp
// Sintaxis tradicional (inicialización en el constructor)
private readonly string _filePath;

public UserService()
{
    _filePath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "users.json");
    _users = LoadUsers();
}

// Sintaxis moderna (inicialización directa)
private readonly string _filePath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "users.json");

public UserService() => _users = LoadUsers();
```

**Ambas hacen exactamente lo mismo**, pero la segunda es más concisa y moderna. Esta sintaxis está disponible desde versiones anteriores de .NET y es la forma recomendada cuando el valor se puede calcular en tiempo de compilación o es una expresión simple.

### 2. Expression-Bodied Members

En el constructor de `UserService` se usa la sintaxis de **expression-bodied member**:

```csharp
public UserService() => _users = LoadUsers();
```

**Diferencia con la sintaxis tradicional:**

```csharp
// Sintaxis tradicional (bloque de código)
public UserService()
{
    _users = LoadUsers();
}

// Sintaxis expression-bodied (más concisa)
public UserService() => _users = LoadUsers();
```

**Ambas hacen exactamente lo mismo**, pero la segunda es más concisa y moderna. Se usa `=>` cuando:
- El constructor, método o propiedad tiene una sola expresión
- No necesitas un bloque de código con múltiples líneas

