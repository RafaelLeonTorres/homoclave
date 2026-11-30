namespace Homoclave;

/// <summary>Parte de una clave que se compara con los datos de la persona.</summary>
public enum ParteDeClave
{
    /// <summary>Las cuatro letras del nombre y los apellidos.</summary>
    Letras = 1,

    /// <summary>La fecha de nacimiento.</summary>
    FechaDeNacimiento = 2,

    /// <summary>El sexo (solo CURP).</summary>
    Sexo = 3,

    /// <summary>La entidad de nacimiento (solo CURP).</summary>
    Entidad = 4,

    /// <summary>Las consonantes internas (solo CURP).</summary>
    Consonantes = 5,

    /// <summary>El RFC es de una persona moral y se comparó con una persona física.</summary>
    TipoDePersona = 6,
}

/// <summary>Una parte de la clave que no coincide con los datos.</summary>
/// <param name="Parte">Qué parte es.</param>
/// <param name="Esperado">Lo que sale de los datos.</param>
/// <param name="Encontrado">Lo que dice la clave.</param>
public sealed record Diferencia(ParteDeClave Parte, string Esperado, string Encontrado);

/// <summary>Resultado de comparar una clave con los datos de una persona.</summary>
public sealed class Correspondencia
{
    internal Correspondencia(IReadOnlyList<Diferencia> diferencias, bool? homoclaveCoincide = null)
    {
        Diferencias = diferencias;
        HomoclaveCoincide = homoclaveCoincide;
    }

    /// <summary>Las partes que no coinciden.</summary>
    public IReadOnlyList<Diferencia> Diferencias { get; }

    /// <summary>Verdadero si todo lo que se puede deducir de los datos coincide.</summary>
    public bool Coincide => Diferencias.Count == 0;

    /// <summary>
    /// Solo para el RFC: si la homoclave es la que da el cálculo. No cuenta para <see cref="Coincide"/>, porque el SAT
    /// puede asignar otra para evitar duplicados.
    /// </summary>
    public bool? HomoclaveCoincide { get; }
}
