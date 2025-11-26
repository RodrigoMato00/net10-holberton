# Middleware Personalizado para Manejo de Errores con HTTP Cats

## ¿Qué es un Middleware?

Un **middleware** en ASP.NET Core es un componente que se ejecuta en el pipeline de la aplicación HTTP. Cada middleware puede:
- Procesar la petición antes de que llegue al siguiente middleware
- Procesar la respuesta después de que el siguiente middleware la genere
- Decidir si pasar la petición al siguiente middleware o terminar el pipeline

Los middlewares se ejecutan en el orden en que se registran en `Program.cs`.

## ¿Qué hace este Middleware?

Este middleware personalizado:
1. **Captura todas las excepciones** que ocurren en la aplicación
2. **Maneja diferentes tipos de errores** (404, 400, 500, etc.)
3. **Devuelve respuestas JSON** con información del error
4. **Incluye un enlace a la imagen de HTTP Cats** correspondiente al código de estado

## HTTP Cats

[HTTP Cats](https://http.cat/) es un sitio web que muestra imágenes de gatitos para cada código de estado HTTP. Es útil para visualizar y recordar los códigos HTTP de forma divertida.

**Ejemplos:**
- `https://http.cat/200` → Gatito para "OK"
- `https://http.cat/404` → Gatito para "Not Found"
- `https://http.cat/500` → Gatito para "Internal Server Error"

## Implementación del Middleware

### Paso 1: Crear la clase del Middleware

Crea el archivo `App.Api/Middleware/ErrorHandlingMiddleware.cs`:

```bash
mkdir -p App.Api/Middleware

cat > App.Api/Middleware/ErrorHandlingMiddleware.cs << 'EOF'
using System.Net;
using System.Text.Json;

namespace App.Api.Middleware;

public class ErrorHandlingMiddleware(RequestDelegate next, ILogger<ErrorHandlingMiddleware> logger)
{
    public async Task InvokeAsync(HttpContext context)
    {
        try
        {
            await next(context);
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "An unhandled exception occurred");
            await HandleExceptionAsync(context, ex);
        }
    }

    private static async Task HandleExceptionAsync(HttpContext context, Exception exception)
    {
        if (context.Response.HasStarted)
        {
            // Si ya empezó la respuesta, no intentes reescribir el body
            return;
        }

        context.Response.ContentType = "application/json";

        var statusCode = exception switch
        {
            KeyNotFoundException      => HttpStatusCode.NotFound,
            ArgumentNullException     => HttpStatusCode.BadRequest,
            ArgumentException         => HttpStatusCode.BadRequest,
            UnauthorizedAccessException => HttpStatusCode.Unauthorized,
            InvalidOperationException => HttpStatusCode.Conflict,
            _                         => HttpStatusCode.InternalServerError
        };

        context.Response.StatusCode = (int)statusCode;

        var response = new
        {
            statusCode = (int)statusCode,
            message = exception.Message,
            path = context.Request.Path,
            httpCatUrl = $"https://http.cat/{(int)statusCode}",
            timestamp = DateTime.UtcNow
        };

        var json = JsonSerializer.Serialize(response, new JsonSerializerOptions
        {
            WriteIndented = true
        });

        await context.Response.WriteAsync(json);
    }
}
EOF
```

### Paso 2: Registrar el Middleware en Program.cs

Actualiza `App.Api/Program.cs` para usar el middleware. Debe registrarse **antes** de los otros middlewares:

```bash
cat > App.Api/Program.cs << 'EOF'
using App.Core.Interfaces;
using App.Services;
using App.Api.Middleware;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container
builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

// Register services
builder.Services.AddScoped<IUserService, UserService>();

var app = builder.Build();

// Configure the HTTP request pipeline
// IMPORTANTE: El middleware de errores debe ir PRIMERO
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

## Explicación del Código

### 1. Estructura del Middleware

```csharp
public class ErrorHandlingMiddleware(RequestDelegate next, ILogger<ErrorHandlingMiddleware> logger)
{
    // ...
}
```

Esta sintaxis usa **primary constructor** (disponible desde C# 12), que es más concisa:
- `next`: Representa el siguiente middleware en el pipeline
- `logger`: Para registrar errores en los logs
- Los parámetros del constructor se pueden usar directamente en la clase sin necesidad de campos privados

### 2. Método InvokeAsync

```csharp
public async Task InvokeAsync(HttpContext context)
{
    try
    {
        await _next(context); // Pasa la petición al siguiente middleware
    }
    catch (Exception ex)
    {
        // Si hay una excepción, la capturamos y la manejamos
        await HandleExceptionAsync(context, ex);
    }
}
```

Este método:
- Envuelve la ejecución del siguiente middleware en un `try-catch`
- Si todo va bien, la petición continúa normalmente
- Si hay una excepción, la captura y la maneja

### 3. Verificación de Respuesta Iniciada

```csharp
if (context.Response.HasStarted)
{
    // Si ya empezó la respuesta, no intentes reescribir el body
    return;
}
```

Esta verificación es importante porque si la respuesta HTTP ya comenzó a enviarse al cliente, no podemos modificarla. Esto puede ocurrir si otro middleware ya escribió en el stream de respuesta.

### 4. Manejo de Excepciones

```csharp
var statusCode = exception switch
{
    KeyNotFoundException      => HttpStatusCode.NotFound,
    ArgumentNullException     => HttpStatusCode.BadRequest,
    ArgumentException         => HttpStatusCode.BadRequest,
    UnauthorizedAccessException => HttpStatusCode.Unauthorized,
    InvalidOperationException => HttpStatusCode.Conflict,
    _                         => HttpStatusCode.InternalServerError
};
```

Usa **pattern matching** (switch expression) para mapear diferentes tipos de excepciones a códigos HTTP:
- `KeyNotFoundException` → 404 Not Found
- `ArgumentNullException` → 400 Bad Request (debe ir antes de ArgumentException porque hereda de ella)
- `ArgumentException` → 400 Bad Request
- `UnauthorizedAccessException` → 401 Unauthorized
- `InvalidOperationException` → 409 Conflict
- Cualquier otra → 500 Internal Server Error

**Nota importante**: En los switch expressions, los patrones más específicos deben ir antes que los más generales. Como `ArgumentNullException` hereda de `ArgumentException`, debe ir primero.

### 5. Respuesta JSON con HTTP Cat

```csharp
var response = new
{
    statusCode = (int)statusCode,
    message = exception.Message,
    path = context.Request.Path,
    httpCatUrl = $"https://http.cat/{(int)statusCode}",
    timestamp = DateTime.UtcNow
};
```

La respuesta incluye:
- El código de estado HTTP
- El mensaje de error
- **El path de la petición** que causó el error (útil para debugging)
- **La URL de la imagen del gatito** correspondiente al código
- Un timestamp

## Ejemplo de Respuesta

Cuando ocurre un error 404, la respuesta será:

```json
{
  "statusCode": 404,
  "message": "User not found",
  "path": "/api/users/999",
  "httpCatUrl": "https://http.cat/404",
  "timestamp": "2024-01-15T10:30:00Z"
}
```

Puedes abrir `https://http.cat/404` en tu navegador para ver la imagen del gatito.

## Probar el Middleware

### 1. Probar con un error 404

Modifica temporalmente `UsersController` para lanzar una excepción:

```csharp
[HttpGet("{id}")]
public async Task<ActionResult<UserDto>> GetUser(int id)
{
    throw new KeyNotFoundException("User not found");
    // ... resto del código
}
```

Al hacer una petición GET a `/api/users/1`, recibirás una respuesta 404 con la información del HTTP Cat.

### 2. Probar con un error 400

```csharp
[HttpPost]
public async Task<ActionResult<UserDto>> CreateUser(CreateUserDto createUserDto)
{
    if (string.IsNullOrEmpty(createUserDto.Name))
    {
        throw new ArgumentException("Name is required");
    }
    // ... resto del código
}
```

### 3. Probar con un error 500

Cualquier excepción no manejada se convertirá en un 500:

```csharp
[HttpGet]
public async Task<ActionResult<IEnumerable<UserDto>>> GetUsers()
{
    throw new Exception("Something went wrong");
}
```

## Ventajas de este Middleware

1. **Centraliza el manejo de errores**: No necesitas try-catch en cada controller
2. **Respuestas consistentes**: Todas las respuestas de error tienen el mismo formato
3. **Logging automático**: Todos los errores se registran en los logs
4. **Información útil**: Incluye la URL del HTTP Cat para visualizar el código de error
5. **Fácil de extender**: Puedes agregar más tipos de excepciones fácilmente

## Orden de los Middlewares

El orden es **muy importante**. El middleware de errores debe ir **antes** de otros middlewares para poder capturar todas las excepciones:

```csharp
app.UseMiddleware<ErrorHandlingMiddleware>(); // PRIMERO
app.UseSwagger();
app.UseSwaggerUI();
app.UseHttpsRedirection();
app.UseAuthorization();
app.MapControllers();
```

## Compilar y Probar

```bash
# Compilar
dotnet build

# Ejecutar
cd App.Api
dotnet run
```

Luego prueba los endpoints y verás las respuestas de error con las URLs de HTTP Cats.

¡Disfruta de los gatitos! 🐱

