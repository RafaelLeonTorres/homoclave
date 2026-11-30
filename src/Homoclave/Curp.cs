using System.Diagnostics.CodeAnalysis;
using System.Text.Json.Serialization;
using Homoclave.Reglas;
using Homoclave.Serializacion;

namespace Homoclave;

/// <summary>
/// Una Clave Única de Registro de Población bien formada. Solo se obtiene validando un texto, con
/// <see cref="Validar(string?, OpcionesDeCurp?)"/>, <see cref="Parse(string)"/> o
/// <see cref="TryParse(string?, out Curp?)"/>.
/// </summary>
/// <remarks>Que una CURP sea válida no prueba que exista ni que sea de quien la presenta: eso solo lo sabe RENAPO.</remarks>
[JsonConverter(typeof(CurpJsonConverter))]
public sealed class Curp : IEquatable<Curp>, ISpanParsable<Curp>
{
    /// <summary>Número de caracteres de una CURP.</summary>
    public const int Longitud = 18;

    private static readonly OpcionesDeCurp PorOmision = new();

    private Curp(string valor, DateOnly fecha, Sexo sexo, EntidadFederativa entidad, IReadOnlyList<Problema> advertencias)
    {
        Valor = valor;
        FechaDeNacimiento = fecha;
        Sexo = sexo;
        Entidad = entidad;
        Advertencias = advertencias;
    }

    /// <summary>Los 18 caracteres, en mayúsculas y sin espacios.</summary>
    public string Valor { get; }

    /// <summary>Fecha de nacimiento; el carácter 17 dice el siglo.</summary>
    public DateOnly FechaDeNacimiento { get; }

    /// <summary>Sexo registrado.</summary>
    public Sexo Sexo { get; }

    /// <summary>Entidad de nacimiento.</summary>
    public EntidadFederativa Entidad { get; }

    /// <summary>Carácter 17: distingue claves iguales y dice el siglo (dígito hasta 1999, letra desde 2000).</summary>
    public char Diferenciador => Valor[16];

    /// <summary>Carácter 18.</summary>
    public char DigitoVerificador => Valor[17];

    /// <summary>Cosas que no son lo esperado pero no impiden aceptar la clave.</summary>
    public IReadOnlyList<Problema> Advertencias { get; }

    /// <summary>Revisa un texto y regresa la CURP, si es válida, y todos los problemas encontrados. No lanza.</summary>
    /// <param name="valor">La CURP; se aceptan minúsculas, espacios y guiones.</param>
    /// <param name="opciones">Opciones de validación.</param>
    public static ResultadoDeValidacion<Curp> Validar(string? valor, OpcionesDeCurp? opciones = null) =>
        Revisar(valor, opciones ?? PorOmision);

    /// <summary>Verdadero si el texto es una CURP válida.</summary>
    public static bool EsValida(string? valor) => Validar(valor).EsValido;

    /// <summary>Convierte un texto en una CURP.</summary>
    /// <exception cref="FormatException">El texto no es una CURP válida; el mensaje dice por qué.</exception>
    public static Curp Parse(string valor)
    {
        ArgumentNullException.ThrowIfNull(valor);
        return OLanzar(Revisar(valor, PorOmision));
    }

    /// <summary>Convierte un texto en una CURP, sin lanzar.</summary>
    public static bool TryParse([NotNullWhen(true)] string? valor, [NotNullWhen(true)] out Curp? curp)
    {
        curp = Revisar(valor, PorOmision).Clave;
        return curp is not null;
    }

    // IParsable e ISpanParsable van como implementación explícita: la CURP no depende de la cultura, así que en
    // público basta con Parse y TryParse sin IFormatProvider.
    static Curp IParsable<Curp>.Parse(string s, IFormatProvider? provider) => Parse(s);

    static bool IParsable<Curp>.TryParse(string? s, IFormatProvider? provider, [MaybeNullWhen(false)] out Curp result)
    {
        result = Revisar(s, PorOmision).Clave;
        return result is not null;
    }

    static Curp ISpanParsable<Curp>.Parse(ReadOnlySpan<char> s, IFormatProvider? provider) =>
        OLanzar(Revisar(s, PorOmision));

    static bool ISpanParsable<Curp>.TryParse(ReadOnlySpan<char> s, IFormatProvider? provider, [MaybeNullWhen(false)] out Curp result)
    {
        result = Revisar(s, PorOmision).Clave;
        return result is not null;
    }

    /// <summary>Calcula el dígito verificador (carácter 18) a partir de los primeros 17.</summary>
    /// <exception cref="ArgumentException">No son 17 caracteres de CURP.</exception>
    public static char CalcularDigitoVerificador(string primeros17)
    {
        ArgumentNullException.ThrowIfNull(primeros17);

        var texto = primeros17.Length <= Normalizacion.LongitudMaximaDeEntrada
            ? Normalizacion.Clave(primeros17)
            : string.Empty;

        if (texto.Length != Longitud - 1 || !texto.All(Verificadores.EsCaracterDeCurp))
        {
            throw new ArgumentException("Se necesitan los primeros 17 caracteres de la CURP.", nameof(primeros17));
        }

        return Verificadores.DeCurp(texto);
    }

