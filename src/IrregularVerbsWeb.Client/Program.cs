using System.Globalization;
using IrregularVerbs.Idioma;
using IrregularVerbsWeb.Client.Autorizacion;
using IrregularVerbsWeb.Client.Services;
using Microsoft.AspNetCore.Components.WebAssembly.Hosting;
using Microsoft.Extensions.Localization;
using Microsoft.JSInterop;
using RecursosApp = IrregularVerbs.Idioma.Textos;

var builder = WebAssemblyHostBuilder.CreateDefault(args);

// Textos de la plataforma (Idioma/Recursos/Textos.resx y .ca.resx).
builder.Services.AddLocalization(options => options.ResourcesPath = "Recursos");
builder.Services.AddSingleton<IStringLocalizer<RecursosApp>, StringLocalizer<RecursosApp>>();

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
builder.Services.AddScoped<IUsuariosService, UsuariosService>();
builder.Services.AddScoped<IClientesService, ClientesService>();
builder.Services.AddScoped<ITareasService, TareasService>();
builder.Services.AddScoped<IMiCuentaService, MiCuentaService>();
builder.Services.AddScoped<IVersionService, VersionService>();
builder.Services.AddScoped<IClientLogsService, ClientLogsService>();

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
