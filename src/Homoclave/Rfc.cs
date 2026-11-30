using System.Diagnostics.CodeAnalysis;
using System.Text.Json.Serialization;
using Homoclave.Reglas;
using Homoclave.Serializacion;

namespace Homoclave;

/// <summary>
/// Un Registro Federal de Contribuyentes bien formado, de persona física o moral. Solo se obtiene validando un texto,
/// con <see cref="Validar(string?, OpcionesDeRfc?)"/>, <see cref="Parse(string)"/> o
/// <see cref="TryParse(string?, out Rfc?)"/>.
/// </summary>
/// <remarks>Que un RFC sea válido no prueba que exista ni que sea de quien lo presenta: eso solo lo sabe el SAT.</remarks>
[JsonConverter(typeof(RfcJsonConverter))]
public sealed class Rfc : IEquatable<Rfc>, ISpanParsable<Rfc>
{
    /// <summary>RFC genérico para ventas al público en general.</summary>
    public const string PublicoEnGeneral = "XAXX010101000";

    /// <summary>RFC genérico para clientes extranjeros.</summary>
    public const string Extranjero = "XEXX010101000";

    private static readonly OpcionesDeRfc PorOmision = new();

    private Rfc(string valor, TipoDePersona tipo, IReadOnlyList<Problema> advertencias)
    {
        Valor = valor;
        Tipo = tipo;
        Advertencias = advertencias;
    }

    /// <summary>Los 12 o 13 caracteres, en mayúsculas y sin espacios.</summary>
    public string Valor { get; }

    /// <summary>Persona física o moral.</summary>
    public TipoDePersona Tipo { get; }

    /// <summary>Es <see cref="PublicoEnGeneral"/> o <see cref="Extranjero"/>.</summary>
    public bool EsGenerico => Valor is PublicoEnGeneral or Extranjero;

    /// <summary>La homoclave: los dos caracteres antes del dígito verificador.</summary>
    public string Homoclave => Valor[^3..^1];

    /// <summary>El último carácter.</summary>
    public char DigitoVerificador => Valor[^1];

    /// <summary>
    /// Si el dígito verificador corresponde al resto de la clave. Los genéricos no lo cumplen porque no salen de él.
    /// </summary>
    public bool DigitoVerificadorCorrecto => Verificadores.DeRfc(Valor.AsSpan(0, Valor.Length - 1)) == DigitoVerificador;

    /// <summary>Los dos dígitos del año de nacimiento o de constitución.</summary>
    public int AnioDeDosDigitos => Fechas.DosDigitos(Valor.AsSpan(Valor.Length - 9, 2));

    /// <summary>Mes de nacimiento o de constitución.</summary>
    public int Mes => Fechas.DosDigitos(Valor.AsSpan(Valor.Length - 7, 2));

    /// <summary>Día de nacimiento o de constitución.</summary>
    public int Dia => Fechas.DosDigitos(Valor.AsSpan(Valor.Length - 5, 2));

    /// <summary>Cosas que no son lo esperado pero no impiden aceptar la clave.</summary>
    public IReadOnlyList<Problema> Advertencias { get; }

    /// <summary>
    /// La fecha de nacimiento o de constitución. El RFC no guarda el siglo: se toma el más reciente que no quede en el
    /// futuro.
    /// </summary>
    /// <param name="hoy">Fecha de referencia; por omisión, hoy en UTC.</param>
    public DateOnly FechaProbable(DateOnly? hoy = null)
    {
        var referencia = hoy ?? Fechas.HoyUtc();
        if (Fechas.TryCrear(2000 + AnioDeDosDigitos, Mes, Dia, out var reciente) && reciente <= referencia)
        {
            return reciente;
        }

        return Fechas.TryCrear(1900 + AnioDeDosDigitos, Mes, Dia, out var anterior) ? anterior : reciente;
    }

    /// <summary>Revisa un texto y regresa el RFC, si es válido, y todos los problemas encontrados. No lanza.</summary>
    /// <param name="valor">El RFC; se aceptan minúsculas, espacios y guiones.</param>
    /// <param name="opciones">Opciones de validación.</param>
    public static ResultadoDeValidacion<Rfc> Validar(string? valor, OpcionesDeRfc? opciones = null) =>
        Revisar(valor, opciones ?? PorOmision);

    /// <summary>Verdadero si el texto es un RFC válido.</summary>
    public static bool EsValido(string? valor) => Validar(valor).EsValido;

    /// <summary>Convierte un texto en un RFC.</summary>
    /// <exception cref="FormatException">El texto no es un RFC válido; el mensaje dice por qué.</exception>
    public static Rfc Parse(string valor)
    {
        ArgumentNullException.ThrowIfNull(valor);
        return OLanzar(Revisar(valor, PorOmision));
    }

    /// <summary>Convierte un texto en un RFC, sin lanzar.</summary>
    public static bool TryParse([NotNullWhen(true)] string? valor, [NotNullWhen(true)] out Rfc? rfc)
    {
        rfc = Revisar(valor, PorOmision).Clave;
        return rfc is not null;
    }