    /// <summary>
    /// Calcula las primeras 16 posiciones de la CURP. Las dos últimas las asigna RENAPO (el diferenciador depende de
    /// las claves que ya existan).
    /// </summary>
    /// <param name="datos">Deben incluir el sexo y la entidad.</param>
    /// <exception cref="ArgumentException">Faltan datos.</exception>
    public static string CalcularPrefijo(DatosDePersona datos)
    {
        ArgumentNullException.ThrowIfNull(datos);

        if (datos.Sexo is not { } sexo || !Enum.IsDefined(sexo))
        {
            throw new ArgumentException("Para calcular la CURP se necesita el sexo.", nameof(datos));
        }

        if (datos.Entidad is not { } entidad)
        {
            throw new ArgumentException("Para calcular la CURP se necesita la entidad de nacimiento.", nameof(datos));
        }

        var (letras, consonantes) = LetrasDeLaClave.DeCurp(datos);
        return string.Concat(
            letras,
            Fechas.AaMmDd(datos.FechaDeNacimiento),
            CodigoDe(sexo),
            entidad.ObtenerCodigo(),
            consonantes);
    }

    /// <summary>
    /// Compara la CURP con los datos de una persona. El sexo y la entidad solo se comparan si vienen en los datos.
    /// </summary>
    /// <exception cref="ArgumentException">Faltan el nombre o los apellidos.</exception>
    public Correspondencia Comparar(DatosDePersona datos)
    {
        ArgumentNullException.ThrowIfNull(datos);

        var (letras, consonantes) = LetrasDeLaClave.DeCurp(datos);
        var diferencias = new List<Diferencia>();

        void Anotar(ParteDeClave parte, string esperado, string encontrado)
        {
            if (!string.Equals(esperado, encontrado, StringComparison.Ordinal))
            {
                diferencias.Add(new Diferencia(parte, esperado, encontrado));
            }
        }

        Anotar(ParteDeClave.Letras, letras, Valor[..4]);
        Anotar(ParteDeClave.FechaDeNacimiento, Fechas.Legible(datos.FechaDeNacimiento), Fechas.Legible(FechaDeNacimiento));

        if (datos.Sexo is { } sexo)
        {
            Anotar(ParteDeClave.Sexo, CodigoDe(sexo), CodigoDe(Sexo));
        }

        if (datos.Entidad is { } entidad)
        {
            Anotar(ParteDeClave.Entidad, entidad.ObtenerCodigo(), Entidad.ObtenerCodigo());
        }

        Anotar(ParteDeClave.Consonantes, consonantes, Valor[13..16]);

        return new Correspondencia(diferencias.AsReadOnly());
    }

    /// <inheritdoc />
    public bool Equals(Curp? other) => other is not null && string.Equals(Valor, other.Valor, StringComparison.Ordinal);

    /// <inheritdoc />
    public override bool Equals(object? obj) => Equals(obj as Curp);

    /// <inheritdoc />
    public override int GetHashCode() => Valor.GetHashCode(StringComparison.Ordinal);

    /// <summary>Regresa <see cref="Valor"/>.</summary>
    public override string ToString() => Valor;

    /// <summary>Igualdad por valor.</summary>
    public static bool operator ==(Curp? izquierda, Curp? derecha) => Equals(izquierda, derecha);

    /// <summary>Desigualdad por valor.</summary>
    public static bool operator !=(Curp? izquierda, Curp? derecha) => !Equals(izquierda, derecha);

    private static string CodigoDe(Sexo sexo) => sexo switch
    {
        Sexo.Hombre => "H",
        Sexo.Mujer => "M",
        Sexo.NoBinario => "X",
        _ => throw new ArgumentOutOfRangeException(nameof(sexo), sexo, "No es un sexo conocido."),
    };

    private static Curp OLanzar(ResultadoDeValidacion<Curp> resultado) =>
        resultado.Clave ?? throw new FormatException(resultado.Errores.First().Mensaje);

