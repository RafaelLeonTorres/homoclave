// Uso:  dotnet run --project samples/Homoclave.Ejemplo -- <CURP o RFC> ...
// Sin argumentos muestra un recorrido con datos de ejemplo.
using System.Text;
using Homoclave;

Console.OutputEncoding = Encoding.UTF8;

if (args.Length > 0)
{
    foreach (var clave in args)
    {
        Revisar(clave);
    }

    return;
}

Console.WriteLine("== Validar ==");
Revisar("RACW050729MMCSHNA2");
Revisar("RACW050431MMCSHNA2"); // 31 de abril
Revisar("GODE561231GR8");
Revisar("GODE561231GR9"); // dígito que no coincide: advertencia
Revisar("EKU9003173C9");

Console.WriteLine();
Console.WriteLine("== Comparar con los datos de una persona ==");
var wendy = new DatosDePersona
{
    Nombres = "Wendy Lizeth",
    PrimerApellido = "Rascón",
    SegundoApellido = "Chávez",
    FechaDeNacimiento = new DateOnly(2005, 7, 29),
    Sexo = Sexo.Mujer,
    Entidad = EntidadFederativa.EstadoDeMexico,
};

var curp = Curp.Parse("RACW050729MMCSHNA2");
Console.WriteLine($"{curp} corresponde: {curp.Comparar(wendy).Coincide}");
foreach (var diferencia in curp.Comparar(wendy with { Entidad = EntidadFederativa.Jalisco }).Diferencias)
{
    Console.WriteLine($"  Con Jalisco no coincide {diferencia.Parte}: se esperaba {diferencia.Esperado} y dice {diferencia.Encontrado}.");
}

Console.WriteLine();
Console.WriteLine("== Calcular ==");
Console.WriteLine($"Primeras 16 posiciones de la CURP: {Curp.CalcularPrefijo(wendy)}");
Console.WriteLine($"RFC probable: {Rfc.Calcular(wendy)}");

static void Revisar(string clave)
{
    // Una CURP mide 18 y un RFC 12 o 13, contando sin espacios ni guiones.
    var largo = clave.Count(c => !char.IsWhiteSpace(c) && c != '-');
    if (largo > 13)
    {
        var resultado = Curp.Validar(clave);
        var detalle = resultado.Clave is { } curp
            ? $"nacimiento {curp.FechaDeNacimiento:yyyy-MM-dd}, {curp.Sexo}, {curp.Entidad.ObtenerNombre()}"
            : "no es válida";
        Imprimir("CURP", clave, resultado.EsValido, detalle, resultado.Problemas);
    }
    else
    {
        var resultado = Rfc.Validar(clave);
        var detalle = resultado.Clave is { } rfc
            ? $"persona {(rfc.Tipo == TipoDePersona.Fisica ? "física" : "moral")}, fecha {rfc.FechaProbable():yyyy-MM-dd}"
            : "no es válido";
        Imprimir("RFC", clave, resultado.EsValido, detalle, resultado.Problemas);
    }
}

static void Imprimir(string tipo, string clave, bool valida, string detalle, IReadOnlyList<Problema> problemas)
{
    Console.WriteLine($"{(valida ? "✔" : "✘")} {tipo} {clave}: {detalle}");
    foreach (var problema in problemas)
    {
        Console.WriteLine($"    {problema.Gravedad}: {problema.Mensaje}");
    }
}
