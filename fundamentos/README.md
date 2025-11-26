# Fundamentos de .NET y C#

Este directorio contiene ejercicios prácticos para aprender los fundamentos de .NET y C# usando la línea de comandos.

## Estructura

- `00-inicializar-proyecto.md` - Guía para crear y configurar el proyecto .NET
- `01-fizzbuzz.md` - Ejercicio FizzBuzz
- `02-contador-vocales.md` - Contador de vocales en una cadena
- `03-comprimir-string.md` - Compresión de cadenas (Run-Length Encoding)
- `04-palindromo.md` - Verificar si una palabra/frase es palíndromo
- `05-factorial.md` - Calcular el factorial de un número

## Requisitos previos

- .NET SDK 10.0 o superior instalado
- Terminal/Consola de comandos

## Verificar instalación

```bash
dotnet --version
```

Deberías ver: `10.0.100` o superior

## Configuración inicial

### 1. Crear el proyecto único para todos los ejercicios

```bash
dotnet new console -n Fundamentos
cd Fundamentos
```

### 2. Estructura del proyecto

Todos los ejercicios estarán en el mismo proyecto:
- `Program.cs` - Archivo principal con menú para elegir ejercicios
- `FizzBuzzSolution.cs` - Solución del ejercicio FizzBuzz
- `VowelCounterSolution.cs` - Solución del ejercicio Contador de Vocales
- `StringCompressionSolution.cs` - Solución del ejercicio Comprimir String
- `PalindromeSolution.cs` - Solución del ejercicio Palíndromo
- `FactorialSolution.cs` - Solución del ejercicio Factorial

## Cómo usar este repositorio

1. Comienza con `00-inicializar-proyecto.md` para crear el proyecto base
2. Sigue los ejercicios en orden (01, 02, 03, etc.)
3. Cada ejercicio te guiará para:
   - Agregar el archivo de solución correspondiente
   - Implementar la función requerida
   - Probar tu solución ejecutando el proyecto

## Metodología de trabajo

Cada ejercicio sigue este patrón:
1. **Program.cs**: Contiene casos de prueba que verifican tu solución
2. **Archivo Solution.cs**: Aquí escribes tu código para resolver el problema
3. **Ejecutar**: Al ejecutar `dotnet run`, verás un menú para elegir el ejercicio y si tu solución pasa todas las pruebas (✓) o falla (✗)

Esta metodología te ayuda a:
- Entender qué se espera de tu solución
- Verificar que tu código funciona correctamente
- Aprender a trabajar con casos de prueba
- Mantener todos los ejercicios organizados en un solo proyecto

## Comandos básicos de .NET CLI

```bash
# Crear nuevo proyecto de consola
dotnet new console -n Fundamentos

# Compilar proyecto
dotnet build

# Ejecutar proyecto
dotnet run

# Limpiar archivos de compilación
dotnet clean

# Ver información del SDK
dotnet --info
```

## Orden sugerido de ejercicios

1. **Inicializar proyecto** - Aprende lo básico
2. **FizzBuzz** - Lógica condicional y bucles
3. **Contador de vocales** - Manipulación de strings y bucles
4. **Comprimir string** - Algoritmos y lógica de programación
5. **Palíndromo** - Manipulación de strings y comparaciones
6. **Factorial** - Recursión y bucles

## Recursos adicionales

- [Documentación oficial de .NET](https://learn.microsoft.com/dotnet/)
- [Guía de C#](https://learn.microsoft.com/dotnet/csharp/)
- [.NET CLI Reference](https://learn.microsoft.com/dotnet/core/tools/)
