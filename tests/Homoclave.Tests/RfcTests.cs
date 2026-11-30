namespace Homoclave.Tests;

public sealed class RfcTests
{
    // Ejemplo clásico del cálculo del RFC: Emma Gómez Díaz, 31 de diciembre de 1956.
    private const string Ejemplo = "GODE561231GR8";

    [Theory]
    [InlineData("GODE561231GR8", TipoDePersona.Fisica)]
    [InlineData("MAB9307148T4", TipoDePersona.Moral)] // python-stdnum
    // RFC de los certificados de prueba que publica el SAT (Certificados_de_Prueba.zip).
    [InlineData("EKU9003173C9", TipoDePersona.Moral)]
    [InlineData("H&E951128469", TipoDePersona.Moral)]
    [InlineData("URE180429TM6", TipoDePersona.Moral)]
    [InlineData("XIA190128J61", TipoDePersona.Moral)]
    [InlineData("L&O950913MSA", TipoDePersona.Moral)]
    [InlineData("WATM640917J45", TipoDePersona.Fisica)]
    [InlineData("KICR630120NX3", TipoDePersona.Fisica)]
    [InlineData("FUNK671228PH6", TipoDePersona.Fisica)]
    [InlineData("IAÑL750210963", TipoDePersona.Fisica)]
    [InlineData("MISC491214B86", TipoDePersona.Fisica)]
    public void Reconoce_rfc_reales_de_prueba(string valor, TipoDePersona tipo)
    {
        var resultado = Rfc.Validar(valor);

        Assert.True(resultado.EsValido);
        Assert.Empty(resultado.Problemas);
        Assert.Equal(tipo, resultado.Clave.Tipo);
        Assert.True(resultado.Clave.DigitoVerificadorCorrecto);
        Assert.False(resultado.Clave.EsGenerico);
    }

    [Theory]
    [InlineData("gode561231gr8", "GODE561231GR8")]
    [InlineData(" GODE-561231-GR8 ", "GODE561231GR8")]
    [InlineData("iañl750210963", "IAÑL750210963")]
    [InlineData("IAÑL750210963", "IAÑL750210963")] // la Ñ descompuesta (N + tilde)
    public void Normaliza_lo_que_se_escribe(string entrada, string esperado) =>
        Assert.Equal(esperado, Rfc.Parse(entrada).Valor);

    [Fact]
    public void Expone_sus_partes()
    {
        var rfc = Rfc.Parse(Ejemplo);

        Assert.Equal("GR", rfc.Homoclave);
        Assert.Equal('8', rfc.DigitoVerificador);
        Assert.Equal(56, rfc.AnioDeDosDigitos);
        Assert.Equal(12, rfc.Mes);
        Assert.Equal(31, rfc.Dia);
        Assert.Equal(Ejemplo, rfc.ToString());
    }

    [Theory]
    [InlineData(null, CodigoDeProblema.Vacio)]
    [InlineData("  ", CodigoDeProblema.Vacio)]
    [InlineData("GODE561231G", CodigoDeProblema.Longitud)]
    [InlineData("GODE561231GR88", CodigoDeProblema.Longitud)]
    [InlineData("1ODE561231GR8", CodigoDeProblema.Formato)]
    [InlineData("GODE56123XGR8", CodigoDeProblema.Formato)]
    [InlineData("GODE561231G!8", CodigoDeProblema.Formato)]
    [InlineData("GODE561231GRB", CodigoDeProblema.Formato)] // el verificador es un número o A
    [InlineData("GODE561231GR", CodigoDeProblema.Formato)] // con 12 se lee como persona moral
    [InlineData("GODE560230GR8", CodigoDeProblema.FechaInexistente)]
    [InlineData("GODE561331GR8", CodigoDeProblema.FechaInexistente)]
    [InlineData("GODE010229GR8", CodigoDeProblema.FechaInexistente)] // ni 1901 ni 2001 son bisiestos
    public void Rechaza_y_dice_por_que(string? entrada, CodigoDeProblema esperado)
    {
        var resultado = Rfc.Validar(entrada);

        Assert.False(resultado.EsValido);
        Assert.Contains(resultado.Errores, p => p.Codigo == esperado);
        Assert.All(resultado.Problemas, p => Assert.False(string.IsNullOrWhiteSpace(p.Mensaje)));
    }

    [Fact]
    public void Una_entrada_enorme_se_rechaza_sin_procesarla()
    {
        var resultado = Rfc.Validar(new string('A', 1_000_000));

        Assert.Equal(CodigoDeProblema.Longitud, Assert.Single(resultado.Problemas).Codigo);
    }

    [Fact]
    public void Un_29_de_febrero_vale_si_existe_en_algun_siglo() =>
        Assert.Contains(Rfc.Validar("GODE000229GR8").Problemas, p => p.Codigo == CodigoDeProblema.DigitoVerificador);

    [Fact]
    public void El_digito_que_no_coincide_es_advertencia_salvo_que_se_exija()
    {
        var porOmision = Rfc.Validar("GODE561231GR9");
        var estricto = Rfc.Validar("GODE561231GR9", new OpcionesDeRfc { ExigirDigitoVerificador = true });

        Assert.True(porOmision.EsValido);
        Assert.Equal(CodigoDeProblema.DigitoVerificador, Assert.Single(porOmision.Advertencias).Codigo);
        Assert.Equal(porOmision.Problemas, porOmision.Clave.Advertencias);
        Assert.False(porOmision.Clave.DigitoVerificadorCorrecto);

        Assert.False(estricto.EsValido);
        Assert.Equal(CodigoDeProblema.DigitoVerificador, Assert.Single(estricto.Errores).Codigo);
    }

