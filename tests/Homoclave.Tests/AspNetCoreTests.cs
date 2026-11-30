using System.Net;
using System.Net.Http.Json;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Logging;

namespace Homoclave.Tests;

/// <summary>Una API mínima de verdad, para comprobar que ASP.NET Core usa los tipos sin código extra.</summary>
public sealed class AspNetCoreTests
{
    private sealed record Cliente(Rfc Rfc);

    [Fact]
    public async Task Enlaza_desde_la_ruta_la_consulta_y_el_cuerpo()
    {
        var constructor = WebApplication.CreateSlimBuilder();
        constructor.WebHost.UseUrls("http://127.0.0.1:0");
        constructor.Logging.ClearProviders();

        await using var app = constructor.Build();
        app.MapGet("/curp/{curp}", (Curp curp) => curp.Sexo.ToString());
        app.MapGet("/rfc", (Rfc rfc) => rfc.Tipo.ToString());
        app.MapPost("/clientes", (Cliente cliente) => cliente.Rfc.Valor);
        await app.StartAsync();

        using var http = new HttpClient { BaseAddress = new Uri(app.Urls.First()) };

        Assert.Equal("Mujer", await http.GetStringAsync("/curp/racw050729mmcshna2"));
        Assert.Equal("Moral", await http.GetStringAsync("/rfc?rfc=EKU9003173C9"));

        var alta = await http.PostAsJsonAsync("/clientes", new { rfc = "gode561231gr8" });
        Assert.Equal("GODE561231GR8", await alta.Content.ReadAsStringAsync());

        Assert.Equal(HttpStatusCode.BadRequest, (await http.GetAsync("/curp/no-es-una-curp")).StatusCode);
        Assert.Equal(HttpStatusCode.BadRequest, (await http.GetAsync("/rfc?rfc=XYZ")).StatusCode);
        Assert.Equal(HttpStatusCode.BadRequest, (await http.PostAsJsonAsync("/clientes", new { rfc = "XYZ" })).StatusCode);
    }
}
