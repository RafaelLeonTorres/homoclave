namespace Homoclave.Tests;

/// <summary>
/// Lo que los dígitos verificadores NO pueden detectar. Cada uno tiene una posición cuyo peso es múltiplo de su módulo,
/// así que cambiar ese carácter no cambia el dígito.
/// </summary>
public sealed class DigitosVerificadoresTests
{
    [Fact]
    public void El_digito_de_la_curp_no_ve_la_posicion_9()
    {
        // La posición 9 (decena del día) pesa 10 y el dígito es módulo 10.
        foreach (var decena in "0123456789")
        {
            var primeros17 = $"RACW0507{decena}9MMCSHNA";

            Assert.Equal('2', Curp.CalcularDigitoVerificador(primeros17));
        }

        // Por eso la fecha mal escrita "19" pasa el dígito: la CURP sigue pareciendo correcta.
        Assert.True(Curp.EsValida("RACW050719MMCSHNA2"));
    }

    [Fact]
    public void El_digito_del_rfc_no_ve_la_tercera_posicion()
    {
        // La posición 3 pesa 11 y el dígito es módulo 11.
        foreach (var letra in "ABCDEFGHIJKLMNÑOPQRSTUVWXYZ&0123456789")
        {
            Assert.Equal('8', Rfc.CalcularDigitoVerificador($"GO{letra}E561231GR"));
        }
    }

    [Fact]
    public void El_digito_de_la_curp_si_detecta_errores_en_otras_posiciones()
    {
        // Cambiar el primer carácter (peso 18) por la letra siguiente cambia el dígito.
        Assert.NotEqual(Curp.CalcularDigitoVerificador("RACW050729MMCSHNA"), Curp.CalcularDigitoVerificador("SACW050729MMCSHNA"));
    }
}
