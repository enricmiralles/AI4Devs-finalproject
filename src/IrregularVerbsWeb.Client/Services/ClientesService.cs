using IrregularVerbs.DTO.Clientes;
using IrregularVerbs.DTO.Respuestas;
using IrregularVerbs.Shared;
using Microsoft.AspNetCore.Components;
using Microsoft.Extensions.Localization;
using IrregularVerbsWeb.Client.Services.Sincronizacion;
using RecursosApp = IrregularVerbs.Idioma.Textos;

namespace IrregularVerbsWeb.Client.Services;

public sealed class ClientesService : ApiServiceBase, IClientesService
{
    // Llamada en curso: dos componentes que piden el listado a la vez comparten la misma llamada a la API.
    private Task<RespuestaApi<List<ClienteDTO>>>? listadoEnCurso;

    public ClientesService(IHttpClientFactory httpClientFactory, IStringLocalizer<RecursosApp> localizer, NavigationManager navigation, ConexionSincronizacion conexionSincronizacion)
        : base(httpClientFactory, localizer, navigation, conexionSincronizacion)
    {
    }

    /// <summary>
    /// Caché del listado. Es pública y lleva [PersistentState] para que <c>RegisterPersistentService</c> la pase del prerender a
    /// la instancia interactiva (circuito o WebAssembly): así la carga completa de una página solo llama una vez a la API.
    /// </summary>
    [PersistentState]
    public List<ClienteDTO>? Clientes { get; set; }

    /// <summary>
    /// El servidor avisa de las altas, modificaciones y bajas de clientes (ClienteCambiadoEvent), y la caché se vacía al
    /// recibir el aviso: así se ven los cambios de otras personas sin recargar.
    /// </summary>
    public IReadOnlyCollection<EntidadSincronizada> EntidadesSincronizadas { get; } = [EntidadSincronizada.Clientes];

    public Task<RespuestaApi<List<ClienteDTO>>> ListarAsync()
    {
        if (this.Clientes is not null)
        {
            return Task.FromResult(new RespuestaApi<List<ClienteDTO>> { Success = true, Data = this.Clientes });
        }

        return this.listadoEnCurso ??= this.CargarListadoAsync();
    }

    public Task<RespuestaApi<ClienteDTO>> ObtenerAsync(long id) => this.GetAsync<ClienteDTO>($"clientes/{id}");

    public async Task<RespuestaApi<ClienteDTO>> CrearAsync(GuardarClienteRequest datos)
        => this.LimpiarSiCorrecta(await this.PostAsync<ClienteDTO>("clientes", datos));

    public async Task<RespuestaApi<ClienteDTO>> ActualizarAsync(long id, GuardarClienteRequest datos)
        => this.LimpiarSiCorrecta(await this.PutAsync<ClienteDTO>($"clientes/{id}", datos));

    public async Task<RespuestaApi> EliminarAsync(long id) => this.LimpiarSiCorrecta(await this.DeleteAsync($"clientes/{id}"));

    public void LimpiarCache()
    {
        this.Clientes = null;
        this.listadoEnCurso = null;
    }

    private async Task<RespuestaApi<List<ClienteDTO>>> CargarListadoAsync()
    {
        try
        {
            var respuesta = await this.GetAsync<List<ClienteDTO>>("clientes");

            // Un error no se guarda en caché: la siguiente consulta lo vuelve a intentar.
            if (respuesta.Success)
            {
                this.Clientes = respuesta.Data;
            }

            return respuesta;
        }
        finally
        {
            this.listadoEnCurso = null;
        }
    }

    private TRespuesta LimpiarSiCorrecta<TRespuesta>(TRespuesta respuesta)
        where TRespuesta : RespuestaApi
    {
        if (respuesta.Success)
        {
            this.LimpiarCache();
        }

        return respuesta;
    }
}
