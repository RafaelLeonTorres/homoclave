using System.ComponentModel.DataAnnotations;

namespace Homoclave.Anotaciones;

/// <summary>
/// Valida con <c>DataAnnotations</c> que un texto sea un RFC. Los valores vacíos pasan: para exigir el dato, agrega
/// <see cref="RequiredAttribute"/>.
/// </summary>
/// <example><c>[Rfc(SoloTipo = TipoDePersona.Moral, PermitirGenericos = false)]</c></example>
[AttributeUsage(AttributeTargets.Property | AttributeTargets.Field | AttributeTargets.Parameter)]
public sealed class RfcAttribute : ValidationAttribute
{
    /// <summary>Crea el atributo con el mensaje por omisión.</summary>
    public RfcAttribute()
        : base("El campo {0} no es un RFC válido.")
    {
    }

    /// <summary>Igual que <see cref="OpcionesDeRfc.PermitirGenericos"/>.</summary>
    public bool PermitirGenericos { get; set; } = true;

    /// <summary>Igual que <see cref="OpcionesDeRfc.ExigirDigitoVerificador"/>.</summary>
    public bool ExigirDigitoVerificador { get; set; }

    /// <summary>Si se pide un tipo de persona; sin asignar, se aceptan los dos.</summary>
    public TipoDePersona SoloTipo { get; set; }

    /// <inheritdoc />
    protected override ValidationResult? IsValid(object? value, ValidationContext validationContext)
    {
        if (value is null or "")
        {
            return ValidationResult.Success;
        }

        var opciones = new OpcionesDeRfc
        {
            PermitirGenericos = PermitirGenericos,
            ExigirDigitoVerificador = ExigirDigitoVerificador,
            SoloTipo = SoloTipo == default ? null : SoloTipo,
        };

        // Un Rfc ya construido también debe cumplir lo que pide el atributo.
        var texto = value as string ?? (value as Rfc)?.Valor;
        var resultado = texto is null ? null : Rfc.Validar(texto, opciones);
        if (resultado is { EsValido: true })
        {
            return ValidationResult.Success;
        }

        return Mensajes.Fallo(this, validationContext, resultado?.Errores.First().Mensaje);
    }
}
