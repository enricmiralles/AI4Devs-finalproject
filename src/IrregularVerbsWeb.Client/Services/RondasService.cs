using IrregularVerbs.DTO.Respuestas;
using IrregularVerbs.DTO.Rondas;
using IrregularVerbsWeb.Client.Services.Sincronizacion;
using Microsoft.AspNetCore.Components;
using Microsoft.Extensions.Localization;
using RecursosApp = IrregularVerbs.Idioma.Textos;

namespace IrregularVerbsWeb.Client.Services;

public sealed class RondasService : ApiServiceBase, IRondasService
{
    public RondasService(IHttpClientFactory httpClientFactory, IStringLocalizer<RecursosApp> localizer, NavigationManager navigation, ConexionSincronizacion conexionSincronizacion)
        : base(httpClientFactory, localizer, navigation, conexionSincronizacion)
    {
    }

    public Task<RespuestaApi<List<RondaResumenDTO>>> ListarAsync(int idCurso)
        => this.GetAsync<List<RondaResumenDTO>>($"cursos/{idCurso}/rondas");

    public Task<RespuestaApi<RondaDetalleDTO>> ObtenerAsync(int idRonda) => this.GetAsync<RondaDetalleDTO>($"rondas/{idRonda}");

    public Task<RespuestaApi<RondaTarjetasDTO>> ObtenerTarjetasAsync(int idRonda)
        => this.GetAsync<RondaTarjetasDTO>($"rondas/{idRonda}/tarjetas");

    public Task<RespuestaApi<int>> CrearAsync(int idCurso, CrearRondaRequest peticion)
        => this.PostAsync<int>($"cursos/{idCurso}/rondas", peticion);

    public Task<RespuestaApi<ResultadoRondaDTO>> GuardarAsync(int idRonda, GuardarRondaRequest peticion)
        => this.PutAsync<ResultadoRondaDTO>($"rondas/{idRonda}", peticion);

    public Task<RespuestaApi<ResultadoRondaDTO>> BorrarAsync(int idRonda, bool confirmado)
        => this.DeleteAsync<ResultadoRondaDTO>($"rondas/{idRonda}?confirmado={(confirmado ? "true" : "false")}");
}
