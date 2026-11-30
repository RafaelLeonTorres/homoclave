using Homoclave.Reglas;

namespace Homoclave.Tests;

public sealed class CatalogosTests
{
    [Fact]
    public void Hay_32_entidades_y_extranjero_con_claves_unicas()
    {
        var todas = EntidadesFederativas.Todas;

        Assert.Equal(33, todas.Count);
        Assert.Equal(Enum.GetValues<EntidadFederativa>().Order(), todas.Order());
        Assert.Equal(Enumerable.Range(1, 32), todas.Take(32).Select(e => (int)e));
        Assert.Equal(33, todas.Select(e => e.ObtenerCodigo()).Distinct().Count());
        Assert.All(todas, e => Assert.False(string.IsNullOrWhiteSpace(e.ObtenerNombre())));
    }

    [Fact]
    public void Cada_clave_de_entidad_regresa_a_su_entidad()
    {
        foreach (var entidad in EntidadesFederativas.Todas)
        {
            Assert.True(EntidadesFederativas.TryDesdeCodigo(entidad.ObtenerCodigo().ToLowerInvariant(), out var encontrada));
            Assert.Equal(entidad, encontrada);
        }

        Assert.False(EntidadesFederativas.TryDesdeCodigo("XX", out _));
        Assert.False(EntidadesFederativas.TryDesdeCodigo("", out _));
        Assert.Throws<ArgumentOutOfRangeException>(() => ((EntidadFederativa)0).ObtenerCodigo());
    }

    [Fact]
    public void Las_palabras_inconvenientes_son_de_cuatro_letras_con_vocal_en_la_segunda()
    {
        Assert.Equal(81, PalabrasInconvenientes.CatalogoDeCurp.Count);
        Assert.Equal(41, PalabrasInconvenientes.CatalogoDeRfc.Count);

        // La CURP cambia la segunda letra (una vocal) por X.
        Assert.All(PalabrasInconvenientes.CatalogoDeCurp, palabra =>
        {
            Assert.Equal(4, palabra.Length);
            Assert.Contains(palabra[1], "AEIOU");
        });
        Assert.All(PalabrasInconvenientes.CatalogoDeRfc, palabra => Assert.Equal(4, palabra.Length));
    }
}
