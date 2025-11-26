# Ejercicio: FizzBuzz

## Descripción
Escribe una función que, dado un número, retorne:
- "FizzBuzz" si el número es divisible por 3 y 5
- "Fizz" si el número es divisible por 3
- "Buzz" si el número es divisible por 5
- El número como string en caso contrario

## Pasos para agregar este ejercicio al proyecto

### 1. Crear el archivo de solución
Crea el archivo `FizzBuzzSolution.cs`:

```bash
cat > FizzBuzzSolution.cs << 'EOF'
namespace Fundamentos;

static class FizzBuzzSolution
{
    // TODO: Implement this function
    // Returns "FizzBuzz" if divisible by 3 and 5
    // Returns "Fizz" if divisible by 3
    // Returns "Buzz" if divisible by 5
    // Returns the number as string otherwise
    public static string GetFizzBuzz(int number)
    {
        // Write your code here
        return "";
    }
}
EOF
```

### 2. Agregar el método de pruebas en Program.cs
Abre `Program.cs` con tu editor y reemplaza el método `RunFizzBuzz()` con este código:

```csharp
static void RunFizzBuzz()
{
    Console.WriteLine("=== FizzBuzz Tests ===\n");

    // Test cases
    TestCase(1, "1");
    TestCase(2, "2");
    TestCase(3, "Fizz");
    TestCase(4, "4");
    TestCase(5, "Buzz");
    TestCase(6, "Fizz");
    TestCase(7, "7");
    TestCase(8, "8");
    TestCase(9, "Fizz");
    TestCase(10, "Buzz");
    TestCase(11, "11");
    TestCase(12, "Fizz");
    TestCase(13, "13");
    TestCase(14, "14");
    TestCase(15, "FizzBuzz");
    TestCase(30, "FizzBuzz");
    TestCase(100, "Buzz");

    Console.WriteLine("\n=== Running from 1 to 100 ===");
    for (int i = 1; i <= 100; i++)
    {
        Console.WriteLine(FizzBuzzSolution.GetFizzBuzz(i));
    }
}

static void TestCase(int number, string expected)
{
    string result = FizzBuzzSolution.GetFizzBuzz(number);
    string status = result == expected ? "✓" : "✗";
    Console.WriteLine($"{status} {number} -> Expected: '{expected}', Got: '{result}'");
}
```

**Importante:** Agrega el método `TestCase` dentro de la clase `Program`, al final de los otros métodos.

### 3. Compilar el proyecto
```bash
dotnet build
```

### 4. Ejecutar el proyecto
```bash
dotnet run
```

Ahora edita `FizzBuzzSolution.cs` y escribe tu código en la función `GetFizzBuzz`.



## Comandos de compilación y ejecución

```bash
# Compilar
dotnet build

# Ejecutar
dotnet run

# Compilar en modo Release (optimizado)
dotnet build -c Release

# Ejecutar versión Release
dotnet run -c Release
```
