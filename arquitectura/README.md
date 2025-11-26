# Crear Solución con Arquitectura en Capas

Guía simple para crear una solución .NET con arquitectura en capas.

## Dependencias entre proyectos

```
API → Services → Data → Core
```

Pero Core no depende de nadie.

## Comandos para crear los proyectos

```bash
# Crear los proyectos
dotnet new webapi -n App.Api --use-controllers
dotnet new classlib -n App.Core
dotnet new classlib -n App.Services
dotnet new classlib -n App.Data
```

## Agregar referencias entre proyectos

```bash
# API depende de Services
dotnet add App.Api reference App.Services

# Services depende de Core y Data
dotnet add App.Services reference App.Core
dotnet add App.Services reference App.Data

# Data depende de Core
dotnet add App.Data reference App.Core
```

## Crear solución

```bash
# Crear solución para compilar todos los proyectos juntos
dotnet new sln -n App
dotnet sln add App.Api/App.Api.csproj
dotnet sln add App.Core/App.Core.csproj
dotnet sln add App.Services/App.Services.csproj
dotnet sln add App.Data/App.Data.csproj
```

## Agregar Swagger UI

```bash
# Instalar el paquete Swashbuckle
cd App.Api
dotnet add package Swashbuckle.AspNetCore
cd ..
```

En `App.Api/Program.cs`, reemplaza `builder.Services.AddOpenApi();` con:

```csharp
builder.Services.AddSwaggerGen();
```

Y reemplaza `app.MapOpenApi();` con:

```csharp
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}
```

## Ejecutar y probar

```bash
# Compilar todos los proyectos de la solución:
dotnet build
# Esto compilará: App.Core, App.Data, App.Services y App.Api (en ese orden por dependencias)

# Ejecutar la API
cd App.Api
dotnet run
cd ..
```

La API se ejecutará en `https://localhost:5001` o `http://localhost:5000` (verifica el puerto en la consola).

Para ver Swagger UI, abre en el navegador:
- `https://localhost:5001/swagger` o
- `http://localhost:5000/swagger`

## Estructura final

```
/App
│
├── App.sln
│
├── App.Api
│   ├── Controllers
│   ├── DTOs
│   ├── Program.cs
│   └── appsettings.json
│
├── App.Core
│   ├── Interfaces
│   ├── Models
│   ├── Enums
│   └── Exceptions
│
├── App.Services
│   ├── UserService.cs
│   ├── AuthService.cs
│   └── ProductService.cs
│
└── App.Data
    ├── DbContext
    ├── Repositories
    ├── Migrations
    └── EFConfigurations
```

## Notas

- Reemplaza `App` con el nombre que quieran
- Todos los proyectos se crean en el mismo directorio
- Las referencias se agregan desde el directorio raíz donde están todos los proyectos
