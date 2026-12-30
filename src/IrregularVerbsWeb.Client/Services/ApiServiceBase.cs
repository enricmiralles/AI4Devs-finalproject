using System.Net;
using System.Net.Http.Json;
using IrregularVerbs.DTO.Errores;
using IrregularVerbs.DTO.Respuestas;
using IrregularVerbs.DTO.SignalR;
using IrregularVerbsWeb.Client.Services.Sincronizacion;
using Microsoft.AspNetCore.Components;
using Microsoft.Extensions.Localization;
using RecursosApp = IrregularVerbs.Idioma.Textos;

namespace IrregularVerbsWeb.Client.Services;

/// <summary>
/// Base común de los servicios del cliente (uno por controller de <c>/api/*</c>). Hace las llamadas con el
/// <see cref="HttpClient"/> con nombre <c>"ApiClient"</c> y devuelve a la página el envoltorio del contrato de la API
/// (<see cref="RespuestaApi"/> / <see cref="RespuestaApi{T}"/>), con <see cref="RespuestaApi.StatusCode"/> y
/// <see cref="RespuestaApi.Mensaje"/> (ya traducido) informados. El servidor devuelve la clave y traduce aquí el cliente;
/// solo el detalle que el servidor no puede expresar con una clave (<c>mensaje</c>, p. ej. los errores de Identity) llega
/// ya traducido, en el idioma de la cabecera <c>X-Idioma</c> (<see cref="IdiomaClienteHandler"/>). Si el servidor no envía
/// cuerpo (401, 403) o la llamada no llega, la respuesta se construye aquí. Si la pestaña o el circuito está conectado a la
/// sincronización de la caché, cada llamada lleva su identificador (<see cref="ContratoSincronizacionCache.CabeceraConexion"/>),
/// para que el servidor no le avise de sus propios cambios.
/// <list type="bullet">
/// <item>400: traduce <c>codigoError</c> con el recurso <c>Textos</c> y, si llega <c>mensaje</c>, lo añade como detalle; si la
/// clave no existe o viene vacía usa solo <c>mensaje</c>; si <c>accion</c> es <c>Recargar</c>, recarga la página.</item>
/// <item>401: lleva al inicio de sesión (<c>Mensaje</c> vacío).</item>
/// <item>403: mensaje de falta de permiso.</item>
/// <item>500 y otros: mensaje genérico con el <c>requestId</c>.</item>
/// </list>
/// </summary>
public abstract class ApiServiceBase
{
    private readonly IHttpClientFactory httpClientFactory;
    private readonly IStringLocalizer<RecursosApp> localizer;
    private readonly NavigationManager navigation;
    private readonly ConexionSincronizacion conexionSincronizacion;

    protected ApiServiceBase(
        IHttpClientFactory httpClientFactory,
        IStringLocalizer<RecursosApp> localizer,
        NavigationManager navigation,
        ConexionSincronizacion conexionSincronizacion)
    {
        this.httpClientFactory = httpClientFactory;
        this.localizer = localizer;
        this.navigation = navigation;
        this.conexionSincronizacion = conexionSincronizacion;
    }

    private HttpClient Client
    {
        get
        {
            HttpClient cliente = this.httpClientFactory.CreateClient("ApiClient");

            // La cabecera se pone aquí y no en un DelegatingHandler: los handlers se crean en su propio scope y en el host no
            // verían la ConexionSincronizacion del circuito.
            string? idConexion = this.conexionSincronizacion.Id;
            if (!string.IsNullOrEmpty(idConexion))
            {
                cliente.DefaultRequestHeaders.Add(ContratoSincronizacionCache.CabeceraConexion, idConexion);
            }

            return cliente;
        }
    }

    protected async Task<RespuestaApi<T>> GetAsync<T>(string url)
    {
        return await this.SendAsync<RespuestaApi<T>>(() => this.Client.GetAsync(url));
    }

    protected async Task<RespuestaApi<T>> PostAsync<T>(string url, object body)
    {
        return await this.SendAsync<RespuestaApi<T>>(() => this.Client.PostAsJsonAsync(url, body));
    }

    /// <summary>POST de una acción que no devuelve datos.</summary>
    protected async Task<RespuestaApi> PostAsync(string url)
    {
        return await this.SendAsync<RespuestaApi>(() => this.Client.PostAsync(url, content: null));
    }

    /// <summary>POST con cuerpo de una acción que no devuelve datos.</summary>
    protected async Task<RespuestaApi> PostAsync(string url, object body)
    {
        return await this.SendAsync<RespuestaApi>(() => this.Client.PostAsJsonAsync(url, body));
    }

    protected async Task<RespuestaApi<T>> PutAsync<T>(string url, object body)
    {
        return await this.SendAsync<RespuestaApi<T>>(() => this.Client.PutAsJsonAsync(url, body));
    }