    // IParsable e ISpanParsable van como implementación explícita: el RFC no depende de la cultura, así que en
    // público basta con Parse y TryParse sin IFormatProvider.
    static Rfc IParsable<Rfc>.Parse(string s, IFormatProvider? provider) => Parse(s);

    static bool IParsable<Rfc>.TryParse(string? s, IFormatProvider? provider, [MaybeNullWhen(false)] out Rfc result)
    {
        result = Revisar(s, PorOmision).Clave;
        return result is not null;
    }

    static Rfc ISpanParsable<Rfc>.Parse(ReadOnlySpan<char> s, IFormatProvider? provider) =>
        OLanzar(Revisar(s, PorOmision));

    static bool ISpanParsable<Rfc>.TryParse(ReadOnlySpan<char> s, IFormatProvider? provider, [MaybeNullWhen(false)] out Rfc result)
    {
        result = Revisar(s, PorOmision).Clave;
        return result is not null;
    }

    /// <summary>
    /// Calcula el dígito verificador a partir de lo que va antes: 11 caracteres (persona moral) o 12 (persona física).
    /// </summary>
    /// <exception cref="ArgumentException">No son los caracteres de un RFC.</exception>
    public static char CalcularDigitoVerificador(string sinDigito)
    {
        ArgumentNullException.ThrowIfNull(sinDigito);

        var texto = sinDigito.Length <= Normalizacion.LongitudMaximaDeEntrada
            ? Normalizacion.Clave(sinDigito)
            : string.Empty;

        if (texto.Length is not (11 or 12) || !texto.All(Verificadores.EsCaracterDeRfc))
        {
            throw new ArgumentException("Se necesitan los 11 o 12 caracteres que van antes del dígito.", nameof(sinDigito));
        }

        return Verificadores.DeRfc(texto);
    }

    /// <summary>
    /// Calcula el RFC probable de una persona física: letras, fecha, homoclave y dígito verificador. El SAT asigna la
    /// homoclave y puede cambiarla para que no haya dos iguales, así que el RFC oficial puede ser otro.
    /// </summary>
    /// <exception cref="ArgumentException">Faltan el nombre o los apellidos.</exception>
    public static Rfc Calcular(DatosDePersona datos)
    {
        var letras = LetrasDeLaClave.DeRfc(datos);
        var homoclave = CalculoDeHomoclave.Calcular(
            Nombres.ParaHomoclave(datos.PrimerApellido, datos.SegundoApellido, datos.Nombres));

        var sinDigito = letras + Fechas.AaMmDd(datos.FechaDeNacimiento) + homoclave;
        return Parse(sinDigito + Verificadores.DeRfc(sinDigito));
    }

    /// <summary>Compara el RFC con los datos de una persona física: letras y fecha; la homoclave se informa aparte.</summary>
    /// <exception cref="ArgumentException">Faltan el nombre o los apellidos.</exception>
    public Correspondencia Comparar(DatosDePersona datos)
    {
        ArgumentNullException.ThrowIfNull(datos);

        if (Tipo == TipoDePersona.Moral)
        {
            return new Correspondencia(
                [new Diferencia(ParteDeClave.TipoDePersona, nameof(TipoDePersona.Fisica), nameof(TipoDePersona.Moral))]);
        }

        var diferencias = new List<Diferencia>();
        var letras = LetrasDeLaClave.DeRfc(datos);
        if (!string.Equals(letras, Valor[..4], StringComparison.Ordinal))
        {
            diferencias.Add(new Diferencia(ParteDeClave.Letras, letras, Valor[..4]));
        }

        var fecha = Fechas.AaMmDd(datos.FechaDeNacimiento);
        if (!string.Equals(fecha, Valor[4..10], StringComparison.Ordinal))
        {
            diferencias.Add(new Diferencia(ParteDeClave.FechaDeNacimiento, fecha, Valor[4..10]));
        }

        var homoclave = CalculoDeHomoclave.Calcular(
            Nombres.ParaHomoclave(datos.PrimerApellido, datos.SegundoApellido, datos.Nombres));

        return new Correspondencia(diferencias.AsReadOnly(), string.Equals(homoclave, Homoclave, StringComparison.Ordinal));
    }

    /// <inheritdoc />
    public bool Equals(Rfc? other) => other is not null && string.Equals(Valor, other.Valor, StringComparison.Ordinal);

    /// <inheritdoc />
    public override bool Equals(object? obj) => Equals(obj as Rfc);

    /// <inheritdoc />
    public override int GetHashCode() => Valor.GetHashCode(StringComparison.Ordinal);

    /// <summary>Regresa <see cref="Valor"/>.</summary>
    public override string ToString() => Valor;

    /// <summary>Igualdad por valor.</summary>
    public static bool operator ==(Rfc? izquierda, Rfc? derecha) => Equals(izquierda, derecha);

    /// <summary>Desigualdad por valor.</summary>
    public static bool operator !=(Rfc? izquierda, Rfc? derecha) => !Equals(izquierda, derecha);

    private static Rfc OLanzar(ResultadoDeValidacion<Rfc> resultado) =>
        resultado.Clave ?? throw new FormatException(resultado.Errores.First().Mensaje);

