using System.Text.Json;
using System.Text.Json.Serialization;

namespace Homoclave.Serializacion;

/// <summary>Lee y escribe un <see cref="Rfc"/> como texto en JSON. Un texto que no es un RFC válido falla al leer.</summary>
public sealed class RfcJsonConverter : JsonConverter<Rfc>
{
    /// <inheritdoc />
    public override Rfc Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
    {
        if (reader.TokenType != JsonTokenType.String)
        {
            throw new JsonException("El RFC debe ser un texto.");
        }

        return Leer(reader.GetString());
    }

    /// <inheritdoc />
    public override void Write(Utf8JsonWriter writer, Rfc value, JsonSerializerOptions options)
    {
        ArgumentNullException.ThrowIfNull(writer);
        ArgumentNullException.ThrowIfNull(value);
        writer.WriteStringValue(value.Valor);
    }

    /// <inheritdoc />
    public override Rfc ReadAsPropertyName(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options) =>
        Leer(reader.GetString());

    /// <inheritdoc />
    public override void WriteAsPropertyName(Utf8JsonWriter writer, Rfc value, JsonSerializerOptions options)
    {
        ArgumentNullException.ThrowIfNull(writer);
        ArgumentNullException.ThrowIfNull(value);
        writer.WritePropertyName(value.Valor);
    }

    private static Rfc Leer(string? texto)
    {
        var resultado = Rfc.Validar(texto);
        return resultado.Clave ?? throw new JsonException(resultado.Errores.First().Mensaje);
    }
}
