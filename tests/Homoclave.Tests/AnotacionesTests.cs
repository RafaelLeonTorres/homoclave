using System.ComponentModel.DataAnnotations;
using Homoclave.Anotaciones;

namespace Homoclave.Tests;

public sealed class AnotacionesTests
{
    private sealed class Alta
    {
        [Curp]
        public string? Curp { get; init; }

        [Rfc(SoloTipo = TipoDePersona.Moral, PermitirGenericos = false)]
        public string? RfcDeLaEmpresa { get; init; }

        [Rfc(ExigirDigitoVerificador = true, ErrorMessage = "Revisa tu RFC.")]
        public string? RfcDelRepresentante { get; init; }
    }

    private static List<ValidationResult> Validar(Alta alta)
    {
        var resultados = new List<ValidationResult>();
        Validator.TryValidateObject(alta, new ValidationContext(alta), resultados, validateAllProperties: true);
        return resultados;
    }

    [Fact]
    public void Las_claves_correctas_y_los_vacios_pasan()
    {
        Assert.Empty(Validar(new Alta { Curp = "RACW050729MMCSHNA2", RfcDeLaEmpresa = "EKU9003173C9" }));
        Assert.Empty(Validar(new Alta { Curp = "", RfcDeLaEmpresa = null }));
    }

    [Fact]
    public void El_mensaje_por_omision_explica_el_motivo()
    {
        var error = Assert.Single(Validar(new Alta { Curp = "RACW050729MMCSHNA3" }));

        Assert.Equal(["Curp"], error.MemberNames);
        Assert.StartsWith("El campo Curp no es una CURP válida. El dígito verificador", error.ErrorMessage, StringComparison.Ordinal);
    }

    [Theory]
    [InlineData("GODE561231GR8", "persona moral")]
    [InlineData(Rfc.PublicoEnGeneral, "genérico")]
    public void Respeta_las_restricciones_del_rfc(string valor, string motivo)
    {
        var error = Assert.Single(Validar(new Alta { RfcDeLaEmpresa = valor }));

        Assert.Contains(motivo, error.ErrorMessage, StringComparison.Ordinal);
    }

    [Fact]
    public void Un_mensaje_propio_se_respeta()
    {
        var error = Assert.Single(Validar(new Alta { RfcDelRepresentante = "GODE561231GR9" }));

        Assert.Equal("Revisa tu RFC.", error.ErrorMessage);
    }

    [Fact]
    public void Tambien_funcionan_sin_contexto_y_con_el_tipo_ya_construido()
    {
        var curp = new CurpAttribute();
        var rfc = new RfcAttribute { SoloTipo = TipoDePersona.Moral };

        Assert.True(curp.IsValid(Curp.Parse("RACW050729MMCSHNA2")));
        Assert.False(curp.IsValid("nada"));
        Assert.False(curp.IsValid(12345));
        Assert.True(rfc.IsValid(Rfc.Parse("EKU9003173C9")));
        Assert.False(rfc.IsValid(Rfc.Parse("GODE561231GR8")));
        Assert.False(rfc.IsValid(12345));
    }
}
