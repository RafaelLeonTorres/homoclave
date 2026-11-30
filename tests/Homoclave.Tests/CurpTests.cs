using System.Globalization;

namespace Homoclave.Tests;

public sealed class CurpTests
{
    // Una CURP completa y correcta: Wendy Lizeth Rascón Chávez, ejemplo de Wikipedia.
    private const string Ejemplo = "RACW050729MMCSHNA2";

    [Theory]
    [InlineData("BOXW310820HNERXN09", "1931-08-20", Sexo.Hombre, EntidadFederativa.NacidoEnElExtranjero)] // python-stdnum
    [InlineData(Ejemplo, "2005-07-29", Sexo.Mujer, EntidadFederativa.EstadoDeMexico)]
    [InlineData("HEGG560427MVZRRL04", "1956-04-27", Sexo.Mujer, EntidadFederativa.Veracruz)]
    public void Reconoce_curps_de_ejemplo(string valor, string fecha, Sexo sexo, EntidadFederativa entidad)
    {
        var resultado = Curp.Validar(valor);

        Assert.True(resultado.EsValido);
        Assert.Empty(resultado.Problemas);
        Assert.Equal(DateOnly.Parse(fecha, CultureInfo.InvariantCulture), resultado.Clave.FechaDeNacimiento);
        Assert.Equal(sexo, resultado.Clave.Sexo);
        Assert.Equal(entidad, resultado.Clave.Entidad);
        Assert.Equal(valor, resultado.Clave.Valor);
        Assert.Equal(valor[16], resultado.Clave.Diferenciador);
        Assert.Equal(valor[17], resultado.Clave.DigitoVerificador);
    }

    [Theory]
    [InlineData("racw050729mmcshna2")]
    [InlineData("  RACW-050729 MMCSHN A2\t")]
    public void Acepta_minusculas_espacios_y_guiones(string entrada) =>
        Assert.Equal(Ejemplo, Curp.Parse(entrada).Valor);

    [Theory]
    [InlineData(null, CodigoDeProblema.Vacio)]
    [InlineData("", CodigoDeProblema.Vacio)]
    [InlineData("    ", CodigoDeProblema.Vacio)]
    [InlineData("RACW050729MMCSHNA", CodigoDeProblema.Longitud)]
    [InlineData("RACW050729MMCSHNA22", CodigoDeProblema.Longitud)]
    [InlineData("1ACW050729MMCSHNA2", CodigoDeProblema.Formato)] // inicial que no es letra
    [InlineData("RBCW050729MMCSHNA2", CodigoDeProblema.Formato)] // la posición 2 es una vocal
    [InlineData("RACW05O729MMCSHNA2", CodigoDeProblema.Formato)] // una O en la fecha
    [InlineData("RACW050729ZMCSHNA2", CodigoDeProblema.Sexo)]
    [InlineData("RACW050729MZZSHNA2", CodigoDeProblema.Entidad)]
    [InlineData("RACW050729MMCAHNA2", CodigoDeProblema.Formato)] // una vocal donde va consonante
    [InlineData("RACW050729MMCSHN#2", CodigoDeProblema.Formato)]
    [InlineData("RACW050729MMCSHNAX", CodigoDeProblema.Formato)] // el verificador es un dígito
    [InlineData("RACW051329MMCSHNA2", CodigoDeProblema.FechaInexistente)]
    [InlineData("RACW050431MMCSHNA2", CodigoDeProblema.FechaInexistente)] // abril no tiene 31
    [InlineData("RACW050729MMCSHNA3", CodigoDeProblema.DigitoVerificador)]
    public void Rechaza_y_dice_por_que(string? entrada, CodigoDeProblema esperado)
    {
        var resultado = Curp.Validar(entrada);

        Assert.False(resultado.EsValido);
        Assert.Null(resultado.Clave);
        Assert.Contains(resultado.Errores, p => p.Codigo == esperado);
        Assert.All(resultado.Problemas, p => Assert.False(string.IsNullOrWhiteSpace(p.Mensaje)));
    }

    [Fact]
    public void Una_entrada_enorme_se_rechaza_sin_procesarla()
    {
        var resultado = Curp.Validar(new string('A', 1_000_000));

        Assert.Equal(CodigoDeProblema.Longitud, Assert.Single(resultado.Problemas).Codigo);
    }

    [Fact]
    public void Reporta_todos_los_problemas_juntos()
    {
        var codigos = Curp.Validar("RACW051399ZZZSHNA2").Errores.Select(p => p.Codigo).ToHashSet();

        Assert.Contains(CodigoDeProblema.Sexo, codigos);
        Assert.Contains(CodigoDeProblema.Entidad, codigos);
        Assert.Contains(CodigoDeProblema.FechaInexistente, codigos);
        Assert.Contains(CodigoDeProblema.DigitoVerificador, codigos);
    }

