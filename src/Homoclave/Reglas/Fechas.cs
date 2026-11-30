using System.Globalization;

namespace Homoclave.Reglas;

/// <summary>Las fechas que van dentro de una clave: AAMMDD.</summary>
internal static class Fechas
{
    internal static bool TryCrear(int anio, int mes, int dia, out DateOnly fecha)
    {
        if (mes is >= 1 and <= 12 && dia >= 1 && dia <= DateTime.DaysInMonth(anio, mes))
        {
            fecha = new DateOnly(anio, mes, dia);
            return true;
        }

        fecha = default;
        return false;
    }

    /// <summary>Convierte dos dígitos (ya revisados) en un número.</summary>
    internal static int DosDigitos(ReadOnlySpan<char> digitos) => ((digitos[0] - '0') * 10) + (digitos[1] - '0');

    internal static string AaMmDd(DateOnly fecha) => fecha.ToString("yyMMdd", CultureInfo.InvariantCulture);

    internal static string Legible(DateOnly fecha) => fecha.ToString("dd/MM/yyyy", CultureInfo.InvariantCulture);

    internal static DateOnly HoyUtc() => DateOnly.FromDateTime(DateTime.UtcNow);
}
