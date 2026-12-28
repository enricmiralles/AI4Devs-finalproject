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

    public Task<RespuestaApi<int>> CrearAsync(int idCurso, CrearRondaRequest peticion)
        => this.PostAsync<int>($"cursos/{idCurso}/rondas", peticion);
}
