# Soluciones para Live Coding - Fundamentos .NET

Este documento contiene las soluciones de todos los ejercicios con comentarios detallados para explicar paso a paso durante el live coding.

---

## Ejercicio 1: FizzBuzz

### Solución paso a paso

```csharp
// Namespace: Agrupa clases relacionadas y evita conflictos de nombres
// Es como una "carpeta" lógica que organiza tu código
// Todos los archivos del proyecto usan el mismo namespace "Fundamentos"
// Esto permite que las clases se encuentren entre sí
namespace Fundamentos;

// static class: Una clase que no puede ser instanciada (no se crean objetos de ella)
// Solo contiene métodos estáticos que se pueden llamar directamente
// Ejemplo: FizzBuzzSolution.GetFizzBuzz(15) - no necesitamos crear un objeto
static class FizzBuzzSolution
{
    // public: El método es accesible desde otras clases
    // static: El método pertenece a la clase, no a una instancia
    // string: Tipo de dato que retorna (un texto)
    // GetFizzBuzz: Nombre del método
    // (int number): Parámetro de entrada, un número entero
    public static string GetFizzBuzz(int number)
    {
        // Paso 1: Verificar el caso más específico primero
        // Si el número es divisible por 3 Y por 5, retornamos "FizzBuzz"
        // Usamos el operador módulo (%) para verificar divisibilidad
        // number % 3 == 0 significa "el resto de dividir number entre 3 es 0"
        if (number % 3 == 0 && number % 5 == 0)
        {
            return "FizzBuzz";
        }
        // Paso 2: Si no es divisible por ambos, verificamos si es divisible por 3
        // Importante: usamos else if para que no se ejecuten múltiples condiciones
        else if (number % 3 == 0)
        {
            return "Fizz";
        }
        // Paso 3: Si no es divisible por 3, verificamos si es divisible por 5
        else if (number % 5 == 0)
        {
            return "Buzz";
        }
        // Paso 4: Si no cumple ninguna condición, retornamos el número como string
        // Usamos ToString() para convertir el int a string
        else
        {
            return number.ToString();
        }
    }
}
```

### Puntos clave para explicar:

1. **Namespace**:
   - Organiza y agrupa clases relacionadas
   - Evita conflictos de nombres (puedes tener dos clases con el mismo nombre en namespaces diferentes)
   - Es como una "carpeta" lógica para tu código
   - Todos los archivos del proyecto deben usar el mismo namespace para que se encuentren entre sí
   - Sintaxis moderna: `namespace Fundamentos;` (sin llaves) es equivalente a `namespace Fundamentos { ... }`

2. **static class**:
   - No se pueden crear instancias (objetos) de esta clase
   - Solo contiene métodos estáticos
   - Útil para agrupar funciones relacionadas sin necesidad de crear objetos
   - Ejemplo: `FizzBuzzSolution.GetFizzBuzz(15)` - llamamos directamente sin crear un objeto

3. **public static**:
   - `public`: Accesible desde otras clases
   - `static`: Pertenece a la clase, no a una instancia
   - Se llama directamente: `Clase.Metodo()` en lugar de `objeto.Metodo()`

4. **Operador módulo (%)**: Explica que `number % 3` devuelve el resto de la división
5. **Operadores lógicos**: `&&` significa "Y" (ambas condiciones deben ser verdaderas)
6. **Orden de las condiciones**: Es importante verificar el caso más específico primero
7. **else if**: Evita que se ejecuten múltiples bloques de código
8. **ToString()**: Método para convertir números a strings

### Versión alternativa (más concisa):

```csharp
public static string GetFizzBuzz(int number)
{
    // Enfoque diferente: construimos el string paso a paso
    string output = "";

    // Si es divisible por 3, agregamos "Fizz"
    if (number % 3 == 0) output += "Fizz";

    // Si es divisible por 5, agregamos "Buzz"
    if (number % 5 == 0) output += "Buzz";

    // Si output está vacío, significa que no era divisible por 3 ni 5
    // En ese caso, retornamos el número como string
    // Operador ternario: condición ? valorSiVerdadero : valorSiFalso
    return output == "" ? number.ToString() : output;
}
```

