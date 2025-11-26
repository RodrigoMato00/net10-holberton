# Inicializar Proyecto .NET

Esta guía te mostrará cómo inicializar un proyecto de consola en .NET usando la línea de comandos. Este proyecto contendrá todos los ejercicios de fundamentos.

## Crear el proyecto

```bash
dotnet new console -n Fundamentos
cd Fundamentos
```

## Configurar Program.cs con menú

Reemplaza el contenido de `Program.cs` con un menú para elegir ejercicios:

```bash
cat > Program.cs << 'EOF'
namespace Fundamentos;

class Program
{
    static void Main(string[] args)
    {
        ShowMenu();
    }

    static void ShowMenu()
    {
        Console.WriteLine("=== .NET Fundamentals Exercises ===\n");
        Console.WriteLine("Select an exercise:");
        Console.WriteLine("1. FizzBuzz");
        Console.WriteLine("2. Vowel Counter");
        Console.WriteLine("3. String Compression");
        Console.WriteLine("4. Palindrome");
        Console.WriteLine("5. Factorial");
        Console.WriteLine("0. Exit");
        Console.Write("\nEnter your choice: ");

        string? choice = Console.ReadLine();
        Console.WriteLine();

        switch (choice)
        {
            case "1":
                RunFizzBuzz();
                break;
            case "2":
                RunVowelCounter();
                break;
            case "3":
                RunStringCompression();
                break;
            case "4":
                RunPalindrome();
                break;
            case "5":
                RunFactorial();
                break;
            case "0":
                Console.WriteLine("Goodbye!");
                return;
            default:
                Console.WriteLine("Invalid choice. Please try again.");
                break;
        }

        Console.WriteLine("\nPress any key to return to menu...");
        Console.ReadKey();
        Console.Clear();
        ShowMenu();
    }

    static void RunFizzBuzz()
    {
        Console.WriteLine("FizzBuzz exercise not yet implemented.");
        Console.WriteLine("Follow the instructions in 01-fizzbuzz.md");
    }

    static void RunVowelCounter()
    {
        Console.WriteLine("Vowel Counter exercise not yet implemented.");
        Console.WriteLine("Follow the instructions in 02-contador-vocales.md");
    }

    static void RunStringCompression()
    {
        Console.WriteLine("String Compression exercise not yet implemented.");
        Console.WriteLine("Follow the instructions in 03-comprimir-string.md");
    }

    static void RunPalindrome()
    {
        Console.WriteLine("Palindrome exercise not yet implemented.");
        Console.WriteLine("Follow the instructions in 04-palindromo.md");
    }

    static void RunFactorial()
    {
        Console.WriteLine("Factorial exercise not yet implemented.");
        Console.WriteLine("Follow the instructions in 05-factorial.md");
    }
}
EOF
```

## Ver la estructura del proyecto

```bash
ls -la
```

O en Windows:
```bash
dir
```

## Estructura inicial del proyecto

Después de crear el proyecto, verás:
- `Program.cs` - Archivo principal con el método `Main` y menú de ejercicios
- `Fundamentos.csproj` - Archivo de configuración del proyecto

## Compilar el proyecto

```bash
dotnet build
```

## Ejecutar el proyecto

```bash
dotnet run
```

Verás un menú donde puedes elegir qué ejercicio ejecutar.

## Estructura para los ejercicios

En este proyecto:
- `Program.cs` - Contiene el menú y los métodos para ejecutar las pruebas de cada ejercicio
- Cada ejercicio tendrá su propio archivo de solución:
  - `FizzBuzzSolution.cs` - Para el ejercicio FizzBuzz
  - `VowelCounterSolution.cs` - Para el ejercicio Contador de Vocales
  - etc.

A medida que completes cada ejercicio, se agregará el código de pruebas en `Program.cs` siguiendo las instrucciones de cada ejercicio.

## Comandos útiles adicionales

### Ver todas las plantillas disponibles
```bash
dotnet new list
```

### Crear proyecto con versión específica de .NET
```bash
dotnet new console -n Fundamentos -f net10.0
```

### Ver versión de .NET instalada
```bash
dotnet --version
```

### Ver todos los SDKs instalados
```bash
dotnet --list-sdks
```

## Siguiente paso

Una vez que tengas el proyecto creado, puedes comenzar con el primer ejercicio: `01-fizzbuzz.md`
