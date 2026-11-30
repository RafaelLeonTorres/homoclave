using System.Text.Json;
using System.Text.Json.Serialization;

namespace Homoclave.Serializacion;

/// <summary>Lee y escribe una <see cref="Curp"/> como texto en JSON. Un texto que no es CURP válida falla al leer.</summary>
public sealed class CurpJsonConverter : JsonConverter<Curp>
{
    /// <inheritdoc />
    public override Curp Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
    {
        if (reader.TokenType != JsonTokenType.String)
        {
            throw new JsonException("La CURP debe ser un texto.");
        }

        return Leer(reader.GetString());
    }

    /// <inheritdoc />
    public override void Write(Utf8JsonWriter writer, Curp value, JsonSerializerOptions options)
    {
        ArgumentNullException.ThrowIfNull(writer);
        ArgumentNullException.ThrowIfNull(value);
        writer.WriteStringValue(value.Valor);
    }

    /// <inheritdoc />
    public override Curp ReadAsPropertyName(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options) =>
        Leer(reader.GetString());

    /// <inheritdoc />
    public override void WriteAsPropertyName(Utf8JsonWriter writer, Curp value, JsonSerializerOptions options)
    {
        ArgumentNullException.ThrowIfNull(writer);
        ArgumentNullException.ThrowIfNull(value);
        writer.WritePropertyName(value.Valor);
    }

    private static Curp Leer(string? texto)
    {
        var resultado = Curp.Validar(texto);
        return resultado.Clave ?? throw new JsonException(resultado.Errores.First().Mensaje);
    }
}
