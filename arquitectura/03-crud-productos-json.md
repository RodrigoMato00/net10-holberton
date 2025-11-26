# CRUD de Productos con JSON

## Objetivo

Replicar lo que se hizo con usuarios, pero ahora con una entidad más compleja: **Productos (Products)**. Esta entidad incluirá un **enum** para las categorías, lo que la hace más interesante.

## Requisitos de la Entidad Product

Tu entidad `Product` debe tener las siguientes propiedades:

- `Id` (int): Identificador único
- `Name` (string): Nombre del producto
- `Description` (string): Descripción del producto
- `Price` (decimal): Precio del producto
- `Stock` (int): Cantidad en stock
- `Category` (enum): Categoría del producto (ver más abajo)
- `CreatedAt` (DateTime): Fecha de creación
- `UpdatedAt` (DateTime?): Fecha de actualización (nullable)

## Paso 1: Crear el Enum de Categorías

Primero, crea un enum para las categorías de productos. Las categorías deben ser:

- `Electronics`
- `Clothing`
- `Books`
- `Food`
- `Sports`
- `Home`
- `Other`

**Instrucciones:**
1. Crea una carpeta `Enums` dentro de `App.Core`
2. Crea el archivo `ProductCategory.cs` con el enum
3. El enum debe estar en el namespace `App.Core.Enums`

## Paso 2: Crear el Modelo Product

Crea el modelo `Product` en `App.Core/Models/Product.cs` con todas las propiedades mencionadas arriba.

**Recuerda:**
- Agrega Data Annotations para validación:
  - `Name`: Required, StringLength(200)
  - `Description`: StringLength(1000) (opcional, no required)
  - `Price`: Required, debe ser mayor a 0 (usa `Range`)
  - `Stock`: Required, debe ser mayor o igual a 0 (usa `Range`)
  - `Category`: Required
- Todos los mensajes de error en inglés

## Paso 3: Crear los DTOs

Crea tres DTOs en `App.Core/DTOs/`:

### ProductDto.cs
- `Id` (int)
- `Name` (string)
- `Description` (string)
- `Price` (decimal)
- `Stock` (int)
- `Category` (enum - ProductCategory)
- `CreatedAt` (DateTime)
- `UpdatedAt` (DateTime?)

### CreateProductDto.cs
- `Name` (string) - Required, StringLength(200)
- `Description` (string) - StringLength(1000), opcional
- `Price` (decimal) - Required, Range mayor a 0
- `Stock` (int) - Required, Range mayor o igual a 0
- `Category` (enum - ProductCategory) - Required

### UpdateProductDto.cs
- Mismas propiedades y validaciones que `CreateProductDto`

**Nota:** No olvides agregar `using System.ComponentModel.DataAnnotations;` y `using App.Core.Enums;` en cada DTO.

## Paso 4: Crear la Interface IProductService

Crea `App.Core/Interfaces/IProductService.cs` con los siguientes métodos:

- `Task<IEnumerable<ProductDto>> GetAllProductsAsync()`
- `Task<ProductDto?> GetProductByIdAsync(int id)`
- `Task<ProductDto> CreateProductAsync(CreateProductDto createProductDto)`
- `Task<ProductDto?> UpdateProductAsync(int id, UpdateProductDto updateProductDto)`
- `Task<bool> DeleteProductAsync(int id)`

## Paso 5: Implementar ProductService

Crea `App.Services/ProductService.cs` que implemente `IProductService`.

**Características:**
- Usa JSON como base de datos (similar a `UserService`)
- El archivo JSON debe llamarse `products.json`
- Usa el mismo patrón de `LoadProducts()` y `SaveProducts()`
- El `_filePath` debe inicializarse directamente en la declaración del campo
- Implementa todos los métodos de la interface
- Usa un método privado `MapToDto` para convertir de `Product` a `ProductDto`

**Importante:**
- El ID se genera automáticamente (máximo ID + 1)
- `CreatedAt` se establece al crear
- `UpdatedAt` se establece al actualizar
- Al actualizar, solo actualiza las propiedades que vienen en el DTO

## Paso 6: Crear el Controller

Crea `App.Api/Controllers/ProductsController.cs` con los siguientes endpoints:

- `GET /api/products` - Obtener todos los productos
- `GET /api/products/{id}` - Obtener un producto por ID
- `POST /api/products` - Crear un nuevo producto
- `PUT /api/products/{id}` - Actualizar un producto
- `DELETE /api/products/{id}` - Eliminar un producto

**Recuerda:**
- Usa `[ApiController]` y `[Route("api/[controller]")]`
- Los métodos deben ser `async Task<ActionResult<...>>`
- Usa los códigos HTTP correctos:
  - `Ok()` para respuestas exitosas
  - `CreatedAtAction()` para crear
  - `NotFound()` cuando no se encuentra
  - `NoContent()` para actualizar/eliminar exitosamente

## Paso 7: Configurar Dependency Injection

Actualiza `App.Api/Program.cs` para registrar el servicio:

```csharp
builder.Services.AddScoped<IProductService, ProductService>();
```

## Paso 8: Compilar y Probar

1. Compila la solución:
   ```bash
   dotnet build
   ```

2. Ejecuta la API:
   ```bash
   cd App.Api
   dotnet run
   ```

3. Abre Swagger en `https://localhost:5001/swagger`

4. Prueba los endpoints:
   - Crea algunos productos con diferentes categorías
   - Obtén todos los productos
   - Obtén un producto por ID
   - Actualiza un producto
   - Elimina un producto
   - Prueba validaciones (precio negativo, stock negativo, etc.)

## Validaciones a Probar

Asegúrate de que las siguientes validaciones funcionen:

- ✅ Crear producto sin nombre → Error
- ✅ Crear producto con precio negativo → Error
- ✅ Crear producto con stock negativo → Error
- ✅ Crear producto sin categoría → Error
- ✅ Crear producto con datos válidos → Éxito
- ✅ Actualizar producto inexistente → 404 Not Found
- ✅ Eliminar producto inexistente → 404 Not Found

## Estructura de Archivos Esperada

Al finalizar, deberías tener:

```
App.Core/
  ├── Enums/
  │   └── ProductCategory.cs
  ├── Models/
  │   └── Product.cs
  ├── DTOs/
  │   ├── ProductDto.cs
  │   ├── CreateProductDto.cs
  │   └── UpdateProductDto.cs
  └── Interfaces/
      └── IProductService.cs

App.Services/
  └── ProductService.cs

App.Api/
  ├── Controllers/
  │   └── ProductsController.cs
  └── Program.cs (actualizado)
```

## Tips

- Revisa el código de `UserService` y `UsersController` como referencia
- El enum se serializa/deserializa automáticamente con JSON
- Usa `decimal` para precios (no `double` o `float`) para evitar problemas de precisión
- El `Range` attribute funciona así: `[Range(0.01, double.MaxValue, ErrorMessage = "...")]` para decimal
- Para int: `[Range(0, int.MaxValue, ErrorMessage = "...")]`

¡Buena suerte!