---

## Ejercicio 2: Contador de Vocales

### Solución paso a paso

```csharp
namespace Fundamentos;

static class VowelCounterSolution
{
    public static int CountVowels(string text)
    {
        // Paso 1: Inicializar un contador en 0
        // Este contador llevará la cuenta de cuántas vocales encontramos
        int count = 0;

        // Paso 2: Definir qué caracteres consideramos vocales
        // Incluimos mayúsculas y minúsculas para ser case-insensitive
        string vowels = "aeiouAEIOU";

        // Paso 3: Iterar sobre cada carácter en el texto
        // foreach recorre cada elemento de una colección (en este caso, cada char del string)
        foreach (char character in text)
        {
            // Paso 4: Verificar si el carácter actual es una vocal
            // El método Contains() verifica si un string contiene un carácter específico
            if (vowels.Contains(character))
            {
                // Paso 5: Si es una vocal, incrementamos el contador
                // count++ es equivalente a count = count + 1
                count++;
            }
        }

        // Paso 6: Retornar el total de vocales encontradas
        return count;
    }
}
```

### Puntos clave para explicar:

1. **Inicialización de variables**: Siempre inicializar contadores en 0
2. **Strings como colecciones**: Un string es una secuencia de caracteres
3. **foreach**: Bucle que itera sobre cada elemento de una colección
4. **Contains()**: Método útil para verificar si un string contiene un carácter
5. **Incremento**: `count++` es una forma abreviada de incrementar

### Versión alternativa usando LINQ:

```csharp
using System.Linq;

public static int CountVowels(string text)
{
    // LINQ permite hacer consultas sobre colecciones de forma declarativa
    // Count() cuenta cuántos elementos cumplen una condición
    // La expresión lambda (c => ...) define la condición
    return text.Count(c => "aeiouAEIOU".Contains(c));
}
```

**Nota**: Explicar LINQ solo si los estudiantes ya tienen conocimientos avanzados.

---

## Ejercicio 3: Comprimir String (Run-Length Encoding)

### Solución paso a paso

```csharp
namespace Fundamentos;

static class StringCompressionSolution
{
    public static string Compress(string text)
    {
        // Paso 1: Manejar el caso especial de string vacío o null
        // Si el texto está vacío, no hay nada que comprimir
        if (string.IsNullOrEmpty(text))
        {
            return text;
        }

        // Paso 2: Inicializar variables para construir el resultado
        string result = "";              // String donde construiremos la salida
        char currentChar = text[0];      // El carácter que estamos procesando actualmente
        int count = 1;                   // Contador de cuántas veces aparece consecutivamente

        // Paso 3: Iterar desde el segundo carácter hasta el final
        // Empezamos en 1 porque ya procesamos el primer carácter (índice 0)
        for (int i = 1; i < text.Length; i++)
        {
            // Paso 4: Comparar el carácter actual con el que estamos contando
            if (text[i] == currentChar)
            {
                // Si es el mismo carácter, incrementamos el contador
                count++;
            }
            else
            {
                // Si es un carácter diferente, significa que terminó la secuencia actual
                // Paso 5: Agregar el carácter y su conteo al resultado
                result += currentChar;

                // Solo agregamos el número si hay más de una repetición
                // Esto evita agregar "1" innecesariamente (ej: "a" en lugar de "a1")
                if (count > 1)
                {
                    result += count;
                }

                // Paso 6: Actualizar para procesar el nuevo carácter
                currentChar = text[i];
                count = 1;  // Reiniciamos el contador para el nuevo carácter
            }
        }

        // Paso 7: No olvidar agregar el último grupo de caracteres
        // Esto es necesario porque el bucle termina antes de procesar el último grupo
        result += currentChar;
        if (count > 1)
        {
            result += count;
        }

        return result;
    }
}
```

### Puntos clave para explicar:

