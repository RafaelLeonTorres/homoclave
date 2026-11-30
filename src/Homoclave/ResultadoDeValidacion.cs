using System.Diagnostics.CodeAnalysis;

namespace Homoclave;

/// <summary>Resultado de validar una clave: la clave, si es válida, y todos los problemas encontrados.</summary>
/// <typeparam name="TClave"><see cref="Curp"/> o <see cref="Rfc"/>.</typeparam>
public sealed class ResultadoDeValidacion<TClave>
    where TClave : class
{
    internal ResultadoDeValidacion(TClave? clave, IReadOnlyList<Problema> problemas)
    {
        Clave = clave;
        Problemas = problemas;
    }

    /// <summary>La clave validada, o <see langword="null"/> si hubo algún error.</summary>
    public TClave? Clave { get; }

    /// <summary>Verdadero si no hubo errores (puede haber advertencias).</summary>
    [MemberNotNullWhen(true, nameof(Clave))]
    public bool EsValido => Clave is not null;

    /// <summary>Errores y advertencias, en el orden en que se revisaron.</summary>
    public IReadOnlyList<Problema> Problemas { get; }

    /// <summary>Solo los errores.</summary>
    public IEnumerable<Problema> Errores => Problemas.Where(p => p.Gravedad == Gravedad.Error);

    /// <summary>Solo las advertencias.</summary>
    public IEnumerable<Problema> Advertencias => Problemas.Where(p => p.Gravedad == Gravedad.Advertencia);
}
