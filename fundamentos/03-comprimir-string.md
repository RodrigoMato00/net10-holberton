# Ejercicio: Comprimir String

## Descripción
Escribe una función que comprima una cadena de texto usando Run-Length Encoding. Si hay caracteres consecutivos repetidos, reemplázalos con el carácter seguido del número de repeticiones.

Ejemplos:
- "aaabbbcc" → "a3b3c2"
- "abc" → "abc" (no se comprime si no hay repeticiones)
- "aabbcc" → "a2b2c2"

## Pasos para agregar este ejercicio al proyecto

### 1. Crear el archivo de solución
Crea el archivo `StringCompressionSolution.cs`:

```bash
cat > StringCompressionSolution.cs << 'EOF'
namespace Fundamentos;

static class StringCompressionSolution
{
    // TODO: Implement this function
    // Compresses the string using Run-Length Encoding
    // Example: "aaabbbcc" -> "a3b3c2"
    // If there are no repetitions, returns the original string
    public static string Compress(string text)
    {
        // Write your code here
        return "";
    }
}
EOF
```

### 2. Agregar el método de pruebas en Program.cs
Abre `Program.cs` con tu editor y reemplaza el método `RunStringCompression()` con este código:

```csharp
static void RunStringCompression()
{
    Console.WriteLine("=== String Compression Tests ===\n");

    // Test cases
    TestCaseCompression("aaabbbcc", "a3b3c2");
    TestCaseCompression("abc", "abc");
    TestCaseCompression("aabbcc", "a2b2c2");
    TestCaseCompression("a", "a");
    TestCaseCompression("aa", "a2");
    TestCaseCompression("aaa", "a3");
    TestCaseCompression("", "");
    TestCaseCompression("abcdef", "abcdef");
    TestCaseCompression("aabbaa", "a2b2a2");
    TestCaseCompression("111222333", "132333");
    TestCaseCompression("Hello", "Hel2o");
    TestCaseCompression("Mississippi", "Mis2is2ip2i");

    Console.WriteLine("\n=== Interactive Test ===");
    Console.Write("Enter a string: ");
    string? text = Console.ReadLine();
    if (!string.IsNullOrEmpty(text))
    {
        string result = StringCompressionSolution.Compress(text);
        Console.WriteLine($"Original: {text}");
        Console.WriteLine($"Compressed: {result}");
    }
}

static void TestCaseCompression(string input, string expected)
{
    string result = StringCompressionSolution.Compress(input);
    string status = result == expected ? "✓" : "✗";
    Console.WriteLine($"{status} '{input}' -> Expected: '{expected}', Got: '{result}'");
}
```

**Importante:** Agrega el método `TestCaseCompression` dentro de la clase `Program`, al final de los otros métodos.

### 3. Compilar el proyecto
```bash
dotnet build
```

### 4. Ejecutar el proyecto
```bash
dotnet run
```

Ahora edita `StringCompressionSolution.cs` y escribe tu código en la función `Compress`.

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
