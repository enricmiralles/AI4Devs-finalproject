using IrregularVerbs.DTO.Clientes;
using IrregularVerbs.DTO.Respuestas;
using Microsoft.AspNetCore.Components;
using Microsoft.Extensions.Localization;
using RecursosApp = IrregularVerbs.Idioma.Textos;

namespace IrregularVerbsWeb.Client.Services;

public sealed class ClientesService : ApiServiceBase, IClientesService
{
    public ClientesService(IHttpClientFactory httpClientFactory, IStringLocalizer<RecursosApp> localizer, NavigationManager navigation)
        : base(httpClientFactory, localizer, navigation)
    {
    }

    public Task<RespuestaApi<List<ClienteDTO>>> ListarAsync() => this.GetAsync<List<ClienteDTO>>("clientes");

    public Task<RespuestaApi<ClienteDTO>> ObtenerAsync(long id) => this.GetAsync<ClienteDTO>($"clientes/{id}");

    public Task<RespuestaApi<ClienteDTO>> CrearAsync(GuardarClienteRequest datos) => this.PostAsync<ClienteDTO>("clientes", datos);

    public Task<RespuestaApi<ClienteDTO>> ActualizarAsync(long id, GuardarClienteRequest datos)
        => this.PutAsync<ClienteDTO>($"clientes/{id}", datos);

    public Task<RespuestaApi> EliminarAsync(long id) => this.DeleteAsync($"clientes/{id}");
}
