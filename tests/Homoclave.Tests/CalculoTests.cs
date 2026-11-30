namespace Homoclave.Tests;

public sealed class CalculoTests
{
    [Theory]
    // El SAT: ejemplo clásico y los certificados de prueba de personas físicas, con homoclave y dígito.
    [InlineData("Emma", "Gómez", "Díaz", "1956-12-31", "GODE561231GR8")]
    [InlineData("Maria", "Watember", "Torres", "1964-09-17", "WATM640917J45")]
    [InlineData("Rodrigo", "Kitia", "Castro", "1963-01-20", "KICR630120NX3")]
    [InlineData("Karla", "Fuente", "Nolasco", "1967-12-28", "FUNK671228PH6")]
    [InlineData("Luis", "Ian", "Ñuzco", "1975-02-10", "IAÑL750210963")]
    [InlineData("Cecilia", "Miranda", "Sanchez", "1949-12-14", "MISC491214B86")]
    public void Reproduce_el_rfc_que_asigno_el_sat(string nombres, string paterno, string materno, string fecha, string rfc) =>
        Assert.Equal(rfc, Rfc.Calcular(Persona(nombres, paterno, materno, fecha)).Valor);

    [Theory]
    [InlineData("María Fernanda", "Escamilla", "Arroyo", "EAAF")] // ejemplo de Wikipedia: María no cuenta
    [InlineData("José de Jesús", "Pérez", "López", "PELJ")]
    [InlineData("José", "Pérez", "López", "PELJ")] // si no hay otro nombre, cuenta
    [InlineData("Ma. del Carmen", "Pérez", "López", "PELC")]
    [InlineData("J. Guadalupe", "Pérez", "López", "PELG")]
    [InlineData("Juan", "de la Garza", "López", "GALJ")]
    [InlineData("Ana", "Mc Gregor", "Von Braun", "GEBA")]
    [InlineData("Ana", "Pérez-Gómez", "López", "PELA")] // apellido compuesto: cuenta la primera palabra
    [InlineData("Luis", "Ye", "Ortiz", "YOLU")] // primer apellido de dos letras
    [InlineData("Carlos", "Nieto", null, "NICA")] // un solo apellido
    [InlineData("Carlos", null, "Nieto", "NICA")]
    [InlineData("Oscar", "Pérez", "Domínguez", "PEDX")] // palabra inconveniente: X en la cuarta
    [InlineData("Ana", "O'Farrill", "Núñez", "OANA")]
    [InlineData("Zoë", "Güemes", "Ibáñez", "GUIZ")]
    public void Letras_del_rfc(string nombres, string? paterno, string? materno, string letras) =>
        Assert.Equal(letras, Rfc.Calcular(Persona(nombres, paterno, materno, "1990-01-01")).Valor[..4]);

    [Theory]
    // Datos y CURP de las claves de ejemplo: las 16 posiciones que salen de los datos.
    [InlineData("Wendy Lizeth", "Rascón", "Chávez", "2005-07-29", Sexo.Mujer, EntidadFederativa.EstadoDeMexico, "RACW050729MMCSHN")]
    [InlineData("Gladys", "Hernández", "García", "1956-04-27", Sexo.Mujer, EntidadFederativa.Veracruz, "HEGG560427MVZRRL")]
    // Reglas de nombres.
    [InlineData("María José", "Pérez", "López", "1990-01-01", Sexo.Mujer, EntidadFederativa.Jalisco, "PELJ900101MJCRPS")]
    [InlineData("Ana", "Ñúñez", "Ibarra", "1990-01-01", Sexo.Mujer, EntidadFederativa.NuevoLeon, "XUIA900101MNLXBN")]
    [InlineData("Luis", "Ian", "Ñuzco", "1975-02-10", Sexo.Hombre, EntidadFederativa.CiudadDeMexico, "IAXL750210HDFNZS")]
    [InlineData("Oscar", "Pérez", "Domínguez", "1990-01-01", Sexo.Hombre, EntidadFederativa.Puebla, "PXDO900101HPLRMS")]
    [InlineData("Carlos", "Nieto", null, "1990-01-01", Sexo.Hombre, EntidadFederativa.Sonora, "NIXC900101HSRTXR")]
    [InlineData("Luis", "Ng", "Ortiz", "1990-01-01", Sexo.NoBinario, EntidadFederativa.NacidoEnElExtranjero, "NXOL900101XNEGRS")]
    public void Primeras_16_posiciones_de_la_curp(
        string nombres, string? paterno, string? materno, string fecha, Sexo sexo, EntidadFederativa entidad, string esperado)
    {
        var datos = Persona(nombres, paterno, materno, fecha) with { Sexo = sexo, Entidad = entidad };

        Assert.Equal(esperado, Curp.CalcularPrefijo(datos));
    }