    private static ResultadoDeValidacion<Rfc> Revisar(ReadOnlySpan<char> entrada, OpcionesDeRfc opciones)
    {
        if (entrada.IsWhiteSpace())
        {
            return Invalido(CodigoDeProblema.Vacio, "El RFC está vacío.");
        }

        const string Medida = "El RFC tiene 13 caracteres (persona física) o 12 (persona moral)";
        if (entrada.Length > Normalizacion.LongitudMaximaDeEntrada)
        {
            return Invalido(CodigoDeProblema.Longitud, $"{Medida}.");
        }

        var texto = Normalizacion.Clave(entrada);
        if (texto.Length is not (12 or 13))
        {
            return Invalido(CodigoDeProblema.Longitud, $"{Medida} y se recibieron {texto.Length}.");
        }

        var tipo = texto.Length == 13 ? TipoDePersona.Fisica : TipoDePersona.Moral;
        var letras = texto.Length - 9;

        var problemas = new List<Problema>();
        void Error(CodigoDeProblema codigo, string mensaje) => problemas.Add(new Problema(codigo, Gravedad.Error, mensaje));
        void Advertencia(CodigoDeProblema codigo, string mensaje) => problemas.Add(new Problema(codigo, Gravedad.Advertencia, mensaje));

        if (!texto[..letras].All(c => char.IsAsciiLetterUpper(c) || c is 'Ñ' or '&'))
        {
            Error(CodigoDeProblema.Formato, $"Los primeros {letras} caracteres son letras (puede haber Ñ y &).");
        }

        var fecha = texto.AsSpan(letras, 6);
        var fechaNumerica = !fecha.ContainsAnyExceptInRange('0', '9');
        if (!fechaNumerica)
        {
            Error(CodigoDeProblema.Formato, $"Las posiciones {letras + 1} a {letras + 6} son la fecha (AAMMDD) y solo llevan dígitos.");
        }

        if (!texto[^3..^1].All(c => char.IsAsciiLetterUpper(c) || char.IsAsciiDigit(c)))
        {
            Error(CodigoDeProblema.Formato, "La homoclave son dos letras o números.");
        }

        if (texto[^1] != 'A' && !char.IsAsciiDigit(texto[^1]))
        {
            Error(CodigoDeProblema.Formato, "El último carácter es el dígito verificador: un número o la letra A.");
        }

        if (fechaNumerica)
        {
            var anio = Fechas.DosDigitos(fecha[..2]);
            var mes = Fechas.DosDigitos(fecha[2..4]);
            var dia = Fechas.DosDigitos(fecha[4..6]);

            // No se sabe el siglo: basta con que exista en alguno de los dos.
            if (!Fechas.TryCrear(1900 + anio, mes, dia, out _) && !Fechas.TryCrear(2000 + anio, mes, dia, out _))
            {
                Error(CodigoDeProblema.FechaInexistente, $"La fecha {fecha} (AAMMDD) no existe.");
            }
        }

        var esGenerico = texto is PublicoEnGeneral or Extranjero;
        if (esGenerico && !opciones.PermitirGenericos)
        {
            Error(CodigoDeProblema.GenericoNoPermitido, $"No se acepta el RFC genérico {texto}.");
        }

        if (opciones.SoloTipo is { } pedido && pedido != tipo)
        {
            Error(
                CodigoDeProblema.TipoDePersona,
                pedido == TipoDePersona.Moral
                    ? "Se esperaba el RFC de una persona moral (12 caracteres)."
                    : "Se esperaba el RFC de una persona física (13 caracteres).");
        }

        if (tipo == TipoDePersona.Fisica && PalabrasInconvenientes.EnRfc(texto[..4]))
        {
            Advertencia(
                CodigoDeProblema.PalabraInconveniente,
                $"'{texto[..4]}' está en el catálogo de palabras inconvenientes: el SAT cambia la cuarta letra por X.");
        }

        if (!esGenerico
            && problemas.TrueForAll(p => p.Codigo != CodigoDeProblema.Formato)
            && Verificadores.DeRfc(texto.AsSpan(0, texto.Length - 1)) != texto[^1])
        {
            const string Mensaje = "El dígito verificador no coincide: confirma el RFC con la constancia de situación fiscal.";
            if (opciones.ExigirDigitoVerificador)
            {
                Error(CodigoDeProblema.DigitoVerificador, Mensaje);
            }
            else
            {
                Advertencia(CodigoDeProblema.DigitoVerificador, Mensaje);
            }
        }

        var lista = problemas.AsReadOnly();
        if (problemas.Exists(p => p.Gravedad == Gravedad.Error))
        {
            return new ResultadoDeValidacion<Rfc>(null, lista);
        }

        return new ResultadoDeValidacion<Rfc>(new Rfc(texto, tipo, lista), lista);
    }

    private static ResultadoDeValidacion<Rfc> Invalido(CodigoDeProblema codigo, string mensaje) =>
        new(null, [new Problema(codigo, Gravedad.Error, mensaje)]);
}
