using System.ComponentModel.DataAnnotations;

namespace Homoclave.Anotaciones;

internal static class Mensajes
{
    /// <summary>
    /// Con el mensaje por omisión se añade el motivo; si quien usa el atributo puso su propio mensaje, se respeta.
    /// </summary>
    internal static ValidationResult Fallo(ValidationAttribute atributo, ValidationContext? contexto, string? motivo)
    {
        var mensaje = atributo.FormatErrorMessage(contexto?.DisplayName ?? "valor");
        var esPropio = atributo.ErrorMessage is not null || atributo.ErrorMessageResourceName is not null;
        if (!esPropio && motivo is not null)
        {
            mensaje = $"{mensaje} {motivo}";
        }

        return new ValidationResult(mensaje, contexto?.MemberName is { } miembro ? [miembro] : null);
    }
}
