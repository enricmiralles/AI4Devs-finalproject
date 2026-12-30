using IrregularVerbs.DTO.Respuestas;
using IrregularVerbs.DTO.Verbos;
using IrregularVerbs.Shared;
using IrregularVerbsWeb.Client.Services.Sincronizacion;
using Microsoft.AspNetCore.Components;
using Microsoft.Extensions.Localization;
using RecursosApp = IrregularVerbs.Idioma.Textos;

namespace IrregularVerbsWeb.Client.Services;

/// <summary>El catálogo es un dato maestro: se pide una vez y se guarda en el servicio.</summary>
public sealed class VerbosService : ApiServiceBase, IVerbosService, IServicioConCache
{
    private Task<RespuestaApi<List<VerboDTO>>>? llamadaEnCurso;

    public VerbosService(IHttpClientFactory httpClientFactory, IStringLocalizer<RecursosApp> localizer, NavigationManager navigation, ConexionSincronizacion conexionSincronizacion)
        : base(httpClientFactory, localizer, navigation, conexionSincronizacion)
    {
    }

    /// <summary>La caché. Se persiste para que lo cargado en el prerender llegue a la instancia interactiva.</summary>
    [PersistentState]
    public List<VerboDTO>? Verbos { get; set; }

    public IReadOnlyCollection<EntidadSincronizada> EntidadesSincronizadas => [];

    public async Task<RespuestaApi<List<VerboDTO>>> ListarActivosAsync()
    {
        if (this.Verbos is not null)
        {
            return new RespuestaApi<List<VerboDTO>> { Success = true, Data = this.Verbos };
        }

        // Dos componentes que lo piden a la vez comparten la llamada. Un error no se guarda: se reintenta.
        this.llamadaEnCurso ??= this.GetAsync<List<VerboDTO>>("verbos");
        var resultado = await this.llamadaEnCurso;
        this.llamadaEnCurso = null;

        if (resultado.Success)
        {
            this.Verbos = resultado.Data;
        }

        return resultado;
    }

    public void LimpiarCache()
    {
        this.Verbos = null;
        this.llamadaEnCurso = null;
    }
}
