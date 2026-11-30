namespace Homoclave.Reglas;

/// <summary>
/// Los catálogos de palabras que no se dejan formar con las primeras cuatro letras. La CURP cambia la segunda letra por
/// X; el RFC, la cuarta.
/// </summary>
internal static class PalabrasInconvenientes
{
    // Catálogo de la CURP (RENAPO).
    private static readonly HashSet<string> DeLaCurp = new(StringComparer.Ordinal)
    {
        "BACA", "BAKA", "BUEI", "BUEY", "CACA", "CACO", "CAGA", "CAGO", "CAKA", "CAKO", "COGE", "COGI", "COJA", "COJE",
        "COJI", "COJO", "COLA", "CULO", "FALO", "FETO", "GETA", "GUEI", "GUEY", "JETA", "JOTO", "KACA", "KACO", "KAGA",
        "KAGO", "KAKA", "KAKO", "KOGE", "KOGI", "KOJA", "KOJE", "KOJI", "KOJO", "KOLA", "KULO", "LILO", "LOCA", "LOCO",
        "LOKA", "LOKO", "MAME", "MAMO", "MEAR", "MEAS", "MEON", "MIAR", "MION", "MOCO", "MOKO", "MULA", "MULO", "NACA",
        "NACO", "PEDA", "PEDO", "PENE", "PIPI", "PITO", "POPO", "PUTA", "PUTO", "QULO", "RATA", "ROBA", "ROBE", "ROBO",
        "RUIN", "SENO", "TETA", "VACA", "VAGA", "VAGO", "VAKA", "VUEI", "VUEY", "WUEI", "WUEY",
    };

    // Catálogo del RFC (SAT).
    private static readonly HashSet<string> DelRfc = new(StringComparer.Ordinal)
    {
        "BUEI", "BUEY", "CACA", "CACO", "CAGA", "CAGO", "CAKA", "CAKO", "COGE", "COJA", "COJE", "COJI", "COJO", "CULO",
        "FETO", "GUEY", "JOTO", "KACA", "KACO", "KAGA", "KAGO", "KAKA", "KOGE", "KOJO", "KULO", "MAME", "MAMO", "MEAR",
        "MEAS", "MEON", "MION", "MOCO", "MULA", "PEDA", "PEDO", "PENE", "PUTA", "PUTO", "QULO", "RATA", "RUIN",
    };

    internal static IReadOnlyCollection<string> CatalogoDeCurp => DeLaCurp;

    internal static IReadOnlyCollection<string> CatalogoDeRfc => DelRfc;

    internal static bool EnCurp(string cuatroLetras) => DeLaCurp.Contains(cuatroLetras);

    internal static bool EnRfc(string cuatroLetras) => DelRfc.Contains(cuatroLetras);
}
