using System.ComponentModel.DataAnnotations;

namespace Homoclave.Anotaciones;

/// <summary>
/// Valida con <c>DataAnnotations</c> que un texto sea una CURP. Los valores vacíos pasan: para exigir el dato, agrega
/// <see cref="RequiredAttribute"/>.
/// </summary>
[AttributeUsage(AttributeTargets.Property | AttributeTargets.Field | AttributeTargets.Parameter)]
public sealed class CurpAttribute : ValidationAttribute
{
    /// <summary>Crea el atributo con el mensaje por omisión.</summary>
    public CurpAttribute()
        : base("El campo {0} no es una CURP válida.")
    {
    }

    /// <inheritdoc />
    protected override ValidationResult? IsValid(object? value, ValidationContext validationContext)
    {
        if (value is null or "" or Curp)
        {
            return ValidationResult.Success;
        }

        var resultado = value is string texto ? Curp.Validar(texto) : null;
        if (resultado is { EsValido: true })
        {
            return ValidationResult.Success;
        }

        return Mensajes.Fallo(this, validationContext, resultado?.Errores.First().Mensaje);
    }
}
