namespace Homoclave.Reglas;

/// <summary>Los dos dígitos verificadores: el de la CURP (módulo 10) y el del RFC (módulo 11).</summary>
internal static class Verificadores
{
    // La posición de cada carácter en estas cadenas es el valor que entra en la suma.
    private const string AlfabetoCurp = "0123456789ABCDEFGHIJKLMNÑOPQRSTUVWXYZ";
    private const string AlfabetoRfc = "0123456789ABCDEFGHIJKLMN&OPQRSTUVWXYZ Ñ";

    private const int ValorDelEspacioEnRfc = 37;

    internal static bool EsCaracterDeCurp(char caracter) => AlfabetoCurp.Contains(caracter);

    internal static bool EsCaracterDeRfc(char caracter) => caracter != ' ' && AlfabetoRfc.Contains(caracter);

    /// <summary>Dígito de la CURP a partir de sus primeros 17 caracteres: pesos de 18 a 2, módulo 10.</summary>
    internal static char DeCurp(ReadOnlySpan<char> primeros17)
    {
        var suma = 0;
        for (var i = 0; i < 17; i++)
        {
            suma += AlfabetoCurp.IndexOf(primeros17[i]) * (18 - i);
        }

        return (char)('0' + ((10 - (suma % 10)) % 10));
    }

    /// <summary>
    /// Dígito del RFC a partir de lo que va antes de él (11 caracteres si es persona moral, 12 si es física):
    /// pesos de 13 a 2, módulo 11. A la persona moral se le antepone un espacio para llegar a 12.
    /// </summary>
    internal static char DeRfc(ReadOnlySpan<char> sinDigito)
    {
        var desfase = 12 - sinDigito.Length;
        var suma = desfase == 1 ? ValorDelEspacioEnRfc * 13 : 0;

        for (var i = 0; i < sinDigito.Length; i++)
        {
            suma += AlfabetoRfc.IndexOf(sinDigito[i]) * (13 - i - desfase);
        }

        var valor = (11 - (suma % 11)) % 11;
        return valor == 10 ? 'A' : (char)('0' + valor);
    }
}