    private static ResultadoDeValidacion<Curp> Revisar(ReadOnlySpan<char> entrada, OpcionesDeCurp opciones)
    {
        if (entrada.IsWhiteSpace())
        {
            return Invalida(CodigoDeProblema.Vacio, "La CURP está vacía.");
        }

        if (entrada.Length > Normalizacion.LongitudMaximaDeEntrada)
        {
            return Invalida(CodigoDeProblema.Longitud, $"La CURP tiene {Longitud} caracteres.");
        }

        var texto = Normalizacion.Clave(entrada);
        if (texto.Length != Longitud)
        {
            return Invalida(
                CodigoDeProblema.Longitud,
                $"La CURP tiene {Longitud} caracteres y se recibieron {texto.Length}.");
        }

        var problemas = new List<Problema>();
        void Error(CodigoDeProblema codigo, string mensaje) => problemas.Add(new Problema(codigo, Gravedad.Error, mensaje));

        if (!char.IsAsciiLetterUpper(texto[0]) || !char.IsAsciiLetterUpper(texto[2]) || !char.IsAsciiLetterUpper(texto[3]))
        {
            Error(CodigoDeProblema.Formato, "Las posiciones 1, 3 y 4 son letras: las iniciales de los apellidos y del nombre.");
        }

        if (texto[1] is not ('A' or 'E' or 'I' or 'O' or 'U' or 'X'))
        {
            Error(CodigoDeProblema.Formato, "La posición 2 es la primera vocal interna del primer apellido: A, E, I, O, U o X.");
        }

        var fechaNumerica = !texto.AsSpan(4, 6).ContainsAnyExceptInRange('0', '9');
        if (!fechaNumerica)
        {
            Error(CodigoDeProblema.Formato, "Las posiciones 5 a 10 son la fecha de nacimiento (AAMMDD) y solo llevan dígitos.");
        }

        Sexo? sexo = texto[10] switch
        {
            'H' => Sexo.Hombre,
            'M' => Sexo.Mujer,
            'X' => Sexo.NoBinario,
            _ => null,
        };
        if (sexo is null)
        {
            Error(CodigoDeProblema.Sexo, $"La posición 11 es el sexo (H, M o X) y dice '{texto[10]}'.");
        }

        if (!EntidadesFederativas.TryDesdeCodigo(texto.AsSpan(11, 2), out var entidad))
        {
            Error(CodigoDeProblema.Entidad, $"'{texto[11..13]}' no es una clave de entidad federativa.");
        }

        if (!texto[13..16].All(EsConsonante))
        {
            Error(CodigoDeProblema.Formato, "Las posiciones 14 a 16 son consonantes internas (o X).");
        }

        var diferenciador = texto[16];
        var siglo = char.IsAsciiDigit(diferenciador) ? 1900 : char.IsAsciiLetterUpper(diferenciador) ? 2000 : 0;
        if (siglo == 0)
        {
            Error(CodigoDeProblema.Formato, "La posición 17 es un dígito (nacidos hasta 1999) o una letra (desde 2000).");
        }

        if (!char.IsAsciiDigit(texto[17]))
        {
            Error(CodigoDeProblema.Formato, "La posición 18 es el dígito verificador: un número.");
        }

        var fecha = default(DateOnly);
        if (fechaNumerica && siglo != 0)
        {
            var anio = siglo + Fechas.DosDigitos(texto.AsSpan(4, 2));
            var mes = Fechas.DosDigitos(texto.AsSpan(6, 2));
            var dia = Fechas.DosDigitos(texto.AsSpan(8, 2));

            if (!Fechas.TryCrear(anio, mes, dia, out fecha))
            {
                Error(CodigoDeProblema.FechaInexistente, $"La fecha de nacimiento {dia:00}/{mes:00}/{anio} no existe.");
            }
            else if (fecha > (opciones.Hoy ?? Fechas.HoyUtc()))
            {
                Error(CodigoDeProblema.FechaFutura, $"La fecha de nacimiento {Fechas.Legible(fecha)} todavía no llega.");
            }
        }

        if (PalabrasInconvenientes.EnCurp(texto[..4]))
        {
            Error(
                CodigoDeProblema.PalabraInconveniente,
                $"'{texto[..4]}' está en el catálogo de palabras inconvenientes: la CURP llevaría X en la posición 2.");
        }

        // Solo tiene sentido calcular el dígito si todos los caracteres son de los que usa la CURP.
        if (char.IsAsciiDigit(texto[17])
            && texto[..17].All(Verificadores.EsCaracterDeCurp)
            && Verificadores.DeCurp(texto) != texto[17])
        {
            Error(CodigoDeProblema.DigitoVerificador, "El dígito verificador no coincide: revisa que la CURP esté bien escrita.");
        }

        if (siglo == 2000 && diferenciador > 'J')
        {
            problemas.Add(new Problema(
                CodigoDeProblema.Diferenciador,
                Gravedad.Advertencia,
                $"El instructivo de la CURP usa de la A a la J en la posición 17 y se encontró '{diferenciador}'."));
        }

        var lista = problemas.AsReadOnly();
        if (problemas.Exists(p => p.Gravedad == Gravedad.Error))
        {
            return new ResultadoDeValidacion<Curp>(null, lista);
        }

        var curp = new Curp(texto, fecha, sexo!.Value, entidad, lista);
        return new ResultadoDeValidacion<Curp>(curp, lista);
    }

    private static bool EsConsonante(char caracter) =>
        caracter is >= 'B' and <= 'Z' and not ('E' or 'I' or 'O' or 'U');

    private static ResultadoDeValidacion<Curp> Invalida(CodigoDeProblema codigo, string mensaje) =>
        new(null, [new Problema(codigo, Gravedad.Error, mensaje)]);
}
