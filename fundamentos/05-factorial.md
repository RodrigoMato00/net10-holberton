# Ejercicio: Factorial

## Descripción
Escribe una función que calcule el factorial de un número. El factorial de un número n (n!) es el producto de todos los números enteros positivos desde 1 hasta n.

- 0! = 1 (por definición)
- 1! = 1
- 5! = 5 × 4 × 3 × 2 × 1 = 120

## Pasos para agregar este ejercicio al proyecto

### 1. Crear el archivo de solución
Crea el archivo `FactorialSolution.cs`:

```bash
cat > FactorialSolution.cs << 'EOF'
namespace Fundamentos;

static class FactorialSolution
{
    // TODO: Implement this function
    // Calculates the factorial of a number
    // 0! = 1, 1! = 1, n! = n × (n-1) × ... × 2 × 1
    public static long CalculateFactorial(int n)
    {
        // Write your code here
        return 0;
    }
}
EOF
```

### 2. Agregar el método de pruebas en Program.cs
Abre `Program.cs` con tu editor y reemplaza el método `RunFactorial()` con este código:

```csharp
static void RunFactorial()
{
    Console.WriteLine("=== Factorial Tests ===\n");

    // Test cases
    TestCaseFactorial(0, 1);
    TestCaseFactorial(1, 1);
    TestCaseFactorial(2, 2);
    TestCaseFactorial(3, 6);
    TestCaseFactorial(4, 24);
    TestCaseFactorial(5, 120);
    TestCaseFactorial(6, 720);
    TestCaseFactorial(7, 5040);
    TestCaseFactorial(8, 40320);
    TestCaseFactorial(9, 362880);
    TestCaseFactorial(10, 3628800);

    Console.WriteLine("\n=== Interactive Test ===");
    Console.Write("Enter a number: ");
    string? input = Console.ReadLine();
    if (int.TryParse(input, out int number))
    {
        if (number < 0)
        {
            Console.WriteLine("Factorial is not defined for negative numbers");
        }
        else
        {
            long result = FactorialSolution.CalculateFactorial(number);
            Console.WriteLine($"{number}! = {result}");
        }
    }
    else
    {
        Console.WriteLine("Please enter a valid number");
    }
}

static void TestCaseFactorial(int number, long expected)
{
    long result = FactorialSolution.CalculateFactorial(number);
    string status = result == expected ? "✓" : "✗";
    Console.WriteLine($"{status} {number}! -> Expected: {expected}, Got: {result}");
}
```

**Importante:** Agrega el método `TestCaseFactorial` dentro de la clase `Program`, al final de los otros métodos.

### 3. Compilar el proyecto
```bash
dotnet build
```

### 4. Ejecutar el proyecto
```bash
dotnet run
```

Ahora edita `FactorialSolution.cs` y escribe tu código en la función `CalculateFactorial`.

Si tu solución es correcta, verás todas las pruebas con ✓.

## Comandos de compilación y ejecución

```bash
# Compilar
dotnet build

# Ejecutar
dotnet run

# Compilar en modo Release
dotnet build -c Release

# Ejecutar versión Release
dotnet run -c Release
```

## Nota sobre límites
- El factorial crece muy rápido
- Con `long` puedes calcular hasta aproximadamente 20!
- Para números mayores, necesitarías usar `BigInteger` de `System.Numerics`
