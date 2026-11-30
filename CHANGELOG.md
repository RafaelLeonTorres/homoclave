# Cambios

## 1.0.0 (sin publicar)

Primera versión.

- Validación de la CURP: formato, fecha, sexo (H, M, X), entidad, palabras inconvenientes y dígito verificador.
- Validación del RFC de personas físicas y morales: formato, fecha, genéricos, palabras inconvenientes y dígito verificador.
- Resultado con todos los problemas, cada uno con un código estable, un mensaje en español y su gravedad.
- Correspondencia de una CURP o un RFC con los datos de una persona.
- Cálculo de las primeras 16 posiciones de la CURP y del RFC probable de una persona física.
- `IParsable`, `ISpanParsable`, conversores de `System.Text.Json` y atributos `[Curp]` y `[Rfc]`.