    [Theory]
    [InlineData(Rfc.PublicoEnGeneral)]
    [InlineData(Rfc.Extranjero)]
    public void Los_genericos_se_aceptan_sin_revisar_su_digito(string generico)
    {
        var resultado = Rfc.Validar(generico, new OpcionesDeRfc { ExigirDigitoVerificador = true });

        Assert.True(resultado.EsValido);
        Assert.True(resultado.Clave.EsGenerico);
        Assert.Empty(resultado.Problemas);

        var sinGenericos = Rfc.Validar(generico, new OpcionesDeRfc { PermitirGenericos = false });
        Assert.Equal(CodigoDeProblema.GenericoNoPermitido, Assert.Single(sinGenericos.Errores).Codigo);
    }

    [Fact]
    public void El_generico_de_publico_en_general_no_cumple_el_algoritmo() =>
        Assert.False(Rfc.Parse(Rfc.PublicoEnGeneral).DigitoVerificadorCorrecto);

    [Theory]
    [InlineData("GODE561231GR8", TipoDePersona.Moral)]
    [InlineData("EKU9003173C9", TipoDePersona.Fisica)]
    public void Puede_pedir_un_tipo_de_persona(string valor, TipoDePersona pedido)
    {
        var resultado = Rfc.Validar(valor, new OpcionesDeRfc { SoloTipo = pedido });

        Assert.Equal(CodigoDeProblema.TipoDePersona, Assert.Single(resultado.Errores).Codigo);
        Assert.True(Rfc.EsValido(valor));
    }

    [Fact]
    public void Una_palabra_inconveniente_es_advertencia()
    {
        var sinDigito = "PUTO800101AB";
        var resultado = Rfc.Validar(sinDigito + Rfc.CalcularDigitoVerificador(sinDigito));

        Assert.True(resultado.EsValido);
        Assert.Equal(CodigoDeProblema.PalabraInconveniente, Assert.Single(resultado.Advertencias).Codigo);
    }

    [Theory]
    [InlineData("561231", "2026-11-30", "1956-12-31")]
    [InlineData("011231", "2026-11-30", "2001-12-31")]
    [InlineData("261201", "2026-11-30", "1926-12-01")] // en 2026 todavía no llega
    [InlineData("261130", "2026-11-30", "2026-11-30")]
    [InlineData("000229", "2026-11-30", "2000-02-29")]
    public void La_fecha_probable_es_la_mas_reciente_que_no_es_futura(string aaMmDd, string hoy, string esperada)
    {
        var rfc = Rfc.Parse($"GODE{aaMmDd}GR8");

        var fecha = rfc.FechaProbable(DateOnly.Parse(hoy, System.Globalization.CultureInfo.InvariantCulture));

        Assert.Equal(esperada, fecha.ToString("yyyy-MM-dd", System.Globalization.CultureInfo.InvariantCulture));
    }

    [Theory]
    [InlineData("GODE561231GR", '8')]
    [InlineData("EKU9003173C", '9')]
    [InlineData("L&O950913MS", 'A')]
    public void Calcula_el_digito_verificador(string sinDigito, char esperado) =>
        Assert.Equal(esperado, Rfc.CalcularDigitoVerificador(sinDigito));

    [Fact]
    public void No_calcula_el_digito_de_algo_que_no_es_un_rfc()
    {
        Assert.Throws<ArgumentException>(() => Rfc.CalcularDigitoVerificador("GODE"));
        Assert.Throws<ArgumentException>(() => Rfc.CalcularDigitoVerificador(Ejemplo));
        Assert.Throws<ArgumentException>(() => Rfc.CalcularDigitoVerificador("GODE561231G#"));
        Assert.Throws<ArgumentException>(() => Rfc.CalcularDigitoVerificador(new string('A', 100)));
    }

    [Fact]
    public void Sin_fecha_de_referencia_usa_la_de_hoy() =>
        Assert.Equal(new DateOnly(1956, 12, 31), Rfc.Parse(Ejemplo).FechaProbable());

    [Fact]
    public void Funciona_como_IParsable_e_ISpanParsable()
    {
        Assert.Equal(Ejemplo, Leer<Rfc>(Ejemplo).Valor);
        Assert.Equal(Ejemplo, LeerTrozo<Rfc>($"..{Ejemplo}..".AsSpan(2, Ejemplo.Length)).Valor);
        Assert.False(IntentarLeer<Rfc>("nada"));
        Assert.False(IntentarLeerTrozo<Rfc>("nada"));
        Assert.Throws<FormatException>(() => Leer<Rfc>("nada"));
    }

    private static T Leer<T>(string texto)
        where T : IParsable<T> => T.Parse(texto, null);

    private static bool IntentarLeer<T>(string texto)
        where T : IParsable<T> => T.TryParse(texto, null, out _);

    private static T LeerTrozo<T>(ReadOnlySpan<char> texto)
        where T : ISpanParsable<T> => T.Parse(texto, null);

    private static bool IntentarLeerTrozo<T>(ReadOnlySpan<char> texto)
        where T : ISpanParsable<T> => T.TryParse(texto, null, out _);

    [Fact]
    public void Parse_TryParse_e_igualdad()
    {
        Assert.Throws<FormatException>(() => Rfc.Parse("nada"));
        Assert.False(Rfc.TryParse(null, out var nulo));
        Assert.Null(nulo);

        Assert.True(Rfc.TryParse(Ejemplo, out var rfc));
        Assert.Equal(Rfc.Parse(Ejemplo.ToLowerInvariant()), rfc);
        Assert.True(rfc == Rfc.Parse(Ejemplo));
        Assert.True(rfc != Rfc.Parse("EKU9003173C9"));
        Assert.Equal(Rfc.Parse(Ejemplo).GetHashCode(), rfc.GetHashCode());
    }
}