    /// <summary>PUT con cuerpo de una acción que no devuelve datos.</summary>
    protected async Task<RespuestaApi> PutAsync(string url, object body)
    {
        return await this.SendAsync<RespuestaApi>(() => this.Client.PutAsJsonAsync(url, body));
    }

    protected async Task<RespuestaApi<T>> PostMultipartAsync<T>(string url, MultipartFormDataContent contenido)
    {
        return await this.SendAsync<RespuestaApi<T>>(() => this.Client.PostAsync(url, contenido));
    }

    protected async Task<RespuestaApi<T>> PutMultipartAsync<T>(string url, MultipartFormDataContent contenido)
    {
        return await this.SendAsync<RespuestaApi<T>>(() => this.Client.PutAsync(url, contenido));
    }

    protected async Task<RespuestaApi> DeleteAsync(string url)
    {
        return await this.SendAsync<RespuestaApi>(() => this.Client.DeleteAsync(url));
    }

    protected async Task<RespuestaApi<T>> DeleteAsync<T>(string url)
    {
        return await this.SendAsync<RespuestaApi<T>>(() => this.Client.DeleteAsync(url));
    }

    private async Task<TRespuesta> SendAsync<TRespuesta>(Func<Task<HttpResponseMessage>> llamada)
        where TRespuesta : RespuestaApi, new()
    {
        try
        {
            using HttpResponseMessage respuesta = await llamada();

            TRespuesta resultado = await this.LeerCuerpoAsync<TRespuesta>(respuesta)
                ?? new TRespuesta { Success = respuesta.IsSuccessStatusCode };

            resultado.StatusCode = respuesta.StatusCode;

            if (!respuesta.IsSuccessStatusCode)
            {
                resultado.Success = false;
                resultado.Mensaje = this.MensajeDeError(resultado, respuesta.StatusCode);
            }

            return resultado;
        }
        catch (HttpRequestException)
        {
            return new TRespuesta
            {
                Success = false,
                StatusCode = null,
                Error = new RespuestaError(),
                Mensaje = this.localizer[nameof(IrregularVerbs.Idioma.Recursos.Textos.ErrorInesperado), "-"].Value,
            };
        }
    }

    /// <summary>Lee el envoltorio del cuerpo; <c>null</c> si no hay cuerpo o no es JSON (401, 403, error del proxy...).</summary>
    private async Task<TRespuesta?> LeerCuerpoAsync<TRespuesta>(HttpResponseMessage respuesta)
        where TRespuesta : RespuestaApi
    {
        try
        {
            return await respuesta.Content.ReadFromJsonAsync<TRespuesta>();
        }
        catch (Exception)
        {
            // Cuerpo ausente o que no es JSON: la respuesta se construye sin él.
            return null;
        }
    }

    /// <summary>Convierte una respuesta no correcta en el mensaje traducido que mostrará la página.</summary>
    private string MensajeDeError(RespuestaApi respuesta, HttpStatusCode estado)
    {
        switch (estado)
        {
            case HttpStatusCode.Unauthorized:
                this.navigation.NavigateTo($"Account/Login?returnUrl={Uri.EscapeDataString(this.navigation.Uri)}", forceLoad: true);

                return string.Empty;

            case HttpStatusCode.Forbidden:
                return this.localizer[nameof(IrregularVerbs.Idioma.Recursos.Textos.ErrorSinPermiso)].Value;

            case HttpStatusCode.BadRequest:
                return this.TraducirPeticionInvalida(respuesta.Error as RespuestaPeticionInvalida);

            default:
                string identificador = string.IsNullOrWhiteSpace(respuesta.RequestId) ? "-" : respuesta.RequestId;

                return this.localizer[nameof(IrregularVerbs.Idioma.Recursos.Textos.ErrorInesperado), identificador].Value;
        }
    }

    private string TraducirPeticionInvalida(RespuestaPeticionInvalida? error)
    {
        if (error == null)
        {
            return this.localizer[nameof(IrregularVerbs.Idioma.Recursos.Textos.ErrorPeticionInvalida)].Value;
        }

        if (error.Accion == RespuestaPeticionInvalidaAccion.Recargar)
        {
            this.navigation.Refresh(forceReload: true);
        }

        if (!string.IsNullOrWhiteSpace(error.CodigoError))
        {
            LocalizedString traducido = this.localizer[error.CodigoError];

            if (!traducido.ResourceNotFound)
            {
                // El detalle (p. ej. los errores de Identity) ya llega traducido al idioma de la cabecera X-Idioma.
                return string.IsNullOrWhiteSpace(error.Mensaje) ? traducido.Value : $"{traducido.Value} {error.Mensaje}";
            }
        }

        return !string.IsNullOrWhiteSpace(error.Mensaje) ? error.Mensaje : this.localizer[nameof(IrregularVerbs.Idioma.Recursos.Textos.ErrorPeticionInvalida)].Value;
    }
}
