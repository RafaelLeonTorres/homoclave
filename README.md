<p align="center">
  <picture>
    <source media="(prefers-color-scheme: dark)" srcset="docs/banner-oscuro.png">
    <img src="docs/banner-claro.png" alt="Homoclave: valida la CURP y el RFC de México. Una CURP y un RFC partidos en lo que significa cada pedazo." width="100%">
  </picture>
</p>

# Homoclave

[![CI](https://github.com/RafaelLeonTorres/homoclave/actions/workflows/ci.yml/badge.svg)](https://github.com/RafaelLeonTorres/homoclave/actions/workflows/ci.yml)

Librería de .NET para la **CURP** y el **RFC** de México: dice si están bien formados y por qué no, lee lo que dicen (nacimiento, sexo, entidad, tipo de persona), comprueba que correspondan a los datos de una persona y calcula la parte que se puede calcular.

Proyecto de portafolio: **.NET 8 o posterior**, sin dependencias, compatible con recorte y AOT, probada en .NET 8, 10 y 11. Los identificadores están en español. Su estructura es la de [Comprobante](https://github.com/RafaelLeonTorres/comprobante), [Mediateca](https://github.com/RafaelLeonTorres/mediateca) y [Reporteador](https://github.com/RafaelLeonTorres/reporteador).

> **Lo que no puede saber.** Una clave válida no prueba que exista ni que sea de quien la presenta: eso solo lo saben RENAPO (CURP) y el SAT (RFC). La librería no consulta a ninguno.

## Qué hace

- **Valida** la CURP y el RFC (persona física y moral) y regresa **todos** los problemas, cada uno con un código estable, un mensaje en español y su gravedad.
- **Lee** la clave: fecha de nacimiento, sexo y entidad de la CURP; tipo de persona, homoclave y fecha del RFC.
- **Compara** una clave con nombre, apellidos, fecha, sexo y entidad, y dice qué parte no coincide.
- **Calcula** las primeras 16 posiciones de la CURP y el RFC probable de una persona física, con las reglas de nombres (José y María, partículas, apellido único, Ñ, palabras inconvenientes).
- **Se integra** sin código extra: las minimal APIs de ASP.NET Core enlazan `Curp` y `Rfc` desde la ruta, la consulta y el JSON; hay atributos `[Curp]` y `[Rfc]`.

## Instalar

```bash
dotnet add package Homoclave
```

> Todavía no está publicado en nuget.org; mientras tanto, [compílalo](#correr-en-tu-equipo) o usa el paquete que deja la CI.

## Usar

### Validar y explicar

```csharp
using Homoclave;

var resultado = Curp.Validar("RACW050431MMCSHNA2");
if (!resultado.EsValido)
{
    foreach (var problema in resultado.Errores)
    {
        Console.WriteLine($"{problema.Codigo}: {problema.Mensaje}");
    }
}
// FechaInexistente: La fecha de nacimiento 31/04/2005 no existe.
// DigitoVerificador: El dígito verificador no coincide: revisa que la CURP esté bien escrita.
```

`Validar` nunca lanza. Para lo demás están `EsValida`/`EsValido`, `TryParse` y `Parse` (que lanza `FormatException` con el motivo). Al RFC se le pueden pedir cosas:

```csharp
Rfc.Validar(texto, new OpcionesDeRfc
{
    SoloTipo = TipoDePersona.Moral,
    PermitirGenericos = false,
    ExigirDigitoVerificador = true,
});
```

### Leer lo que dice la clave

Se aceptan minúsculas, espacios y guiones; la clave queda normalizada.

```csharp
var curp = Curp.Parse("racw-050729 mmcshna2");
curp.Valor;                   // "RACW050729MMCSHNA2"
curp.FechaDeNacimiento;       // 29/07/2005 (el carácter 17 dice el siglo)
curp.Sexo;                    // Sexo.Mujer
curp.Entidad;                 // EntidadFederativa.EstadoDeMexico
curp.Entidad.ObtenerNombre(); // "Estado de México"

var rfc = Rfc.Parse("GODE561231GR8");
rfc.Tipo;                      // TipoDePersona.Fisica
rfc.Homoclave;                 // "GR"
rfc.DigitoVerificadorCorrecto; // true
rfc.FechaProbable();           // 31/12/1956 (el RFC no guarda el siglo)
```

### Comparar y calcular

```csharp
var emma = new DatosDePersona
{
    Nombres = "Emma",
    PrimerApellido = "Gómez",
    SegundoApellido = "Díaz",
    FechaDeNacimiento = new DateOnly(1956, 12, 31),
};

Rfc.Parse("GODE561231GR8").Comparar(emma).Coincide; // true
Rfc.Calcular(emma);                                 // GODE561231GR8

// La CURP necesita además sexo y entidad.
Curp.CalcularPrefijo(emma with { Sexo = Sexo.Mujer, Entidad = EntidadFederativa.NuevoLeon });
// "GODE561231MNLMZM" (las dos últimas posiciones las asigna RENAPO)
```

`Comparar` regresa las diferencias con la parte que falla (letras, fecha, sexo, entidad o consonantes), lo esperado y lo encontrado. En el RFC la homoclave se informa aparte (`HomoclaveCoincide`), porque el SAT puede asignar otra.

### ASP.NET Core

```csharp
// La ruta, la consulta y el cuerpo se enlazan solos; una clave inválida responde 400.
app.MapGet("/contribuyentes/{rfc}", (Rfc rfc) => new { rfc, rfc.Tipo });
app.MapPost("/clientes", (Cliente cliente) => cliente.Rfc.Valor);

public sealed record Cliente(Rfc Rfc, Curp? Curp);
```

### DataAnnotations

```csharp
using Homoclave.Anotaciones;

public sealed class Alta
{
    [Required, Curp]
    public string? Curp { get; set; }

    [Rfc(SoloTipo = TipoDePersona.Moral, PermitirGenericos = false)]
    public string? RfcEmpresa { get; set; }
}
```

Los vacíos pasan (para exigir el dato, `[Required]`) y el mensaje por omisión explica el motivo.

### JSON, Entity Framework y FluentValidation

`System.Text.Json` lee y escribe `Curp` y `Rfc` como texto, también con el generador de código para AOT. Para las otras dos no hace falta ningún paquete más:

```csharp
// Entity Framework Core
modelBuilder.Entity<Cliente>().Property(c => c.Rfc)
    .HasConversion(rfc => rfc.Valor, texto => Rfc.Parse(texto))
    .HasMaxLength(13);

// FluentValidation, sobre una propiedad string
RuleFor(alta => alta.RfcEmpresa).Must(Rfc.EsValido).WithMessage("El RFC no es válido.");
```

## Qué revisa

| Revisión | CURP | RFC |
|---|---|---|
| Longitud y tipo de carácter en cada posición | Error | Error |
| La fecha existe | Error; además, no puede ser futura | Error (en 19xx o en 20xx) |
| Sexo (`H`, `M`, `X`) y entidad (32 y `NE`) | Error | — |
| Dígito verificador | Error | Advertencia (error si se exige) |
| Palabra inconveniente en las primeras cuatro letras | Error | Advertencia (persona física) |
| Carácter 17 de `K` a `Z` | Advertencia | — |
| Genérico (`XAXX010101000`, `XEXX010101000`) | — | Se acepta, salvo que se pida lo contrario |

Un **error** impide crear el tipo; una **advertencia** se queda en `Advertencias`.

```mermaid
flowchart LR
    T["Texto"] --> N["Normalizar<br/>(mayúsculas, sin espacios)"]
    N --> R["Revisar<br/>posiciones, fecha, catálogos, dígito"]
    R -- "sin errores" --> C["Curp o Rfc<br/>(inmutable)"]
    R --> P["Problemas<br/>(errores y advertencias)"]
```

## Lo que los dígitos verificadores no ven

Cada uno tiene una posición cuyo peso es múltiplo de su módulo, así que **cualquier** carácter ahí da el mismo dígito:

- **CURP:** la posición 9 (la decena del día) pesa 10 y el dígito es módulo 10. `RACW050729…` y `RACW050719…` terminan en `2`.
- **RFC:** la tercera posición pesa 11 y el dígito es módulo 11.

Por eso conviene comparar la clave con los datos de la persona, y no confiar solo en el dígito. Las dos cosas están en las pruebas ([DigitosVerificadoresTests.cs](tests/Homoclave.Tests/DigitosVerificadoresTests.cs)).

## Cómo se probó

- **Contra claves que no salieron de este código.** El cálculo reproduce el ejemplo clásico del RFC (Emma Gómez Díaz, `GODE561231GR8`) y las letras, la homoclave y el dígito de los **cinco RFC de persona física de los certificados de prueba del SAT**; los diez RFC de esos certificados validan sin advertencias. Las CURP de ejemplo validan con su dígito.
- **3,000 personas inventadas** (semilla fija, con acentos, Ñ, partículas, nombres compuestos y un solo apellido): todo lo calculado se valida y corresponde a quien lo originó.
- **ASP.NET Core de verdad:** una API levantada en las pruebas enlaza los tipos y responde 400 a lo inválido.
- Son **145 pruebas**, que corren en **.NET 8, 10 y 11**; la CI las repite en Linux y en Windows.

## Decisiones técnicas

- **Si existe, es válida.** `Curp` y `Rfc` son inmutables y solo se crean al validar, así que el resto del programa no vuelve a revisarlos.
- **Sexo `X`.** El instructivo de 2018 solo menciona `H` y `M`, pero RENAPO ha expedido CURP con `X` (no binario); rechazarla dejaría fuera a personas reales.
- **El dígito del RFC avisa, no rechaza.** Hay RFC en uso que no lo cumplen (python-stdnum estima alrededor del 1.5 %). El de público en general, `XAXX010101000`, tampoco; por eso los genéricos no se revisan.
- **La homoclave calculada es probable.** El SAT puede cambiarla para que no haya dos RFC iguales.
- **Ñ:** el RFC la conserva; la CURP la escribe como `X`.
- **"Hoy" es la fecha en UTC**, que nunca va atrás de la de México, y se puede fijar con `OpcionesDeCurp.Hoy`.
- **Sin dependencias.** `System.Text.Json` y `DataAnnotations` vienen en .NET. Los tipos implementan `IParsable` e `ISpanParsable` de forma explícita: no dependen de la cultura, así que en público quedan `Parse` y `TryParse` sin `IFormatProvider`.
- **Una entrada enorme se rechaza sin procesarla** (más de 64 caracteres).

## Estado

Versión 1.0.0 terminada el 30 de noviembre de 2026; falta publicarla en nuget.org. El detalle y las fases están en [PLAN.md](PLAN.md) y los cambios en [CHANGELOG.md](CHANGELOG.md).

## Correr en tu equipo

Necesitas el SDK de .NET 11 (ver [global.json](global.json)); para correr las pruebas en .NET 8 y 10 también sus runtimes.

```bash
dotnet test Homoclave.slnx
dotnet run --project samples/Homoclave.Ejemplo
dotnet run --project samples/Homoclave.Ejemplo -- RACW050729MMCSHNA2 GODE561231GR8
dotnet pack src/Homoclave/Homoclave.csproj -c Release -o artifacts
```

El banner y el ícono se redibujan con `dotnet run docs/imagenes.cs`.

## Publicar una versión

[publicar.yml](.github/workflows/publicar.yml) publica en nuget.org al crear una etiqueta `vX.Y.Z` que coincida con `<Version>`. Usa [Trusted Publishing](https://learn.microsoft.com/nuget/nuget-org/trusted-publishing): no se guarda ninguna llave. Los dos pasos previos, una sola vez, están al principio de ese archivo.

## Fuentes

- [Instructivo Normativo para la asignación de la CURP](https://dof.gob.mx/nota_detalle.php?codigo=5526717) (DOF, 18 de junio de 2018) y su [modificación](https://dof.gob.mx/nota_detalle.php?codigo=5632965) (DOF, 18 de octubre de 2021).
- Del SAT: el patrón del RFC (`t_RFC` en `tdCFDI.xsd`) y los [certificados de prueba](http://omawww.sat.gob.mx/tramitesyservicios/Paginas/documentos/Certificados_de_Prueba.zip), de donde salen los RFC de las pruebas.
- Sexo `X`: [nota técnica de CONTPAQi](https://conocimiento.blob.core.windows.net/conocimiento/2024/General/Componentes/CartasTecnicas/CT_Componentes_841/actualizacion_en_el_parametro_curp.html) (2024), que cita la página de RENAPO.
- Para contrastar algoritmos y catálogos: [python-stdnum](https://github.com/arthurdejong/python-stdnum) y [rfc-facil](https://github.com/josketres/rfc-facil). El código de Homoclave es propio.
- Las fuentes Atkinson Hyperlegible Next del banner, con su [licencia OFL](docs/fuentes/OFL-Atkinson-Hyperlegible-Next.txt).

## English

Homoclave validates Mexican **CURP** (population registry code) and **RFC** (taxpayer ID) identifiers for .NET 8+: format, birth date, state, sex and check digit, with an explanation of every problem; it also checks them against a person's data and computes the deterministic parts. No dependencies, trim and AOT friendly. The public API is in Spanish.

## Licencia

[MIT](LICENSE).
