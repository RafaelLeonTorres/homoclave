using System.Collections.ObjectModel;

namespace Homoclave;

/// <summary>Entidad de nacimiento que registra la CURP. Los valores del 1 al 32 son las claves de INEGI.</summary>
public enum EntidadFederativa
{
    /// <summary>Aguascalientes (AS).</summary>
    Aguascalientes = 1,

    /// <summary>Baja California (BC).</summary>
    BajaCalifornia = 2,

    /// <summary>Baja California Sur (BS).</summary>
    BajaCaliforniaSur = 3,

    /// <summary>Campeche (CC).</summary>
    Campeche = 4,

    /// <summary>Coahuila (CL).</summary>
    Coahuila = 5,

    /// <summary>Colima (CM).</summary>
    Colima = 6,

    /// <summary>Chiapas (CS).</summary>
    Chiapas = 7,

    /// <summary>Chihuahua (CH).</summary>
    Chihuahua = 8,

    /// <summary>Ciudad de México (DF; la CURP conserva la clave del Distrito Federal).</summary>
    CiudadDeMexico = 9,

    /// <summary>Durango (DG).</summary>
    Durango = 10,

    /// <summary>Guanajuato (GT).</summary>
    Guanajuato = 11,

    /// <summary>Guerrero (GR).</summary>
    Guerrero = 12,

    /// <summary>Hidalgo (HG).</summary>
    Hidalgo = 13,

    /// <summary>Jalisco (JC).</summary>
    Jalisco = 14,

    /// <summary>Estado de México (MC).</summary>
    EstadoDeMexico = 15,

    /// <summary>Michoacán (MN).</summary>
    Michoacan = 16,

    /// <summary>Morelos (MS).</summary>
    Morelos = 17,

    /// <summary>Nayarit (NT).</summary>
    Nayarit = 18,

    /// <summary>Nuevo León (NL).</summary>
    NuevoLeon = 19,

    /// <summary>Oaxaca (OC).</summary>
    Oaxaca = 20,

    /// <summary>Puebla (PL).</summary>
    Puebla = 21,

    /// <summary>Querétaro (QT).</summary>
    Queretaro = 22,

    /// <summary>Quintana Roo (QR).</summary>
    QuintanaRoo = 23,

    /// <summary>San Luis Potosí (SP).</summary>
    SanLuisPotosi = 24,

    /// <summary>Sinaloa (SL).</summary>
    Sinaloa = 25,

    /// <summary>Sonora (SR).</summary>
    Sonora = 26,

    /// <summary>Tabasco (TC).</summary>
    Tabasco = 27,

    /// <summary>Tamaulipas (TS).</summary>
    Tamaulipas = 28,

    /// <summary>Tlaxcala (TL).</summary>
    Tlaxcala = 29,

    /// <summary>Veracruz (VZ).</summary>
    Veracruz = 30,

    /// <summary>Yucatán (YN).</summary>
    Yucatan = 31,

    /// <summary>Zacatecas (ZS).</summary>
    Zacatecas = 32,

    /// <summary>Nacido en el extranjero (NE). INEGI no tiene una sola clave para este caso, así que vale 99.</summary>
    NacidoEnElExtranjero = 99,
}

