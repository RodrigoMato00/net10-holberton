# Data Annotations y Validación de DTOs

## ¿Qué son las Data Annotations?

Las **Data Annotations** son atributos que se colocan sobre las propiedades de una clase para definir reglas de validación, metadatos y comportamiento. En ASP.NET Core, estas anotaciones permiten validar automáticamente los datos que llegan a tu API antes de procesarlos.

### Ventajas de usar Data Annotations:

1. **Validación automática**: ASP.NET Core valida automáticamente los datos cuando llegan a los endpoints
2. **Mensajes de error claros**: Puedes definir mensajes personalizados para cada regla de validación
3. **Código declarativo**: Las reglas están claramente visibles en el modelo
4. **Integración con Swagger**: Las validaciones aparecen automáticamente en la documentación de Swagger

### Atributos comunes de validación:

- `[Required]`: El campo es obligatorio
- `[StringLength(max)]`: Define la longitud máxima (y opcionalmente mínima) de una cadena
- `[EmailAddress]`: Valida que el formato sea un email válido
- `[Range(min, max)]`: Valida que un número esté dentro de un rango
- `[RegularExpression]`: Valida usando una expresión regular
- `[MinLength]` / `[MaxLength]`: Define longitud mínima/máxima

## Ejemplo en el Modelo User

Si revisas el modelo `User.cs`, verás que ya tiene Data Annotations aplicadas:

```csharp
[Required(ErrorMessage = "Name is required.")]
[StringLength(100, ErrorMessage = "Name cannot exceed 100 characters.")]
public string Name { get; set; } = string.Empty;

[Required(ErrorMessage = "Email is required.")]
[EmailAddress(ErrorMessage = "Invalid email format.")]
public string Email { get; set; } = string.Empty;
```

## Tu Tarea: Agregar Validaciones a los DTOs

Ahora es tu turno. Necesitas agregar Data Annotations a los DTOs que reciben datos del usuario:

### 1. CreateUserDto

Este DTO se usa cuando se crea un nuevo usuario. Debes agregar:

- **Name**:
  - Debe ser requerido (Required)
  - No debe exceder 100 caracteres (StringLength)
  - Mensajes de error personalizados en inglés

- **Email**:
  - Debe ser requerido (Required)
  - Debe tener formato de email válido (EmailAddress)
  - Mensajes de error personalizados en inglés

### 2. UpdateUserDto

Este DTO se usa cuando se actualiza un usuario. Debe tener las mismas validaciones que `CreateUserDto`:

- **Name**: Required y StringLength(100)
- **Email**: Required y EmailAddress
- Mensajes de error personalizados en inglés

### 3. UserDto (Opcional)

El `UserDto` es solo para respuestas, no recibe datos del usuario, por lo que normalmente no necesita validaciones. Pero si quieres, puedes agregar validaciones para documentación en Swagger.

## Pasos a seguir:

1. Agrega el `using` necesario al inicio de cada archivo DTO:
   ```csharp
   using System.ComponentModel.DataAnnotations;
   ```

2. Agrega los atributos de validación sobre cada propiedad que necesite validación

3. Usa `ErrorMessage` para personalizar los mensajes de error

4. Compila el proyecto para verificar que no hay errores:
   ```bash
   dotnet build
   ```

5. Ejecuta la API y prueba en Swagger:
   ```bash
   cd App.Api
   dotnet run
   ```

6. En Swagger, intenta crear un usuario:
   - Sin nombre → Debe mostrar error
   - Con email inválido → Debe mostrar error
   - Con nombre muy largo (>100 caracteres) → Debe mostrar error
   - Con datos válidos → Debe funcionar correctamente

## Notas importantes:

- Los mensajes de error deben estar en **inglés**
- Usa los mismos atributos que viste en el modelo `User`
- No olvides agregar el `using System.ComponentModel.DataAnnotations;` en cada archivo
- Las validaciones se ejecutan automáticamente cuando ASP.NET Core recibe los datos en el controller

## Verificación:

Una vez que hayas agregado las validaciones, puedes verificar que funcionan:

1. La API debe rechazar automáticamente requests con datos inválidos
2. Swagger mostrará las validaciones en la documentación
3. Los mensajes de error aparecerán en las respuestas cuando los datos sean inválidos

¡Buena suerte!