1. **Validación de entrada**: Siempre verificar casos especiales (null, vacío)
2. **Índices de arrays**: Los strings son arrays de caracteres, el primer índice es 0
3. **Comparación de caracteres**: `==` compara valores, no referencias
4. **Concatenación de strings**: `+=` agrega al final del string
5. **Procesar el último elemento**: Importante recordar procesar el último grupo después del bucle
6. **Optimización**: No agregar "1" si solo hay un carácter (ej: "a" no "a1")

### Ejemplo de ejecución paso a paso:

Para "aaabbbcc":
- i=1: 'a' == 'a' → count = 2
- i=2: 'a' == 'a' → count = 3
- i=3: 'b' != 'a' → agregar "a3", currentChar='b', count=1
- i=4: 'b' == 'b' → count = 2
- i=5: 'b' == 'b' → count = 3
- i=6: 'c' != 'b' → agregar "b3", currentChar='c', count=1
- i=7: fin del bucle → agregar "c2"
- Resultado: "a3b3c2"

---

## Ejercicio 4: Palíndromo

### Solución paso a paso

```csharp
namespace Fundamentos;

static class PalindromeSolution
{
    public static bool IsPalindrome(string text)
    {
        // Paso 1: Normalizar el texto
        // Convertimos a minúsculas para hacer la comparación case-insensitive
        // Eliminamos espacios porque "A man a plan" debe ser tratado como "amanaplan"
        string normalized = text.ToLower().Replace(" ", "");

        // Paso 2: Obtener la longitud del texto normalizado
        int length = normalized.Length;

        // Paso 3: Comparar caracteres desde ambos extremos
        // Solo necesitamos iterar hasta la mitad porque comparamos ambos lados
        // Si length es 5, comparamos: 0 con 4, 1 con 3, y 2 con 2 (el del medio no importa)
        for (int i = 0; i < length / 2; i++)
        {
            // Paso 4: Comparar el carácter del inicio con el del final
            // normalized[i] es el carácter desde el inicio
            // normalized[length - 1 - i] es el carácter desde el final
            // length - 1 porque los índices van de 0 a length-1
            // - i para ir moviéndonos hacia el centro
            if (normalized[i] != normalized[length - 1 - i])
            {
                // Si encontramos una diferencia, no es palíndromo
                return false;
            }
        }

        // Paso 5: Si llegamos aquí, todos los caracteres coincidieron
        return true;
    }
}
```

### Puntos clave para explicar:

1. **Normalización**: Convertir a un formato estándar antes de comparar
2. **ToLower()**: Convierte todo a minúsculas
3. **Replace()**: Reemplaza espacios con string vacío (los elimina)
4. **División entera**: `length / 2` con enteros da la mitad redondeada hacia abajo
5. **Índices desde el final**: `length - 1 - i` accede desde el final
6. **Early return**: Si encontramos una diferencia, podemos retornar inmediatamente

### Ejemplo de ejecución paso a paso:

Para "racecar" (normalizado):
- length = 7
- i=0: comparar 'r' (índice 0) con 'r' (índice 6) → igual ✓
- i=1: comparar 'a' (índice 1) con 'a' (índice 5) → igual ✓
- i=2: comparar 'c' (índice 2) con 'c' (índice 4) → igual ✓
- i=3: no se ejecuta (3 < 7/2 = 3 es falso)
- Resultado: true

### Versión alternativa usando Array.Reverse:

```csharp
public static bool IsPalindrome(string text)
{
    // Enfoque diferente: invertir el string y comparar
    string normalized = text.ToLower().Replace(" ", "");

    // Convertir a array de caracteres
    char[] characters = normalized.ToCharArray();

    // Invertir el array
    Array.Reverse(characters);

    // Convertir de vuelta a string
    string reversed = new string(characters);

    // Comparar el original con el invertido
    return normalized == reversed;
}
```

**Ventaja**: Más fácil de entender
**Desventaja**: Menos eficiente (crea más objetos en memoria)

---

## Ejercicio 5: Factorial

