namespace Homoclave.Tests;

public sealed class CorrespondenciaTests
{
    private static readonly DatosDePersona Wendy = new()
    {
        Nombres = "Wendy Lizeth",
        PrimerApellido = "Rascón",
        SegundoApellido = "Chávez",
        FechaDeNacimiento = new DateOnly(2005, 7, 29),
        Sexo = Sexo.Mujer,
        Entidad = EntidadFederativa.EstadoDeMexico,
    };

    private static readonly DatosDePersona Emma = CalculoTests.Persona("Emma", "Gómez", "Díaz", "1956-12-31");

    [Fact]
    public void La_curp_coincide_con_su_duena()
    {
        var correspondencia = Curp.Parse("RACW050729MMCSHNA2").Comparar(Wendy);

        Assert.True(correspondencia.Coincide);
        Assert.Empty(correspondencia.Diferencias);
        Assert.Null(correspondencia.HomoclaveCoincide);
    }

    [Fact]
    public void La_curp_dice_que_partes_no_coinciden()
    {
        var otros = Wendy with
        {
            PrimerApellido = "Romero",
            FechaDeNacimiento = new DateOnly(2005, 7, 30),
            Sexo = Sexo.Hombre,
            Entidad = EntidadFederativa.Hidalgo,
        };

        var correspondencia = Curp.Parse("RACW050729MMCSHNA2").Comparar(otros);

        Assert.False(correspondencia.Coincide);
        Assert.Equal(
            [
                ParteDeClave.Letras,
                ParteDeClave.FechaDeNacimiento,
                ParteDeClave.Sexo,
                ParteDeClave.Entidad,
                ParteDeClave.Consonantes,
            ],
            correspondencia.Diferencias.Select(d => d.Parte));

        var fecha = correspondencia.Diferencias.Single(d => d.Parte == ParteDeClave.FechaDeNacimiento);
        Assert.Equal("30/07/2005", fecha.Esperado);
        Assert.Equal("29/07/2005", fecha.Encontrado);
    }

    [Fact]
    public void El_sexo_y_la_entidad_solo_se_comparan_si_vienen()
    {
        var sinSexoNiEntidad = Wendy with { Sexo = null, Entidad = null };

        Assert.True(Curp.Parse("RACW050729MMCSHNA2").Comparar(sinSexoNiEntidad).Coincide);
    }

    [Fact]
    public void Un_sexo_que_no_existe_es_un_error_de_quien_llama() =>
        Assert.Throws<ArgumentOutOfRangeException>(
            () => Curp.Parse("RACW050729MMCSHNA2").Comparar(Wendy with { Sexo = (Sexo)7 }));

    [Fact]
    public void Una_fecha_de_otro_siglo_no_coincide()
    {
        var hace100 = Wendy with { FechaDeNacimiento = new DateOnly(1905, 7, 29) };

        var diferencia = Assert.Single(Curp.Parse("RACW050729MMCSHNA2").Comparar(hace100).Diferencias);

        Assert.Equal(ParteDeClave.FechaDeNacimiento, diferencia.Parte);
    }

    [Fact]
    public void El_rfc_coincide_y_la_homoclave_tambien()
    {
        var correspondencia = Rfc.Parse("GODE561231GR8").Comparar(Emma);

        Assert.True(correspondencia.Coincide);
        Assert.True(correspondencia.HomoclaveCoincide);
    }

    [Fact]
    public void Una_homoclave_distinta_no_quita_la_correspondencia()
    {
        var sinDigito = "GODE561231AB";
        var conOtraHomoclave = Rfc.Parse(sinDigito + Rfc.CalcularDigitoVerificador(sinDigito));

        var correspondencia = conOtraHomoclave.Comparar(Emma);

        Assert.True(correspondencia.Coincide);
        Assert.False(correspondencia.HomoclaveCoincide);
    }

    [Fact]
    public void El_rfc_dice_que_partes_no_coinciden()
    {
        var otra = Emma with { PrimerApellido = "López", FechaDeNacimiento = new DateOnly(1956, 12, 30) };

        var correspondencia = Rfc.Parse("GODE561231GR8").Comparar(otra);

        Assert.Equal(
            [ParteDeClave.Letras, ParteDeClave.FechaDeNacimiento],
            correspondencia.Diferencias.Select(d => d.Parte));
    }

    [Fact]
    public void Un_rfc_de_persona_moral_no_es_de_una_persona()
    {
        var diferencia = Assert.Single(Rfc.Parse("EKU9003173C9").Comparar(Emma).Diferencias);

        Assert.Equal(ParteDeClave.TipoDePersona, diferencia.Parte);
    }
}
