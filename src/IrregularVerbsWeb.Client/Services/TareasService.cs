using IrregularVerbs.DTO.Respuestas;
using IrregularVerbs.DTO.Tareas;
using Microsoft.AspNetCore.Components;
using Microsoft.Extensions.Localization;
using RecursosApp = IrregularVerbs.Idioma.Textos;

namespace IrregularVerbsWeb.Client.Services;

public sealed class TareasService : ApiServiceBase, ITareasService
{
    public TareasService(IHttpClientFactory httpClientFactory, IStringLocalizer<RecursosApp> localizer, NavigationManager navigation)
        : base(httpClientFactory, localizer, navigation)
    {
    }

    public Task<RespuestaApi<List<TareaDTO>>> ListarAsync() => this.GetAsync<List<TareaDTO>>("tareas");

    public Task<RespuestaApi<TareaDTO>> ObtenerAsync(long id) => this.GetAsync<TareaDTO>($"tareas/{id}");

    public Task<RespuestaApi<TareaDTO>> CrearAsync(GuardarTareaRequest datos) => this.PostAsync<TareaDTO>("tareas", datos);

    public Task<RespuestaApi<TareaDTO>> ActualizarAsync(long id, GuardarTareaRequest datos)
        => this.PutAsync<TareaDTO>($"tareas/{id}", datos);

    public Task<RespuestaApi> EliminarAsync(long id) => this.DeleteAsync($"tareas/{id}");
}
