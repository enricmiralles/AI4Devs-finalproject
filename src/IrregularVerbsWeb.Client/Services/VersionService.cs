using IrregularVerbs.DTO.Respuestas;
using IrregularVerbs.DTO.Version;
using Microsoft.AspNetCore.Components;
using Microsoft.Extensions.Localization;
using RecursosApp = IrregularVerbs.Idioma.Textos;

namespace IrregularVerbsWeb.Client.Services;

public sealed class VersionService : ApiServiceBase, IVersionService
{
    public VersionService(IHttpClientFactory httpClientFactory, IStringLocalizer<RecursosApp> localizer, NavigationManager navigation)
        : base(httpClientFactory, localizer, navigation)
    {
    }

    public Task<RespuestaApi<VersionClienteDTO>> ObtenerAsync() => this.GetAsync<VersionClienteDTO>("version");
}
