#:package QuestPDF@2026.9.2
#:property PublishAot=false
// Dibuja los banners del README (claro y oscuro) y el ícono del paquete NuGet, con las fuentes de docs/fuentes:
//   dotnet run docs/imagenes.cs
// QuestPDF (licencia Community) solo se usa aquí para convertir el SVG en PNG; la librería no depende de él.
using System.Runtime.CompilerServices;
using QuestPDF.Drawing;
using QuestPDF.Fluent;
using QuestPDF.Helpers;
using QuestPDF.Infrastructure;

var carpeta = Path.GetDirectoryName(EsteArchivo())!;
QuestPDF.Settings.License = LicenseType.Community;
QuestPDF.Settings.UseSystemFonts = false;
foreach (var fuente in Directory.GetFiles(Path.Combine(carpeta, "fuentes"), "*.ttf"))
{
    using var flujo = File.OpenRead(fuente);
    FontManager.RegisterFontFromStream(flujo);
}

foreach (var (nombre, tema) in new[]
{
    ("banner-claro", new Tema("#fbfbfd", "#1b1733", "#5d5875", "#512bd4", "#ffffff", "#e4e0ef", "#ede7ff")),
    ("banner-oscuro", new Tema("#14131f", "#ecebf6", "#aaa6c3", "#a794ff", "#1d1b2c", "#2e2c44", "#2a2450")),
})
{
    Dibujar(Banner(tema), 1200, 360, 108, nombre, tema.Fondo);
}

Dibujar(Icono(), 128, 128, 72, "icono", null);

void Dibujar(string svg, float ancho, float alto, int dpi, string nombre, string? fondo)
{
    Document.Create(documento => documento.Page(pagina =>
    {
        pagina.Size(ancho, alto);
        pagina.PageColor(fondo is null ? Colors.Transparent : Color.FromHex(fondo));
        pagina.Content().Svg(SvgImage.FromText(svg));
    })).GenerateImages(_ => Path.Combine(carpeta, $"{nombre}.png"), new ImageGenerationSettings { RasterDpi = dpi });
    Console.WriteLine($"{nombre}.png");
}

static string Icono() =>
    """
    <svg xmlns="http://www.w3.org/2000/svg" width="128" height="128" viewBox="0 0 128 128">
      <rect width="128" height="128" rx="28" fill="#512bd4"/>
      <rect x="20" y="32" width="88" height="60" rx="9" fill="#ffffff"/>
      <circle cx="41" cy="55" r="9" fill="#512bd4"/>
      <rect x="31" y="68" width="20" height="12" rx="6" fill="#512bd4"/>
      <rect x="60" y="48" width="36" height="6" rx="3" fill="#512bd4"/>
      <rect x="60" y="61" width="28" height="6" rx="3" fill="#c9bdf5"/>
      <rect x="60" y="74" width="20" height="6" rx="3" fill="#c9bdf5"/>
      <circle cx="96" cy="92" r="21" fill="#ffffff" stroke="#512bd4" stroke-width="6"/>
      <path d="M86 92 l7 7 l13 -14" fill="none" stroke="#512bd4" stroke-width="7" stroke-linecap="round" stroke-linejoin="round"/>
    </svg>
    """;

static string Banner(Tema t)
{
    var curp = Partes(
        t, 650, 70,
        [("RACW", "nombre", 96), ("050729", "nacimiento", 132), ("M", "sexo", 34), ("MC", "entidad", 54),
         ("SHN", "consonantes", 76), ("A", "siglo", 34), ("2", "dígito", 34)]);
    var rfc = Partes(
        t, 650, 210,
        [("GODE", "nombre", 96), ("561231", "nacimiento", 132), ("GR", "homoclave", 72), ("8", "dígito", 40)]);

    return $"""
        <svg xmlns="http://www.w3.org/2000/svg" width="1200" height="360" viewBox="0 0 1200 360">
          <rect width="1200" height="360" fill="{t.Fondo}"/>
          <rect x="72" y="96" width="84" height="84" rx="19" fill="{t.Acento}"/>
          <rect x="86" y="117" width="56" height="39" rx="6" fill="{t.Fondo}"/>
          <circle cx="100" cy="132" r="6" fill="{t.Acento}"/>
          <rect x="93" y="141" width="14" height="8" rx="4" fill="{t.Acento}"/>
          <rect x="112" y="127" width="22" height="4" rx="2" fill="{t.Acento}"/>
          <rect x="112" y="136" width="17" height="4" rx="2" fill="{t.Acento}"/>
          <circle cx="137" cy="158" r="14" fill="{t.Fondo}" stroke="{t.Acento}" stroke-width="4"/>
          <path d="M130 158 l5 5 l9 -10" fill="none" stroke="{t.Acento}" stroke-width="4.5" stroke-linecap="round" stroke-linejoin="round"/>
          <text x="180" y="163" font-family="Atkinson Hyperlegible Next" font-weight="800" font-size="76" fill="{t.Tinta}">Homoclave</text>
          <text x="72" y="236" font-family="Atkinson Hyperlegible Next" font-size="29" fill="{t.Tinta}">Valida la CURP y el RFC de México</text>
          <text x="72" y="278" font-family="Atkinson Hyperlegible Next" font-size="22" fill="{t.Segunda}">Librería NuGet · .NET 8 o posterior · sin dependencias</text>
          <text x="650" y="52" font-family="Atkinson Hyperlegible Next" font-weight="800" font-size="18" fill="{t.Segunda}">CURP</text>
          {curp}
          <text x="650" y="192" font-family="Atkinson Hyperlegible Next" font-weight="800" font-size="18" fill="{t.Segunda}">RFC</text>
          {rfc}
        </svg>
        """;
}

// Una fila de casillas: el pedazo de la clave arriba y lo que significa abajo.
static string Partes(Tema t, int x, int y, (string Texto, string Nombre, int Ancho)[] partes)
{
    var piezas = new List<string>();
    for (var i = 0; i < partes.Length; i++)
    {
        var (texto, nombre, ancho) = partes[i];
        var relleno = i % 2 == 0 ? t.Tenue : t.Hoja;
        var centro = x + ancho / 2;
        piezas.Add($"""<rect x="{x}" y="{y}" width="{ancho}" height="58" rx="9" fill="{relleno}" stroke="{t.Linea}" stroke-width="1.5"/>""");
        piezas.Add($"""<text x="{centro}" y="{y + 39}" text-anchor="middle" font-family="Atkinson Hyperlegible Next" font-weight="800" font-size="28" fill="{t.Tinta}">{texto}</text>""");
        piezas.Add($"""<text x="{centro}" y="{y + 78}" text-anchor="middle" font-family="Atkinson Hyperlegible Next" font-size="13" fill="{t.Segunda}">{nombre}</text>""");
        x += ancho + 6;
    }

    return string.Concat(piezas);
}

static string EsteArchivo([CallerFilePath] string ruta = "") => ruta;

internal sealed record Tema(string Fondo, string Tinta, string Segunda, string Acento, string Hoja, string Linea, string Tenue);
