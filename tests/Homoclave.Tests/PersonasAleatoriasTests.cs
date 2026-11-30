namespace Homoclave.Tests;

/// <summary>
/// Miles de personas inventadas (con semilla fija): todo lo que la librería calcula debe poder validarse y corresponder
/// a quien lo originó.
/// </summary>
public sealed class PersonasAleatoriasTests
{
    private static readonly string[] Nombres =
    [
        "María", "José", "Ma.", "J.", "Guadalupe", "Juan", "Ana", "Sofía", "Óscar", "Ximena", "Iñaki", "Zoë", "Ángel",
        "María de los Ángeles", "José de Jesús", "Luis Alberto", "Ñusta",
    ];

    private static readonly string[] Apellidos =
    [
        "Pérez", "López", "García", "Núñez", "Ñúñez", "Ibarra", "de la Garza", "del Río", "Mc Gregor", "Von Braun",
        "Ng", "Ye", "O'Farrill", "Güemes", "Pérez-Gómez", "Domínguez", "Cruz", "Ávila", "Íñiguez", "Y",
        "Ochoa", "Cabrera", "Villanueva", "Soto",
    ];

    private static readonly EntidadFederativa[] Entidades = [.. EntidadesFederativas.Todas];

    [Fact]
    public void Lo_calculado_se_valida_y_corresponde()
    {
        var azar = new Random(20261130);

        for (var i = 0; i < 3_000; i++)
        {
            var datos = Inventar(azar);

            var prefijo = Curp.CalcularPrefijo(datos);
            var primeros17 = prefijo + (datos.FechaDeNacimiento.Year < 2000 ? '0' : 'A');
            var curp = Curp.Validar(CurpTests.ConDigito(primeros17));

            Assert.True(curp.EsValido, $"{datos}: {primeros17}: {string.Join(" ", curp.Problemas.Select(p => p.Mensaje))}");
            Assert.True(curp.Clave.Comparar(datos).Coincide, $"{datos}: {curp.Clave}");
            Assert.Equal(datos.FechaDeNacimiento, curp.Clave.FechaDeNacimiento);
            Assert.Equal(datos.Entidad, curp.Clave.Entidad);

            var rfc = Rfc.Calcular(datos);
            var revisado = Rfc.Validar(rfc.Valor, new OpcionesDeRfc { ExigirDigitoVerificador = true });

            Assert.True(revisado.EsValido, $"{datos}: {rfc}");
            Assert.Empty(revisado.Problemas);
            var correspondencia = rfc.Comparar(datos);
            Assert.True(correspondencia.Coincide, $"{datos}: {rfc}");
            Assert.True(correspondencia.HomoclaveCoincide);
        }
    }

    private static DatosDePersona Inventar(Random azar)
    {
        var inicio = new DateOnly(1920, 1, 1);
        var dias = new DateOnly(2026, 1, 1).DayNumber - inicio.DayNumber;

        // De vez en cuando falta uno de los apellidos.
        var primero = Elegir(azar, Apellidos);
        var segundo = azar.Next(10) == 0 ? null : Elegir(azar, Apellidos);

        return new DatosDePersona
        {
            Nombres = azar.Next(4) == 0 ? $"{Elegir(azar, Nombres)} {Elegir(azar, Nombres)}" : Elegir(azar, Nombres),
            PrimerApellido = segundo is not null && azar.Next(20) == 0 ? null : primero,
            SegundoApellido = segundo,
            FechaDeNacimiento = inicio.AddDays(azar.Next(dias)),
            Sexo = (Sexo)(azar.Next(3) + 1),
            Entidad = Entidades[azar.Next(Entidades.Length)],
        };
    }

    private static string Elegir(Random azar, string[] opciones) => opciones[azar.Next(opciones.Length)];
}
