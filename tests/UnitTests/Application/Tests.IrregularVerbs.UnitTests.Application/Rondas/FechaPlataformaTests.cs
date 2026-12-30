using IrregularVerbs.Application.Configuration;
using IrregularVerbs.Infrastructure;
using Microsoft.Extensions.Options;

namespace Tests.IrregularVerbs.UnitTests.Application.Rondas
{
    public class FechaPlataformaTests
    {
        [Theory]
        // Invierno (UTC+1) y verano (UTC+2): el día cambia a las 23:00 y a las 22:00 UTC.
        [InlineData("2026-12-28T22:59:00Z", "2026-12-28")]
        [InlineData("2026-12-28T23:00:00Z", "2026-12-29")]
        [InlineData("2026-07-10T21:59:00Z", "2026-07-10")]
        [InlineData("2026-07-10T22:00:00Z", "2026-07-11")]
        public void Hoy_es_el_dia_en_la_zona_de_la_plataforma(string utc, string esperado)
        {
            var reloj = Substitute.For<TimeProvider>();
            reloj.GetUtcNow().Returns(DateTimeOffset.Parse(utc));

            var fecha = new FechaPlataforma(reloj, Options.Create(new PlataformaSettings()));

            Assert.Equal(DateOnly.Parse(esperado), fecha.Hoy());
        }
    }
}