/// <summary>Claves de dos letras y nombres de las entidades.</summary>
public static class EntidadesFederativas
{
    private static readonly (EntidadFederativa Entidad, string Codigo, string Nombre)[] Catalogo =
    [
        (EntidadFederativa.Aguascalientes, "AS", "Aguascalientes"),
        (EntidadFederativa.BajaCalifornia, "BC", "Baja California"),
        (EntidadFederativa.BajaCaliforniaSur, "BS", "Baja California Sur"),
        (EntidadFederativa.Campeche, "CC", "Campeche"),
        (EntidadFederativa.Coahuila, "CL", "Coahuila"),
        (EntidadFederativa.Colima, "CM", "Colima"),
        (EntidadFederativa.Chiapas, "CS", "Chiapas"),
        (EntidadFederativa.Chihuahua, "CH", "Chihuahua"),
        (EntidadFederativa.CiudadDeMexico, "DF", "Ciudad de México"),
        (EntidadFederativa.Durango, "DG", "Durango"),
        (EntidadFederativa.Guanajuato, "GT", "Guanajuato"),
        (EntidadFederativa.Guerrero, "GR", "Guerrero"),
        (EntidadFederativa.Hidalgo, "HG", "Hidalgo"),
        (EntidadFederativa.Jalisco, "JC", "Jalisco"),
        (EntidadFederativa.EstadoDeMexico, "MC", "Estado de México"),
        (EntidadFederativa.Michoacan, "MN", "Michoacán"),
        (EntidadFederativa.Morelos, "MS", "Morelos"),
        (EntidadFederativa.Nayarit, "NT", "Nayarit"),
        (EntidadFederativa.NuevoLeon, "NL", "Nuevo León"),
        (EntidadFederativa.Oaxaca, "OC", "Oaxaca"),
        (EntidadFederativa.Puebla, "PL", "Puebla"),
        (EntidadFederativa.Queretaro, "QT", "Querétaro"),
        (EntidadFederativa.QuintanaRoo, "QR", "Quintana Roo"),
        (EntidadFederativa.SanLuisPotosi, "SP", "San Luis Potosí"),
        (EntidadFederativa.Sinaloa, "SL", "Sinaloa"),
        (EntidadFederativa.Sonora, "SR", "Sonora"),
        (EntidadFederativa.Tabasco, "TC", "Tabasco"),
        (EntidadFederativa.Tamaulipas, "TS", "Tamaulipas"),
        (EntidadFederativa.Tlaxcala, "TL", "Tlaxcala"),
        (EntidadFederativa.Veracruz, "VZ", "Veracruz"),
        (EntidadFederativa.Yucatan, "YN", "Yucatán"),
        (EntidadFederativa.Zacatecas, "ZS", "Zacatecas"),
        (EntidadFederativa.NacidoEnElExtranjero, "NE", "Nacido en el extranjero"),
    ];

    /// <summary>Las 32 entidades, en el orden de INEGI, y al final "nacido en el extranjero".</summary>
    public static ReadOnlyCollection<EntidadFederativa> Todas { get; } =
        Array.AsReadOnly(Array.ConvertAll(Catalogo, fila => fila.Entidad));

    /// <summary>Clave de dos letras que usa la CURP, por ejemplo <c>DF</c> o <c>NL</c>.</summary>
    /// <exception cref="ArgumentOutOfRangeException">El valor no es una entidad del catálogo.</exception>
    public static string ObtenerCodigo(this EntidadFederativa entidad) => Buscar(entidad).Codigo;

    /// <summary>Nombre de la entidad, por ejemplo <c>Nuevo León</c>.</summary>
    /// <exception cref="ArgumentOutOfRangeException">El valor no es una entidad del catálogo.</exception>
    public static string ObtenerNombre(this EntidadFederativa entidad) => Buscar(entidad).Nombre;

    /// <summary>Busca la entidad por su clave de dos letras (sin distinguir mayúsculas).</summary>
    public static bool TryDesdeCodigo(ReadOnlySpan<char> codigo, out EntidadFederativa entidad)
    {
        foreach (var fila in Catalogo)
        {
            if (codigo.Equals(fila.Codigo, StringComparison.OrdinalIgnoreCase))
            {
                entidad = fila.Entidad;
                return true;
            }
        }

        entidad = default;
        return false;
    }

    private static (EntidadFederativa Entidad, string Codigo, string Nombre) Buscar(EntidadFederativa entidad)
    {
        foreach (var fila in Catalogo)
        {
            if (fila.Entidad == entidad)
            {
                return fila;
            }
        }

        throw new ArgumentOutOfRangeException(nameof(entidad), entidad, "No es una entidad del catálogo.");
    }
}
