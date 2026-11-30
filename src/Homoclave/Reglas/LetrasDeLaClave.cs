namespace Homoclave.Reglas;

/// <summary>Qué letras del nombre y de los apellidos forman la CURP y el RFC de una persona física.</summary>
internal static class LetrasDeLaClave
{
    private const char Relleno = 'X';

    /// <summary>Las cuatro letras y las tres consonantes internas de la CURP.</summary>
    internal static (string Letras, string Consonantes) DeCurp(DatosDePersona datos)
    {
        var (paterno, materno, nombre) = Partes(datos);

        // Con un solo apellido, ese cuenta como el primero y el lugar del segundo se llena con X.
        if (paterno is null)
        {
            (paterno, materno) = (materno!, null);
        }

        Span<char> letras =
        [
            LetraDeCurp(paterno[0]),
            LetraDeCurp(VocalInterna(paterno)),
            materno is null ? Relleno : LetraDeCurp(materno[0]),
            LetraDeCurp(nombre[0]),
        ];

        if (PalabrasInconvenientes.EnCurp(new string(letras)))
        {
            letras[1] = Relleno;
        }

        ReadOnlySpan<char> consonantes =
        [
            ConsonanteInterna(paterno),
            materno is null ? Relleno : ConsonanteInterna(materno),
            ConsonanteInterna(nombre),
        ];

        return (new string(letras), new string(consonantes));
    }

    /// <summary>Las cuatro letras del RFC de una persona física.</summary>
    internal static string DeRfc(DatosDePersona datos)
    {
        var (paterno, materno, nombre) = Partes(datos);

        string letras;
        if (paterno is null || materno is null)
        {
            // Con un solo apellido: sus dos primeras letras y las dos primeras del nombre.
            letras = DosPrimeras(paterno ?? materno!) + DosPrimeras(nombre);
        }
        else if (paterno.Length <= 2)
        {
            // Primer apellido de una o dos letras: la inicial de cada apellido y dos letras del nombre.
            letras = $"{paterno[0]}{materno[0]}{DosPrimeras(nombre)}";
        }
        else
        {
            letras = $"{paterno[0]}{VocalInterna(paterno)}{materno[0]}{nombre[0]}";
        }

        return PalabrasInconvenientes.EnRfc(letras) ? string.Concat(letras.AsSpan(0, 3), "X") : letras;
    }

    // Las palabras de cada parte que cuentan, ya limpias y sin dígitos.
    private static (string? Paterno, string? Materno, string Nombre) Partes(DatosDePersona datos)
    {
        ArgumentNullException.ThrowIfNull(datos);

        var paterno = SoloLetras(Nombres.Apellido(datos.PrimerApellido));
        var materno = SoloLetras(Nombres.Apellido(datos.SegundoApellido));
        var nombre = SoloLetras(Nombres.NombreDeUso(datos.Nombres));

        if (nombre is null)
        {
            throw new ArgumentException("Falta el nombre de pila.", nameof(datos));
        }

        if (paterno is null && materno is null)
        {
            throw new ArgumentException("Se necesita al menos un apellido.", nameof(datos));
        }

        return (paterno, materno, nombre);
    }

    private static string? SoloLetras(string? palabra)
    {
        if (palabra is null)
        {
            return null;
        }

        var letras = new string(palabra.Where(c => char.IsAsciiLetterUpper(c) || c is 'Ñ' or '&').ToArray());
        return letras.Length == 0 ? null : letras;
    }

    private static string DosPrimeras(string palabra) =>
        palabra.Length >= 2 ? palabra[..2] : palabra + Relleno;

    // La CURP no usa Ñ ni otros signos: van como X.
    private static char LetraDeCurp(char caracter) => char.IsAsciiLetterUpper(caracter) ? caracter : Relleno;

    private static bool EsVocal(char caracter) => caracter is 'A' or 'E' or 'I' or 'O' or 'U';

    /// <summary>La primera vocal después de la primera letra, o X si no hay.</summary>
    private static char VocalInterna(string palabra)
    {
        for (var i = 1; i < palabra.Length; i++)
        {
            if (EsVocal(palabra[i]))
            {
                return palabra[i];
            }
        }

        return Relleno;
    }

    /// <summary>La primera consonante después de la primera letra, o X si no hay (la Ñ también va como X).</summary>
    private static char ConsonanteInterna(string palabra)
    {
        for (var i = 1; i < palabra.Length; i++)
        {
            if (!EsVocal(palabra[i]) && palabra[i] != '&')
            {
                return LetraDeCurp(palabra[i]);
            }
        }

        return Relleno;
    }
}
