namespace Homoclave.Reglas;

/// <summary>Deja una clave escrita a mano como la escribiría el sistema que la emitió.</summary>
internal static class Normalizacion
{
    /// <summary>Más allá de esto no se revisa: ninguna CURP ni RFC, ni con espacios y guiones, se acerca.</summary>
    internal const int LongitudMaximaDeEntrada = 64;

    // La tilde suelta que dejan algunos sistemas al escribir la Ñ como N + tilde (forma NFD).
    internal const char TildeCombinante = '̃';

    /// <summary>Quita espacios y guiones, pasa a mayúsculas y recompone la Ñ.</summary>
    /// <param name="entrada">Como máximo <see cref="LongitudMaximaDeEntrada"/> caracteres.</param>
    internal static string Clave(ReadOnlySpan<char> entrada)
    {
        Span<char> destino = stackalloc char[LongitudMaximaDeEntrada];
        var largo = 0;

        foreach (var caracter in entrada)
        {
            if (char.IsWhiteSpace(caracter) || caracter == '-')
            {
                continue;
            }

            if (caracter == TildeCombinante && largo > 0 && destino[largo - 1] == 'N')
            {
                destino[largo - 1] = 'Ñ';
                continue;
            }

            destino[largo++] = char.ToUpperInvariant(caracter);
        }

        return new string(destino[..largo]);
    }
}
