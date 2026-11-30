# Homoclave

Valida la **CURP** y el **RFC** de México en .NET: formato, fecha, entidad y dígito verificador; comprueba que correspondan a los datos de una persona y calcula la CURP y el RFC probables. Sin dependencias, compatible con recorte y AOT, para .NET 8 o posterior.

*Validate Mexican CURP (population registry code) and RFC (taxpayer ID) identifiers. The API is in Spanish.*

```bash
dotnet add package Homoclave
```

```csharp
using Homoclave;

var resultado = Curp.Validar("RACW050431MMCSHNA2");
foreach (var problema in resultado.Errores)
{
    Console.WriteLine(problema.Mensaje); // La fecha de nacimiento 31/04/2005 no existe. ...
}

var curp = Curp.Parse("racw-050729 mmcshna2"); // RACW050729MMCSHNA2
Console.WriteLine($"{curp.FechaDeNacimiento:dd/MM/yyyy}, {curp.Sexo}, {curp.Entidad.ObtenerNombre()}");

var rfc = Rfc.Parse("GODE561231GR8");
Console.WriteLine($"{rfc.Tipo}, homoclave {rfc.Homoclave}");

var emma = new DatosDePersona
{
    Nombres = "Emma",
    PrimerApellido = "Gómez",
    SegundoApellido = "Díaz",
    FechaDeNacimiento = new DateOnly(1956, 12, 31),
};
Console.WriteLine(rfc.Comparar(emma).Coincide); // True
Console.WriteLine(Rfc.Calcular(emma));          // GODE561231GR8
```

En ASP.NET Core, los tipos se enlazan desde la ruta, la consulta y el cuerpo JSON sin código extra; una clave inválida responde 400. También hay atributos `[Curp]` y `[Rfc]` (espacio de nombres `Homoclave.Anotaciones`).

Una clave válida no prueba que exista ni de quién es: eso solo lo saben RENAPO y el SAT.

Documentación completa y reglas que se revisan: https://github.com/RafaelLeonTorres/homoclave