    [Fact]
    public void La_curp_necesita_sexo_entidad_nombre_y_un_apellido()
    {
        var completa = Persona("Ana", "Pérez", "López", "1990-01-01") with { Sexo = Sexo.Mujer, Entidad = EntidadFederativa.Colima };

        Assert.Throws<ArgumentException>(() => Curp.CalcularPrefijo(completa with { Sexo = null }));
        Assert.Throws<ArgumentException>(() => Curp.CalcularPrefijo(completa with { Sexo = (Sexo)9 }));
        Assert.Throws<ArgumentException>(() => Curp.CalcularPrefijo(completa with { Entidad = null }));
        Assert.Throws<ArgumentException>(() => Curp.CalcularPrefijo(completa with { Nombres = " " }));
        Assert.Throws<ArgumentException>(() => Curp.CalcularPrefijo(completa with { PrimerApellido = null, SegundoApellido = "" }));
        Assert.Throws<ArgumentOutOfRangeException>(() => Curp.CalcularPrefijo(completa with { Entidad = (EntidadFederativa)50 }));
    }

    [Fact]
    public void Un_nombre_descompuesto_da_lo_mismo_que_uno_compuesto()
    {
        // Algunos sistemas escriben "é" como "e" + acento y "Ñ" como "N" + tilde (forma NFD).
        var compuesto = Persona("José Ramón", "Núñez", "Peña", "1990-01-01");
        var descompuesto = Persona(
            "José Ramón", "Núñez", "Peña", "1990-01-01");

        Assert.Equal(Rfc.Calcular(compuesto), Rfc.Calcular(descompuesto));
        Assert.Equal("NUPR", Rfc.Calcular(compuesto).Valor[..4]);
    }

    [Fact]
    public void Quita_los_acentos_de_otros_idiomas() =>
        Assert.Equal(
            Rfc.Calcular(Persona("Francois", "Lacroix", "Yves", "1990-01-01")),
            Rfc.Calcular(Persona("François", "Làcroix", "Ýves", "1990-01-01")));

    [Fact]
    public void La_homoclave_usa_el_nombre_completo()
    {
        // Mismas letras y fecha, nombres completos distintos: cambia la homoclave.
        var uno = Rfc.Calcular(Persona("Ernesto", "Gómez", "Díaz", "1956-12-31"));
        var otro = Rfc.Calcular(Persona("Emma", "Gómez", "Díaz", "1956-12-31"));

        Assert.Equal(uno.Valor[..10], otro.Valor[..10]);
        Assert.NotEqual(uno.Homoclave, otro.Homoclave);
    }

    [Fact]
    public void El_rfc_calculado_siempre_es_valido()
    {
        var calculado = Rfc.Calcular(Persona("Oscar", "Pérez", "Domínguez", "2001-02-28"));

        var resultado = Rfc.Validar(calculado.Valor, new OpcionesDeRfc { ExigirDigitoVerificador = true });

        Assert.True(resultado.EsValido);
        Assert.Empty(resultado.Problemas);
    }

    internal static DatosDePersona Persona(string nombres, string? paterno, string? materno, string fecha) => new()
    {
        Nombres = nombres,
        PrimerApellido = paterno,
        SegundoApellido = materno,
        FechaDeNacimiento = DateOnly.Parse(fecha, System.Globalization.CultureInfo.InvariantCulture),
    };
}
