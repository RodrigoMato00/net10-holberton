# Ejercicio: Palíndromo

## Descripción
Escribe una función que determine si una palabra o frase es un palíndromo (se lee igual de izquierda a derecha que de derecha a izquierda). La función debe ignorar espacios y ser case-insensitive.

Ejemplos:
- "racecar" → true
- "level" → true
- "hello" → false
- "A man a plan a canal Panama" → true

## Pasos para agregar este ejercicio al proyecto

### 1. Crear el archivo de solución
Crea el archivo `PalindromeSolution.cs`:

```bash
cat > PalindromeSolution.cs << 'EOF'
namespace Fundamentos;

static class PalindromeSolution
{
    // TODO: Implement this function
    // Determines if the text is a palindrome
    // Must ignore spaces and be case-insensitive
    // Example: "A man a plan a canal Panama" -> true
    public static bool IsPalindrome(string text)
    {
        // Write your code here
        return false;
    }
}
EOF
```

### 2. Agregar el método de pruebas en Program.cs
Abre `Program.cs` con tu editor y reemplaza el método `RunPalindrome()` con este código:

```csharp
static void RunPalindrome()
{
    Console.WriteLine("=== Palindrome Tests ===\n");

    // Test cases
    TestCasePalindrome("racecar", true);
    TestCasePalindrome("level", true);
    TestCasePalindrome("hello", false);
    TestCasePalindrome("A man a plan a canal Panama", true);
    TestCasePalindrome("A", true);
    TestCasePalindrome("ab", false);
    TestCasePalindrome("aba", true);
    TestCasePalindrome("", true);
    TestCasePalindrome("radar", true);
    TestCasePalindrome("level", true);
    TestCasePalindrome("house", false);
    TestCasePalindrome("A man a plan a canal Panama", true);
    TestCasePalindrome("Not a palindrome", false);
    TestCasePalindrome("12321", true);
    TestCasePalindrome("12345", false);

    Console.WriteLine("\n=== Interactive Test ===");
    Console.Write("Enter a word or phrase: ");
    string? text = Console.ReadLine();
    if (!string.IsNullOrEmpty(text))
    {
        bool isPalindrome = PalindromeSolution.IsPalindrome(text);
        Console.WriteLine($"'{text}' {(isPalindrome ? "is" : "is NOT")} a palindrome");
    }
}

static void TestCasePalindrome(string text, bool expected)
{
    bool result = PalindromeSolution.IsPalindrome(text);
    string status = result == expected ? "✓" : "✗";
    Console.WriteLine($"{status} '{text}' -> Expected: {expected}, Got: {result}");
}
```

**Importante:** Agrega el método `TestCasePalindrome` dentro de la clase `Program`, al final de los otros métodos.

### 3. Compilar el proyecto
```bash
dotnet build
```

### 4. Ejecutar el proyecto
```bash
dotnet run
```

Ahora edita `PalindromeSolution.cs` y escribe tu código en la función `IsPalindrome`.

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
