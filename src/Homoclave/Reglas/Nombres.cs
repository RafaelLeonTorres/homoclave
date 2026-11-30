using System.Text;

namespace Homoclave.Reglas;

/// <summary>Reglas para convertir los nombres de una persona en las letras de sus claves.</summary>
internal static class Nombres
{
    // Preposiciones, artículos y partículas que no se toman en cuenta.
    private static readonly HashSet<string> Particulas = new(StringComparer.Ordinal)
    {
        "DA", "DAS", "DE", "DEL", "DER", "DI", "DIE", "DD", "EL", "LA", "LOS", "LAS", "LE", "LES", "MAC", "MC", "VAN",
        "VON", "Y",
    };

    // Si el primer nombre es uno de estos y hay otro, se usa el otro.
    private static readonly HashSet<string> NombresOmitidos = new(StringComparer.Ordinal) { "J", "JOSE", "MA", "MARIA" };

    /// <summary>Las palabras que cuentan de un nombre o apellido, sin acentos y sin partículas.</summary>
    internal static string[] Palabras(string? texto)
    {
        var palabras = Limpiar(texto, puntoSepara: true).Split(' ', StringSplitOptions.RemoveEmptyEntries);
        var sinParticulas = Array.FindAll(palabras, palabra => !Particulas.Contains(palabra));

        // Un apellido que solo tiene "partículas" (por ejemplo "Y") se deja como está.
        return sinParticulas.Length > 0 ? sinParticulas : palabras;
    }

    /// <summary>De un apellido compuesto cuenta la primera palabra.</summary>
    internal static string? Apellido(string? apellido) => Palabras(apellido) is [var primera, ..] ? primera : null;

    /// <summary>El nombre de pila que se usa: José y María se omiten cuando hay otro.</summary>
    internal static string? NombreDeUso(string? nombres) => Palabras(nombres) switch
    {
        [var primero, var segundo, ..] when NombresOmitidos.Contains(primero) => segundo,
        [var primero, ..] => primero,
        _ => null,
    };

    /// <summary>El nombre completo tal como se escribe, que es lo que usa el cálculo de la homoclave.</summary>
    internal static string ParaHomoclave(params string?[] partes) =>
        string.Join(' ', partes.Select(parte => Limpiar(parte, puntoSepara: false)).Where(parte => parte.Length > 0));

    // Mayúsculas y sin acentos; conserva la Ñ, el & y los dígitos. El guion y la diagonal separan palabras; los demás
    // signos se quitan.
    private static string Limpiar(string? texto, bool puntoSepara)
    {
        if (string.IsNullOrWhiteSpace(texto))
        {
            return string.Empty;
        }

        var limpio = new StringBuilder(texto.Length);
        foreach (var original in texto)
        {
            var caracter = char.ToUpperInvariant(original);

            if (caracter == Normalizacion.TildeCombinante && limpio.Length > 0 && limpio[^1] == 'N')
            {
                limpio[^1] = 'Ñ';
                continue;
            }

            caracter = SinAcento(caracter);

            if (char.IsAsciiLetterUpper(caracter) || char.IsAsciiDigit(caracter) || caracter is 'Ñ' or '&')
            {
                limpio.Append(caracter);
            }
            else if (char.IsWhiteSpace(caracter) || caracter == '/' || (puntoSepara && caracter is '-' or '.'))
            {
                if (limpio.Length > 0 && limpio[^1] != ' ')
                {
                    limpio.Append(' ');
                }
            }
        }

        return limpio.ToString().TrimEnd();
    }

    private static char SinAcento(char caracter) => caracter switch
    {
        'Á' or 'À' or 'Ä' or 'Â' or 'Ã' or 'Å' => 'A',
        'É' or 'È' or 'Ë' or 'Ê' => 'E',
        'Í' or 'Ì' or 'Ï' or 'Î' => 'I',
        'Ó' or 'Ò' or 'Ö' or 'Ô' or 'Õ' or 'Ø' => 'O',
        'Ú' or 'Ù' or 'Ü' or 'Û' => 'U',
        'Ý' or 'Ÿ' => 'Y',
        'Ç' => 'C',
        _ => caracter,
    };
}
