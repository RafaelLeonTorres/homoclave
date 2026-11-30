using System.Text.Json;

namespace Homoclave.Tests;

public sealed class SerializacionTests
{
    private static readonly JsonSerializerOptions Web = new(JsonSerializerDefaults.Web);

    private sealed record Cliente(Curp? Curp, Rfc? Rfc);

    [Fact]
    public void Se_escriben_como_texto_y_se_leen_de_vuelta()
    {
        var cliente = new Cliente(Curp.Parse("RACW050729MMCSHNA2"), Rfc.Parse("GODE561231GR8"));

        var json = JsonSerializer.Serialize(cliente, Web);

        Assert.Equal("""{"curp":"RACW050729MMCSHNA2","rfc":"GODE561231GR8"}""", json);
        Assert.Equal(cliente, JsonSerializer.Deserialize<Cliente>(json, Web));
    }

    [Fact]
    public void Tambien_sirven_como_llave_de_un_diccionario()
    {
        var totales = new Dictionary<Rfc, decimal> { [Rfc.Parse("EKU9003173C9")] = 100m };
        var padron = new Dictionary<Curp, string> { [Curp.Parse("RACW050729MMCSHNA2")] = "Wendy" };

        var json = JsonSerializer.Serialize(totales);

        Assert.Equal("""{"EKU9003173C9":100}""", json);
        Assert.Equal(totales, JsonSerializer.Deserialize<Dictionary<Rfc, decimal>>(json));
        Assert.Equal(padron, JsonSerializer.Deserialize<Dictionary<Curp, string>>(JsonSerializer.Serialize(padron)));
        Assert.Throws<JsonException>(() => JsonSerializer.Deserialize<Dictionary<Rfc, int>>("""{"XYZ":1}"""));
    }

    [Fact]
    public void Se_normalizan_al_leer()
    {
        var cliente = JsonSerializer.Deserialize<Cliente>("""{"curp":null,"rfc":"eku-900317-3c9"}""", Web)!;

        Assert.Null(cliente.Curp);
        Assert.Equal("EKU9003173C9", cliente.Rfc!.Valor);
    }

    [Theory]
    [InlineData("""{"curp":"XYZ"}""", "La CURP tiene 18 caracteres")]
    [InlineData("""{"rfc":"GODE560230GR8"}""", "no existe")]
    [InlineData("""{"curp":5}""", "debe ser un texto")]
    [InlineData("""{"rfc":true}""", "debe ser un texto")]
    public void Un_texto_que_no_es_la_clave_falla_al_leer(string json, string mensaje)
    {
        var excepcion = Assert.Throws<JsonException>(() => JsonSerializer.Deserialize<Cliente>(json, Web));

        Assert.Contains(mensaje, excepcion.Message, StringComparison.Ordinal);
    }
}
