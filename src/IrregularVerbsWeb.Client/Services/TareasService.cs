using IrregularVerbs.DTO.Respuestas;
using IrregularVerbs.DTO.Tareas;
using Microsoft.AspNetCore.Components;
using Microsoft.Extensions.Localization;
using IrregularVerbsWeb.Client.Services.Sincronizacion;
using RecursosApp = IrregularVerbs.Idioma.Textos;

namespace IrregularVerbsWeb.Client.Services;

public sealed class TareasService : ApiServiceBase, ITareasService
{
    private readonly IClientesService clientesService;

    public TareasService(
        IHttpClientFactory httpClientFactory,
        IStringLocalizer<RecursosApp> localizer,
        NavigationManager navigation,
        ConexionSincronizacion conexionSincronizacion,
        IClientesService clientesService)
        : base(httpClientFactory, localizer, navigation, conexionSincronizacion)
    {
        this.clientesService = clientesService;
    }

    public Task<RespuestaApi<List<TareaDTO>>> ListarAsync() => this.GetAsync<List<TareaDTO>>("tareas");

    public Task<RespuestaApi<TareaDTO>> ObtenerAsync(long id) => this.GetAsync<TareaDTO>($"tareas/{id}");

    public async Task<RespuestaApi<TareaDTO>> CrearAsync(GuardarTareaRequest datos)
    {
        var respuesta = await this.PostAsync<TareaDTO>("tareas", datos);

        // Crear una tarea puede activar su cliente (TareaCreadaEvent): el listado de clientes en caché queda desactualizado.
        if (respuesta.Success)
        {
            this.clientesService.LimpiarCache();
        }

        return respuesta;
    }

    public Task<RespuestaApi<TareaDTO>> ActualizarAsync(long id, GuardarTareaRequest datos)
        => this.PutAsync<TareaDTO>($"tareas/{id}", datos);

    public Task<RespuestaApi> EliminarAsync(long id) => this.DeleteAsync($"tareas/{id}");
}
