using IrregularVerbs.DTO.Respuestas;
using IrregularVerbs.DTO.Usuarios;
using Microsoft.AspNetCore.Components;
using Microsoft.Extensions.Localization;
using RecursosApp = IrregularVerbs.Idioma.Textos;

namespace IrregularVerbsWeb.Client.Services;

public sealed class MiCuentaService : ApiServiceBase, IMiCuentaService
{
    public MiCuentaService(IHttpClientFactory httpClientFactory, IStringLocalizer<RecursosApp> localizer, NavigationManager navigation)
        : base(httpClientFactory, localizer, navigation)
    {
    }

    public Task<RespuestaApi<MiCuentaDTO>> ObtenerAsync() => this.GetAsync<MiCuentaDTO>("mi-cuenta");
}
