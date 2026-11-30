namespace Homoclave;

/// <summary>Opciones para validar una CURP.</summary>
public sealed record OpcionesDeCurp
{
    /// <summary>
    /// Fecha contra la que se rechazan los nacimientos futuros. Por omisión, la fecha de hoy en UTC (que nunca va
    /// atrás de la de México).
    /// </summary>
    public DateOnly? Hoy { get; init; }
}

/// <summary>Opciones para validar un RFC.</summary>
public sealed record OpcionesDeRfc
{
    /// <summary>
    /// Si el dígito verificador que no coincide es un error. Por omisión es solo una advertencia, porque hay RFC
    /// asignados por el SAT que no lo cumplen.
    /// </summary>
    public bool ExigirDigitoVerificador { get; init; }

    /// <summary>Si se aceptan <see cref="Rfc.PublicoEnGeneral"/> y <see cref="Rfc.Extranjero"/>. Por omisión sí.</summary>
    public bool PermitirGenericos { get; init; } = true;

    /// <summary>Si se pide un tipo de persona en particular. Por omisión se aceptan los dos.</summary>
    public TipoDePersona? SoloTipo { get; init; }
}
