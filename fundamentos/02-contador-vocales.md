# Ejercicio: Contador de Vocales

## Descripción
Escribe una función que cuente cuántas vocales (a, e, i, o, u) hay en una cadena de texto. La función debe ser case-insensitive (no distinguir entre mayúsculas y minúsculas).

## Pasos para agregar este ejercicio al proyecto

### 1. Crear el archivo de solución
Crea el archivo `VowelCounterSolution.cs`:

```bash
cat > VowelCounterSolution.cs << 'EOF'
namespace Fundamentos;

static class VowelCounterSolution
{
    // TODO: Implement this function
    // Counts vowels (a, e, i, o, u) in the text
    // Must be case-insensitive
    public static int CountVowels(string text)
    {
        // Write your code here
        return 0;
    }
}
EOF
```

### 2. Agregar el método de pruebas en Program.cs
Abre `Program.cs` con tu editor y reemplaza el método `RunVowelCounter()` con este código:

```csharp
static void RunVowelCounter()
{
    Console.WriteLine("=== Vowel Counter Tests ===\n");

    // Test cases
    TestCaseVowel("Hello", 2);
    TestCaseVowel("World", 1);
    TestCaseVowel("Hello World", 3);
    TestCaseVowel("aeiou", 5);
    TestCaseVowel("AEIOU", 5);
    TestCaseVowel("bcdfg", 0);
    TestCaseVowel("", 0);
    TestCaseVowel("Programming", 3);
    TestCaseVowel("C# is great", 3);
    TestCaseVowel("123456", 0);
    TestCaseVowel("a e i o u", 5);

    Console.WriteLine("\n=== Interactive Test ===");
    Console.Write("Enter a phrase: ");
    string? text = Console.ReadLine();
    if (!string.IsNullOrEmpty(text))
    {
        int count = VowelCounterSolution.CountVowels(text);
        Console.WriteLine($"The text '{text}' has {count} vowel(s)");
    }
}

static void TestCaseVowel(string text, int expected)
{
    int result = VowelCounterSolution.CountVowels(text);
    string status = result == expected ? "✓" : "✗";
    Console.WriteLine($"{status} '{text}' -> Expected: {expected}, Got: {result}");
}
```

**Importante:** Agrega el método `TestCaseVowel` dentro de la clase `Program`, al final de los otros métodos.

### 3. Compilar el proyecto
```bash
dotnet build
```

### 4. Ejecutar el proyecto
```bash
dotnet run
```

Ahora edita `VowelCounterSolution.cs` y escribe tu código en la función `CountVowels`.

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
