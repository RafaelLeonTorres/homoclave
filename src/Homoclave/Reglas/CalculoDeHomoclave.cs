using System.Text;

namespace Homoclave.Reglas;

/// <summary>Los dos primeros caracteres de la homoclave, que salen del nombre completo.</summary>
internal static class CalculoDeHomoclave
{
    private const string Caracteres = "123456789ABCDEFGHIJKLMNPQRSTUVWXYZ";

    internal static string Calcular(string nombreCompleto)
    {
        // Cada carácter se vuelve un número de dos cifras, con un cero al principio de la cadena.
        var cifras = new StringBuilder("0", (nombreCompleto.Length * 2) + 1);
        foreach (var caracter in nombreCompleto)
        {
            var valor = Valor(caracter);
            if (valor >= 0)
            {
                cifras.Append((char)('0' + (valor / 10))).Append((char)('0' + (valor % 10)));
            }
        }

        // Se multiplica cada par de cifras por la segunda del par.
        var suma = 0;
        for (var i = 0; i < cifras.Length - 1; i++)
        {
            var primera = cifras[i] - '0';
            var segunda = cifras[i + 1] - '0';
            suma += ((primera * 10) + segunda) * segunda;
        }

        var ultimasTres = suma % 1000;
        return new string([Caracteres[ultimasTres / 34], Caracteres[ultimasTres % 34]]);
    }

    private static int Valor(char caracter) => caracter switch
    {
        ' ' => 0,
        >= '0' and <= '9' => caracter - '0',
        '&' => 10,
        >= 'A' and <= 'I' => 11 + (caracter - 'A'),
        >= 'J' and <= 'R' => 21 + (caracter - 'J'),
        >= 'S' and <= 'Z' => 32 + (caracter - 'S'),
        'Ñ' => 40,
        _ => -1,
    };
}