    [Fact]
    public void El_caracter_17_decide_el_siglo()
    {
        // 29 de febrero del año "00": existe en 2000 (letra) y no en 1900 (dígito).
        Assert.Equal(new DateOnly(2000, 2, 29), Curp.Parse(ConDigito("RACW000229MMCSHNA")).FechaDeNacimiento);

        var de1900 = Curp.Validar(ConDigito("RACW000229MMCSHN0"));
        Assert.Contains(de1900.Errores, p => p.Codigo == CodigoDeProblema.FechaInexistente);
    }

    [Fact]
    public void Rechaza_un_nacimiento_posterior_a_la_fecha_de_referencia()
    {
        var antes = Curp.Validar(Ejemplo, new OpcionesDeCurp { Hoy = new DateOnly(2005, 7, 28) });
        var elMismoDia = Curp.Validar(Ejemplo, new OpcionesDeCurp { Hoy = new DateOnly(2005, 7, 29) });

        Assert.Equal(CodigoDeProblema.FechaFutura, Assert.Single(antes.Errores).Codigo);
        Assert.True(elMismoDia.EsValido);
    }

    [Fact]
    public void Un_diferenciador_fuera_de_la_A_a_la_J_es_advertencia()
    {
        var resultado = Curp.Validar(ConDigito("RACW050729MMCSHNK"));

        Assert.True(resultado.EsValido);
        Assert.Equal(CodigoDeProblema.Diferenciador, Assert.Single(resultado.Advertencias).Codigo);
        Assert.Equal(resultado.Problemas, resultado.Clave.Advertencias);
    }

    [Fact]
    public void Una_palabra_inconveniente_es_error()
    {
        var resultado = Curp.Validar(ConDigito("PEDO900101HDFRRN0"));

        Assert.Equal(CodigoDeProblema.PalabraInconveniente, Assert.Single(resultado.Errores).Codigo);
    }

    [Fact]
    public void Acepta_el_sexo_no_binario() =>
        Assert.Equal(Sexo.NoBinario, Curp.Parse(ConDigito("RACW050729XMCSHNA")).Sexo);

    [Fact]
    public void Parse_lanza_con_el_motivo_y_TryParse_no_lanza()
    {
        var excepcion = Assert.Throws<FormatException>(() => Curp.Parse("RACW050729MMCSHNA3"));
        Assert.Contains("dígito verificador", excepcion.Message, StringComparison.Ordinal);
        Assert.Throws<ArgumentNullException>(() => Curp.Parse(null!));

        Assert.False(Curp.TryParse("no es una curp", out var nula));
        Assert.Null(nula);
        Assert.False(Curp.EsValida(null));

        Assert.True(Curp.TryParse(Ejemplo, out var curp));
        Assert.Equal(Ejemplo, curp.ToString());
    }

    [Fact]
    public void Funciona_como_IParsable_e_ISpanParsable()
    {
        Assert.Equal(Ejemplo, Leer<Curp>(Ejemplo).Valor);
        Assert.Equal(Ejemplo, LeerTrozo<Curp>($"xx{Ejemplo}xx".AsSpan(2, Curp.Longitud)).Valor);
        Assert.True(SePuedeLeer<Curp>($"xx{Ejemplo}xx".AsSpan(2, Curp.Longitud)));
        Assert.False(SePuedeLeer<Curp>("xx"));
        Assert.Throws<FormatException>(() => Leer<Curp>("xx"));
    }

    [Fact]
    public void Compara_por_valor()
    {
        var una = Curp.Parse(Ejemplo);
        var otra = Curp.Parse(Ejemplo.ToLowerInvariant());
        var distinta = Curp.Parse("HEGG560427MVZRRL04");

        Assert.Equal(una, otra);
        Assert.True(una == otra);
        Assert.True(una != distinta);
        Assert.False(una == null);
        Assert.Equal(una.GetHashCode(), otra.GetHashCode());
        Assert.Single(new HashSet<Curp> { una, otra });
    }

    [Fact]
    public void Calcula_el_digito_verificador()
    {
        Assert.Equal('2', Curp.CalcularDigitoVerificador(Ejemplo[..17]));
        Assert.Throws<ArgumentException>(() => Curp.CalcularDigitoVerificador("RACW05"));
        Assert.Throws<ArgumentException>(() => Curp.CalcularDigitoVerificador(Ejemplo));
        Assert.Throws<ArgumentException>(() => Curp.CalcularDigitoVerificador("RACW050729MMCSHN#"));
        Assert.Throws<ArgumentException>(() => Curp.CalcularDigitoVerificador(new string('A', 100)));
    }

    internal static string ConDigito(string primeros17) => primeros17 + Curp.CalcularDigitoVerificador(primeros17);

    private static T Leer<T>(string texto)
        where T : IParsable<T> => T.Parse(texto, CultureInfo.InvariantCulture);

    private static bool SePuedeLeer<T>(ReadOnlySpan<char> texto)
        where T : ISpanParsable<T> => T.TryParse(texto, CultureInfo.InvariantCulture, out _);

    private static T LeerTrozo<T>(ReadOnlySpan<char> texto)
        where T : ISpanParsable<T> => T.Parse(texto, CultureInfo.InvariantCulture);
}
