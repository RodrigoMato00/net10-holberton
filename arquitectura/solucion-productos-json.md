# Solución: Servicio de Productos con JSON

## Objetivo

Este archivo contiene la **solución completa** del servicio de Productos usando JSON, como referencia para el ejercicio del archivo `03-crud-productos-json.md`.

## Implementar ProductService con JSON

```bash
cat > App.Services/ProductService.cs << 'EOF'
using System.Text.Json;
using App.Core.DTOs;
using App.Core.Interfaces;
using App.Core.Models;

namespace App.Services;

public class ProductService : IProductService
{
    private readonly string _filePath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "products.json");
    private List<Product> _products;

    public ProductService()
    {
        _products = LoadProducts();
    }

    private List<Product> LoadProducts()
    {
        if (!File.Exists(_filePath))
        {
            return new List<Product>();
        }

        var json = File.ReadAllText(_filePath);
        if (string.IsNullOrWhiteSpace(json))
        {
            return new List<Product>();
        }

        return JsonSerializer.Deserialize<List<Product>>(json) ?? new List<Product>();
    }

    private void SaveProducts()
    {
        var json = JsonSerializer.Serialize(_products, new JsonSerializerOptions
        {
            WriteIndented = true
        });
        File.WriteAllText(_filePath, json);
    }

    public Task<IEnumerable<ProductDto>> GetAllProductsAsync()
    {
        _products = LoadProducts();
        var products = _products.Select(MapToDto);
        return Task.FromResult(products);
    }

    public Task<ProductDto?> GetProductByIdAsync(int id)
    {
        _products = LoadProducts();
        var product = _products.FirstOrDefault(p => p.Id == id);
        return Task.FromResult(product == null ? null : MapToDto(product));
    }

    public Task<ProductDto> CreateProductAsync(CreateProductDto createProductDto)
    {
        _products = LoadProducts();
        var maxId = _products.Count > 0 ? _products.Max(p => p.Id) : 0;

        var product = new Product
        {
            Id = maxId + 1,
            Name = createProductDto.Name,
            Description = createProductDto.Description,
            Price = createProductDto.Price,
            Stock = createProductDto.Stock,
            Category = createProductDto.Category,
            CreatedAt = DateTime.UtcNow
        };

        _products.Add(product);
        SaveProducts();
        return Task.FromResult(MapToDto(product));
    }

    public Task<ProductDto?> UpdateProductAsync(int id, UpdateProductDto updateProductDto)
    {
        _products = LoadProducts();
        var existingProduct = _products.FirstOrDefault(p => p.Id == id);
        if (existingProduct == null)
        {
            return Task.FromResult<ProductDto?>(null);
        }

        existingProduct.Name = updateProductDto.Name;
        existingProduct.Description = updateProductDto.Description;
        existingProduct.Price = updateProductDto.Price;
        existingProduct.Stock = updateProductDto.Stock;
        existingProduct.Category = updateProductDto.Category;
        existingProduct.UpdatedAt = DateTime.UtcNow;
        SaveProducts();
        return Task.FromResult<ProductDto?>(MapToDto(existingProduct));
    }

    public Task<bool> DeleteProductAsync(int id)
    {
        _products = LoadProducts();
        var product = _products.FirstOrDefault(p => p.Id == id);
        if (product == null)
        {
            return Task.FromResult(false);
        }

        _products.Remove(product);
        SaveProducts();
        return Task.FromResult(true);
    }

    private static ProductDto MapToDto(Product product)
    {
        return new ProductDto
        {
            Id = product.Id,
            Name = product.Name,
            Description = product.Description,
            Price = product.Price,
            Stock = product.Stock,
            Category = product.Category,
            CreatedAt = product.CreatedAt,
            UpdatedAt = product.UpdatedAt
        };
    }
}
EOF
```

## Registrar el Servicio en Program.cs

Actualiza `App.Api/Program.cs` para registrar `IProductService`:

```csharp
builder.Services.AddScoped<IProductService, ProductService>();
```

## Notas

- El archivo `products.json` se creará automáticamente en `App.Api/bin/Debug/net10.0/products.json` cuando crees el primer producto
- La estructura es idéntica a `UserService`, solo cambia la entidad y las propiedades específicas de Product
- El enum `ProductCategory` se serializa/deserializa automáticamente con JSON
