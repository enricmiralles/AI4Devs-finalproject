using IrregularVerbs.Application.Configuration;
using IrregularVerbs.Application.Interfaces;
using Microsoft.Extensions.Options;

namespace IrregularVerbs.Infrastructure
{
    public class FechaPlataforma(TimeProvider reloj, IOptions<PlataformaSettings> ajustes) : IFechaPlataforma
    {
        private readonly TimeZoneInfo zona = TimeZoneInfo.FindSystemTimeZoneById(ajustes.Value.ZonaHoraria);

        public DateOnly Hoy() => DateOnly.FromDateTime(TimeZoneInfo.ConvertTime(reloj.GetUtcNow(), this.zona).DateTime);
    }
}
