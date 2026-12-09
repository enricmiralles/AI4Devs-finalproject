using System.Globalization;
using IrregularVerbs.Idioma;
using IrregularVerbsWeb.Client.Autorizacion;
using IrregularVerbsWeb.Client.Services;
using IrregularVerbsWeb.Client.Services.Sincronizacion;
using Microsoft.AspNetCore.Components.WebAssembly.Hosting;
using Microsoft.Extensions.Localization;
using Microsoft.JSInterop;
using RecursosApp = IrregularVerbs.Idioma.Textos;

var builder = WebAssemblyHostBuilder.CreateDefault(args);

// Textos de la plataforma (Idioma/Recursos/Textos.resx y .ca.resx).
builder.Services.AddLocalization(options => options.ResourcesPath = "Recursos");
builder.Services.AddSingleton<IStringLocalizer<RecursosApp>, StringLocalizer<RecursosApp>>();
// Mensajes de validación de los DTO (DataAnnotations), también inyectable.
builder.Services.AddSingleton<IStringLocalizer<Errores>, StringLocalizer<Errores>>();

builder.Services.AddAuthorizationCore(options => options.AddPoliticasPlataforma());
builder.Services.AddCascadingAuthenticationState();
builder.Services.AddAuthenticationStateDeserialization();

// Same-origin fetch calls from the browser automatically carry the Identity.Application
// cookie, so no cookie-forwarding handler is needed here (contrast with the Server project's
// registration of the same "ApiClient" name).
// El VersionClienteHandler añade la versión del cliente a cada llamada (el "ApiClient" del host no lo lleva: lo que se
// ejecuta en el servidor es siempre el desplegado).
// El IdiomaClienteHandler añade el idioma de la persona (X-Idioma), con el que responde la API.
builder.Services.AddTransient<VersionClienteHandler>();
builder.Services.AddTransient<IdiomaClienteHandler>();
builder.Services.AddHttpClient("ApiClient", client => client.BaseAddress = new Uri($"{builder.HostEnvironment.BaseAddress}api/"))
    .AddHttpMessageHandler<VersionClienteHandler>()
    .AddHttpMessageHandler<IdiomaClienteHandler>();
// Servicios del cliente: el mismo registro que en el host, salvo los servicios con caché, que aquí son singleton (ver
// RegistroServiciosCliente).
builder.Services.AddServiciosCliente(webAssembly: true);
// Avisos de cambio del servidor por SignalR, que invalidan la caché de los servicios (ADR-T-0002). Singleton: uno por pestaña.
builder.Services.AddSingleton<IReceptorCambiosEntidades, ReceptorCambiosEntidadesSignalR>();

var host = builder.Build();

// Misma cultura que el prerender: la que el servidor declaró en <html lang> (ver wwwroot/cultura.js). Se fija antes de
// RunAsync, que es cuando se cargan los ensamblados de recursos de esa cultura.
var js = host.Services.GetRequiredService<IJSRuntime>();
string culturaDeLaPagina = await js.InvokeAsync<string>("culturaDeLaPagina");
string nombreCultura = CulturasPlataforma.Soportadas.Contains(culturaDeLaPagina) ? culturaDeLaPagina : CulturasPlataforma.PorDefecto;
var cultura = CultureInfo.GetCultureInfo(nombreCultura);
CultureInfo.DefaultThreadCurrentCulture = cultura;
CultureInfo.DefaultThreadCurrentUICulture = cultura;

await host.RunAsync();
