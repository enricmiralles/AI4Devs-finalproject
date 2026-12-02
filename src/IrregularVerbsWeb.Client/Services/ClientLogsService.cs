using IrregularVerbs.DTO.MensajeLog;
using IrregularVerbs.DTO.Respuestas;
using Microsoft.AspNetCore.Components;
using Microsoft.Extensions.Localization;
using IrregularVerbsWeb.Client.Services.Sincronizacion;
using RecursosApp = IrregularVerbs.Idioma.Textos;

namespace IrregularVerbsWeb.Client.Services;

public sealed class ClientLogsService : ApiServiceBase, IClientLogsService
{
    public ClientLogsService(IHttpClientFactory httpClientFactory, IStringLocalizer<RecursosApp> localizer, NavigationManager navigation, ConexionSincronizacion conexionSincronizacion)
        : base(httpClientFactory, localizer, navigation, conexionSincronizacion)
    {
    }

    public Task<RespuestaApi> RegistrarErrorAsync(ErrorClienteDTO error) => this.PostAsync("logs-cliente/errores", error);

    public Task<RespuestaApi> RegistrarNavegacionAsync(NavegacionClienteDTO navegacion) => this.PostAsync("logs-cliente/navegaciones", navegacion);
}
