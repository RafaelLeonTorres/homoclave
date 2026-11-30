# Plan: validador de CURP y RFC (librería NuGet)

Librería de .NET para validar la CURP y el RFC, extraer lo que dicen (fecha de nacimiento, sexo, entidad, tipo de persona), comprobar que corresponden a los datos de una persona y calcular la parte que se puede calcular. Es un proyecto de portafolio: pequeño, sin dependencias y pensado para mostrar una API pública cuidada, reglas tomadas de fuentes oficiales, pruebas y un empaquetado correcto.

> **Nombre: Homoclave** (los tres últimos caracteres del RFC). En tu sitio aparece como "Validador de CURP y RFC (librería NuGet con pruebas)". El paquete `Homoclave` estaba libre en nuget.org el 30 de noviembre de 2026.

> **Qué no puede saber.** Una clave bien formada no prueba que exista ni que sea de quien la presenta: eso solo lo dicen RENAPO (CURP) y el SAT (RFC), y la librería no consulta a ninguno.

Dónde vive cada cosa:

- **Este plan:** `PLAN.md`, en la raíz del repositorio.
- **Código:** `F:\Respaldo\Respaldo\Cursos\Homoclave`, junto a Mediateca, Comprobante y Reporteador.
- **Repositorio:** `https://github.com/RafaelLeonTorres/homoclave`.

---

## 1. Alcance

### Incluye (MVP)

- **CURP:** formato, fecha de nacimiento (el siglo lo dice el carácter 17), sexo (H, M, X), entidad (32 y extranjero), palabras inconvenientes y dígito verificador.
- **RFC:** persona física y moral, fecha, genéricos (`XAXX010101000`, `XEXX010101000`), homoclave y dígito verificador.
- **Resultado explicado:** cada problema con un código estable, un mensaje en español y su gravedad (error o advertencia).
- **Correspondencia:** con nombre, apellidos, fecha, sexo y entidad, dice qué parte de la clave no coincide.
- **Cálculo:** las primeras 16 posiciones de la CURP y el RFC probable de una persona física (con homoclave y dígito).
- **Integración:** `IParsable`/`ISpanParsable` (las minimal APIs enlazan los tipos solas), conversores de `System.Text.Json` y atributos `[Curp]` y `[Rfc]` de `DataAnnotations`.
- **Paquete NuGet:** README, licencia MIT, documentación XML, Source Link, símbolos y validación del paquete.
- **Pruebas** con xUnit y un **ejemplo** de consola.
- **CI** con GitHub Actions y publicación a nuget.org al crear una etiqueta.

### No incluye (extensiones posibles)

- Consultar RENAPO o el SAT, o la lista de contribuyentes del 69-B.
- Calcular el RFC de una persona moral a partir de su razón social.
- .NET Framework y `netstandard2.0`.
- Integraciones con paquetes de terceros (FluentValidation, EF Core): el README muestra cómo hacerlas.
- Demo web.

---

## 2. Tecnologías

| Capa | Tecnología |
|---|---|
| Librería | C# sobre `net8.0` (sirve en .NET 8, 9, 10 y 11), sin dependencias, compatible con recorte y AOT |
| Pruebas | xUnit, en .NET 8, 10 y 11 |
| Paquete | `dotnet pack` con Source Link, `snupkg` y validación de paquete |
| Infraestructura | GitHub Actions; publicación con *Trusted Publishing* de nuget.org (sin llaves guardadas) |

---

## 3. Diseño

- `Curp` y `Rfc` son tipos de valor lógico (clases inmutables): solo existen si la clave es válida. Normalizan antes de validar (mayúsculas, sin espacios ni guiones).
- `Curp.Validar` y `Rfc.Validar` no lanzan: regresan todos los problemas encontrados.
- Un **error** impide crear el tipo; una **advertencia** no. Son advertencia las cosas que existen en claves reales, como un dígito verificador del RFC que no coincide.
- Las reglas de nombres (partículas, José y María, apellido único, Ñ, palabras inconvenientes) viven en un solo lugar y las usan la correspondencia y el cálculo.
- Identificadores en español, como en los demás proyectos; se conservan los nombres de .NET (`Parse`, `TryParse`).

### Decisiones

| Tema | Decisión | Por qué |
|---|---|---|
| Sexo `X` en la CURP | Se acepta (no binario) | RENAPO la ha expedido; el instructivo de 2018 solo menciona H y M |
| Carácter 17 de la CURP | 0–9 es 19xx; letra es 20xx; K–Z da advertencia | El instructivo prevé 0–9 y A–J |
| Dígito verificador del RFC | Advertencia, con opción para exigirlo | Hay RFC en uso que no lo cumplen |
| Homoclave calculada | Se entrega como "probable" | La asigna el SAT y puede cambiarla por homonimia |

---

## 4. Fuentes

- [Instructivo Normativo para la asignación de la CURP](https://dof.gob.mx/nota_detalle.php?codigo=5526717) (DOF, 18 de junio de 2018) y su [modificación](https://dof.gob.mx/nota_detalle.php?codigo=5632965) (DOF, 18 de octubre de 2021).
- Esquema `tdCFDI.xsd` del SAT: patrón oficial del RFC (`t_RFC`).
- Certificados de prueba del SAT: diez RFC que sirven de casos de referencia; las cinco personas físicas fijan las letras, la homoclave y el dígito.
- Para contrastar algoritmos y catálogos: [python-stdnum](https://github.com/arthurdejong/python-stdnum) y [rfc-facil](https://github.com/josketres/rfc-facil). El código de Homoclave es propio.

---

## 5. Fases

1. ✔ Estructura inicial: plan, licencia y configuración (en `main`).
2. ✔ Núcleo de la CURP y del RFC.
3. ✔ Datos de la persona: reglas de nombres, correspondencia y cálculo.
4. ✔ Integración con `System.Text.Json` y `DataAnnotations`.
5. ✔ Pruebas: 145, en .NET 8, 10 y 11.
6. ✔ Paquete NuGet, README, ejemplo y CI (de la 2 a la 6, en la rama `implementacion`). Hechas el 30 de noviembre de 2026.
7. Publicación en nuget.org: la hace el autor (pasos al principio de `.github/workflows/publicar.yml`).
