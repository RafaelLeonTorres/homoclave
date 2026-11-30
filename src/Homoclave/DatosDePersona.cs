namespace Homoclave;

/// <summary>Datos de una persona física, como aparecen en su acta de nacimiento.</summary>
/// <remarks>Se puede escribir con acentos, mayúsculas o minúsculas y con partículas como "de la".</remarks>
public sealed record DatosDePersona
{
    /// <summary>Nombre o nombres de pila, por ejemplo <c>María Fernanda</c>.</summary>
    public required string Nombres { get; init; }

    /// <summary>Primer apellido (paterno). Si la persona tiene un solo apellido, puede ir aquí o en el segundo.</summary>
    public string? PrimerApellido { get; init; }

    /// <summary>Segundo apellido (materno), si lo tiene.</summary>
    public string? SegundoApellido { get; init; }

    /// <summary>Fecha de nacimiento.</summary>
    public required DateOnly FechaDeNacimiento { get; init; }

    /// <summary>Sexo registrado. Se necesita para calcular la CURP.</summary>
    public Sexo? Sexo { get; init; }

    /// <summary>Entidad de nacimiento. Se necesita para calcular la CURP.</summary>
    public EntidadFederativa? Entidad { get; init; }
}