### Solución paso a paso (iterativa)

```csharp
namespace Fundamentos;

static class FactorialSolution
{
    public static long CalculateFactorial(int n)
    {
        // Paso 1: Manejar casos base
        // Por definición matemática: 0! = 1 y 1! = 1
        if (n <= 1)
        {
            return 1;
        }

        // Paso 2: Inicializar el resultado
        // Usamos long en lugar de int porque los factoriales crecen muy rápido
        // int solo puede almacenar hasta ~2 mil millones
        // long puede almacenar hasta ~9 trillones
        long factorial = 1;

        // Paso 3: Multiplicar todos los números del 1 al n
        // Empezamos en 1 y vamos hasta n (inclusive)
        for (int i = 1; i <= n; i++)
        {
            // Multiplicamos el resultado acumulado por el número actual
            // *= es equivalente a: factorial = factorial * i
            factorial *= i;
        }

        return factorial;
    }
}
```

### Puntos clave para explicar:

1. **Casos base**: Siempre manejar los casos especiales primero
2. **Tipos de datos**: `long` vs `int` - explicar por qué usamos long
3. **Acumulador**: `factorial` acumula el resultado de las multiplicaciones
4. **Operador *=**: Forma abreviada de multiplicar y asignar
5. **Bucle inclusivo**: `i <= n` incluye el valor n

### Ejemplo de ejecución paso a paso:

Para n = 5:
- factorial = 1
- i=1: factorial = 1 * 1 = 1
- i=2: factorial = 1 * 2 = 2
- i=3: factorial = 2 * 3 = 6
- i=4: factorial = 6 * 4 = 24
- i=5: factorial = 24 * 5 = 120
- Resultado: 120

### Solución recursiva (alternativa):

```csharp
public static long CalculateFactorial(int n)
{
    // Caso base: si n es 0 o 1, el factorial es 1
    if (n <= 1)
    {
        return 1;
    }

    // Caso recursivo: n! = n * (n-1)!
    // La función se llama a sí misma con un valor menor
    return n * CalculateFactorial(n - 1);
}
```

### Puntos clave de la recursión:

1. **Caso base**: Condición que detiene la recursión
2. **Llamada recursiva**: La función se llama a sí misma
3. **Problema más pequeño**: Cada llamada resuelve un problema más pequeño
4. **Stack**: Explicar cómo funciona la pila de llamadas

### Ejemplo de ejecución recursiva:

Para n = 5:
```
CalculateFactorial(5)
  → 5 * CalculateFactorial(4)
    → 4 * CalculateFactorial(3)
      → 3 * CalculateFactorial(2)
        → 2 * CalculateFactorial(1)
          → 1 (caso base)
        → 2 * 1 = 2
      → 3 * 2 = 6
    → 4 * 6 = 24
  → 5 * 24 = 120
```

**Ventaja de recursión**: Código más elegante y cercano a la definición matemática
**Desventaja**: Puede causar stack overflow para valores grandes

---

## Consejos generales para live coding

1. **Empieza con casos simples**: Resuelve primero el caso más básico
2. **Piensa en voz alta**: Explica tu proceso de pensamiento
3. **Haz preguntas**: "¿Qué necesitamos hacer primero?"
4. **Maneja errores**: Si algo falla, explícales por qué y cómo corregirlo
5. **Muestra alternativas**: Después de la solución básica, muestra versiones optimizadas
6. **Usa ejemplos**: Dibuja o escribe ejemplos en papel/pizarra
7. **Paso a paso**: No escribas todo el código de una vez, construye gradualmente

---

## Orden sugerido para explicar

1. **FizzBuzz** - Introduce operadores básicos y condicionales
2. **Contador de Vocales** - Introduce bucles y strings
3. **Factorial** - Introduce acumuladores y bucles numéricos
4. **Palíndromo** - Introduce algoritmos más complejos
5. **Comprimir String** - Introduce algoritmos de procesamiento de strings

Este orden va de lo más simple a lo más complejo, construyendo sobre conceptos previos.

