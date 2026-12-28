using IrregularVerbs.DTO.Respuestas;
using IrregularVerbs.DTO.Cursos;
using Microsoft.AspNetCore.Components;
using Microsoft.Extensions.Localization;
using IrregularVerbsWeb.Client.Services.Sincronizacion;
using RecursosApp = IrregularVerbs.Idioma.Textos;

namespace IrregularVerbsWeb.Client.Services;

public sealed class CursosService : ApiServiceBase, ICursosService
{
    public CursosService(IHttpClientFactory httpClientFactory, IStringLocalizer<RecursosApp> localizer, NavigationManager navigation, ConexionSincronizacion conexionSincronizacion)
        : base(httpClientFactory, localizer, navigation, conexionSincronizacion)
    {
    }

    public Task<RespuestaApi<MisCursosDTO>> ListarMiosAsync() => this.GetAsync<MisCursosDTO>("cursos/mios");

    public Task<RespuestaApi<CursoDetalleDTO>> ObtenerAsync(int idCurso) => this.GetAsync<CursoDetalleDTO>($"cursos/{idCurso}");
}
