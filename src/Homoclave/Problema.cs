namespace Homoclave;

/// <summary>Qué tan grave es un problema encontrado en una clave.</summary>
public enum Gravedad
{
    /// <summary>La clave se acepta, pero algo no es lo esperado.</summary>
    Advertencia = 1,

    /// <summary>La clave no es válida.</summary>
    Error = 2,
}

/// <summary>Identificador estable de cada tipo de problema.</summary>
public enum CodigoDeProblema
{
    /// <summary>No se recibió ningún texto.</summary>
    Vacio = 1,

    /// <summary>El número de caracteres no es el de la clave.</summary>
    Longitud = 2,

    /// <summary>Un carácter no puede ir en esa posición.</summary>
    Formato = 3,

    /// <summary>La fecha no existe en el calendario.</summary>
    FechaInexistente = 4,

    /// <summary>La fecha de nacimiento es posterior a hoy.</summary>
    FechaFutura = 5,

    /// <summary>El sexo de la CURP no es H, M ni X.</summary>
    Sexo = 6,

    /// <summary>La clave de entidad federativa no está en el catálogo.</summary>
    Entidad = 7,

    /// <summary>El carácter 17 de la CURP está fuera de lo que prevé el instructivo.</summary>
    Diferenciador = 8,

    /// <summary>Las primeras letras forman una palabra inconveniente que la clave no debería tener.</summary>
    PalabraInconveniente = 9,

    /// <summary>El dígito verificador no corresponde al resto de la clave.</summary>
    DigitoVerificador = 10,

    /// <summary>Es un RFC genérico y las opciones no lo permiten.</summary>
    GenericoNoPermitido = 11,

    /// <summary>El RFC no es del tipo de persona que piden las opciones.</summary>
    TipoDePersona = 12,
}

/// <summary>Un problema encontrado al validar una clave.</summary>
/// <param name="Codigo">Qué pasó; sirve para tratarlo en código o traducir el mensaje.</param>
/// <param name="Gravedad">Si impide aceptar la clave.</param>
/// <param name="Mensaje">Explicación en español, lista para mostrarse.</param>
public sealed record Problema(CodigoDeProblema Codigo, Gravedad Gravedad, string Mensaje);
