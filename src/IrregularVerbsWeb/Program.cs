using IrregularVerbs.Application.Interfaces;
using IrregularVerbs.Application.Configuration;
using IrregularVerbs.Application.Configuration.Microsoft;
using IrregularVerbs.Application.SignalR;
using IrregularVerbs.Idioma;
using IrregularVerbs.Infrastructure;
using IrregularVerbs.Infrastructure.AuthMail;
using IrregularVerbs.Infrastructure.Mail;
using IrregularVerbs.Infrastructure.Persistence;
using IrregularVerbs.Infrastructure.SignalR;
using IrregularVerbs.DTO.SignalR;
using IrregularVerbsWeb.Client.Services.Sincronizacion;
using IrregularVerbsWeb.InfrastructureWeb.SincronizacionCache;
using IrregularVerbsWeb;
using IrregularVerbsWeb.Client;
using IrregularVerbsWeb.Client.Autorizacion;
using IrregularVerbsWeb.Client.Services;
using IrregularVerbsWeb.Components;
using IrregularVerbsWeb.Components.Account;
using IrregularVerbsWeb.Infrastructure.AuthMail;
using IrregularVerbsWeb.Infrastructure.Http;
using IrregularVerbsWeb.InfrastructureWeb;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Components.Authorization;
using Microsoft.AspNetCore.Components.Web;
using Microsoft.AspNetCore.Http.Extensions;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.UI.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.ResponseCompression;
using Microsoft.EntityFrameworkCore;
using DbContext = IrregularVerbs.Infrastructure.Persistence.DBContext.DbContext;
using Microsoft.Extensions.Localization;
using Microsoft.OpenApi;
using RecursosApp = IrregularVerbs.Idioma.Textos;
using System.Reflection;
using System.Security.Cryptography.X509Certificates;



var myAllowSpecificOrigins = "_myAllowSpecificOrigins";

var builder = WebApplication.CreateBuilder(args);

ComprobarConfiguracionObligatoria(builder.Configuration, builder.Environment);
ComprobarVersionClienteAdmitida(builder.Configuration);
ComprobarZonaHoraria(builder.Configuration);

// ---------- Razor Components (Blazor Web App: Server + WebAssembly, "Auto") ----------
builder.Services.AddRazorComponents()
    .AddInteractiveServerComponents()
    .AddInteractiveWebAssemblyComponents()
    //Fuerza que el traslado de cookie de autorizacion a WebAssembly se haga incluyendo todos los claims, para que el cliente pueda tenerlos disponibles y no solo los claims "standar" de Identity.
    .AddAuthenticationStateSerialization(options =>
    {
        // Permitir explícitamente que estos claims viajen al cliente en el RenderMode.Auto
        options.SerializeAllClaims = true;
    })
    // Catálogo de verbos en caché: lo cargado en el prerender llega a la instancia interactiva.
    .RegisterPersistentService<IVerbosService>(Microsoft.AspNetCore.Components.Web.RenderMode.InteractiveAuto);
// Caché de los servicios con datos maestros (IServicioConCache): cada uno se registra encadenando
// .RegisterPersistentService<IServicio>(RenderMode.InteractiveAuto) a AddRazorComponents, para que lo que el prerender deja en
// sus propiedades [PersistentState] llegue a la instancia interactiva (circuito o WebAssembly) y la carga completa de una
// página no repita la llamada. Ejemplo completo (IClientesService) en la rama Estructura-código-inicial---Carga-brownfield.

#region Carga Settings Server

var signalREnabled = builder.Configuration.GetValue<bool>("SignalR:Enabled");
var emailProvider = builder.Configuration.GetValue<string>("EmailProvider:Provider");



builder.Services.Configure<SignalRSettings>(options =>
{
    options.Enabled = signalREnabled;

});










// Configurar MicrosoftApiOptionsSettings
builder.Services.Configure<MicrosoftApiOptionsSettings>(builder.Configuration.GetSection("Microsoft"));
builder.Services.Configure<SmtpSettings>(builder.Configuration.GetSection(SmtpSettings.Seccion));
builder.Services.Configure<PlataformaSettings>(builder.Configuration.GetSection(PlataformaSettings.Seccion));



#endregion

builder.Services.AddInfraestructure(builder.Configuration);


builder.Services.AddScoped<IHttpRequestInfo, HttpRequestInfo>();
builder.Services.AddSingleton<IDireccionPublica, IrregularVerbsWeb.InfrastructureWeb.DireccionPublica>();

// Versiones del cliente WebAssembly que admite el servidor (entrada Version de la configuración, ver FiltroVersionCliente).
builder.Services.AddSingleton<IVersionesCliente, VersionesCliente>();

// Claims de la persona (guardados en la cuenta + proveedores IProveedorClaimsUsuario, 0..n) para la cookie y los tokens.
builder.Services.AddScoped<ClaimsUsuario>();
builder.Services.AddLocalization(options => options.ResourcesPath = "Recursos");
builder.Services.AddSingleton<IStringLocalizer<Auth>, StringLocalizer<Auth>>();
builder.Services.AddSingleton<IStringLocalizer<RecursosApp>, StringLocalizer<RecursosApp>>();
// Mensajes de validación de los DTO (DataAnnotations). Los atributos los leen con ErrorMessageResourceType, pero se
// registra también para poder inyectarlo.
builder.Services.AddSingleton<IStringLocalizer<Errores>, StringLocalizer<Errores>>();


builder.Services.AddHttpContextAccessor();
//Añade un proveedor de estado con autenticación que revalida periódicamente la identidad del usuario y actualiza el estado de autenticación en consecuencia. 
builder.Services.AddScoped<AuthenticationStateProvider, IdentityRevalidatingAuthenticationStateProvider>();
builder.Services.AddCascadingAuthenticationState();
//Gestiona la redirección de la autenticación de identidad
builder.Services.AddScoped<IdentityRedirectManager>();


// ---------- ASP.NET Core Identity (cookie authentication for the Blazor WebApp) ----------
// AddIdentityCookies returns an IdentityCookiesBuilder (not an AuthenticationBuilder), so it can't
// be chained directly into AddJwtBearer - both are added from the captured AuthenticationBuilder instead.
var authenticationBuilder = builder.Services.AddAuthentication(options =>
{
    options.DefaultScheme = IdentityConstants.ApplicationScheme;
    options.DefaultSignInScheme = IdentityConstants.ExternalScheme;
});

authenticationBuilder.AddIdentityCookies(cookies =>
{
    // AddApplicationCookie() already defaults LoginPath to "/Account/Login"; only AccessDeniedPath
    // needs to be set explicitly here.
    cookies.ApplicationCookie!.Configure(options =>
    {
        options.AccessDeniedPath = "/Account/AccessDenied";

        // La API no redirige: sin sesión responde 401 y sin permiso 403, sin cabecera Location. Si redirigiera, el
        // cliente WASM seguiría el 302 y recibiría el HTML de la página de login con un 200. Las páginas de cuenta y las
        // páginas Blazor conservan la redirección a /Account/Login y /Account/AccessDenied.
        var redirectToLogin = options.Events.OnRedirectToLogin;
        options.Events.OnRedirectToLogin = context =>
        {
            if (context.Request.Path.StartsWithSegments("/api"))
            {
                context.Response.StatusCode = StatusCodes.Status401Unauthorized;
                return Task.CompletedTask;
            }

            return redirectToLogin(context);
        };

        var redirectToAccessDenied = options.Events.OnRedirectToAccessDenied;
        options.Events.OnRedirectToAccessDenied = context =>
        {
            if (context.Request.Path.StartsWithSegments("/api"))
            {
                context.Response.StatusCode = StatusCodes.Status403Forbidden;
                return Task.CompletedTask;
            }

            return redirectToAccessDenied(context);
        };
    });
});

// JWT bearer validation for external API clients. OpenIddict is configured further down to
// issue signed (unencrypted) JWT access tokens, and this handler validates them against the
// app's own OpenID Connect discovery document (this app IS the issuer). Registered under the
// literal scheme name "Bearer" so API controllers can write:
//   [Authorize(AuthenticationSchemes = "Identity.Application,Bearer")]
// Scope de OpenIddict que da acceso a la API (/api/*) con un token Bearer.
const string ScopeApi = "api";

authenticationBuilder.AddJwtBearer("Bearer", options =>
{
    ConfigurarJwtBearer(options, builder.Configuration);
    // La audiencia no se comprueba (E2.7); el tipo de token sí (ConfigurarJwtBearer). Llamar a la API exige el scope "api"
    // (lo tienen permitido irregularverbs, irregularverbs-wasm y los clientes de servicio que se den de alta con él): un access token
    // sin él no autentica y la API responde 401. Qué scope exige cada acción está por decidir: hoy todas exigen "api".
    options.TokenValidationParameters.ValidateAudience = false;
    options.Events = new Microsoft.AspNetCore.Authentication.JwtBearer.JwtBearerEvents
    {
        OnTokenValidated = context =>
        {
            // El claim "scope" llega como una lista separada por espacios (o, según el emisor, en varios claims).
            bool tieneScopeApi = context.Principal!.FindAll(OpenIddict.Abstractions.OpenIddictConstants.Claims.Scope)
                .SelectMany(c => c.Value.Split(' ', StringSplitOptions.RemoveEmptyEntries))
                .Contains(ScopeApi);
            if (!tieneScopeApi)
            {
                context.Fail("El access token no incluye el scope 'api'.");
            }

            return Task.CompletedTask;
        },
    };
});

// Políticas de autorización: se definen una sola vez (PoliticasPlataforma, en el proyecto cliente) y las usan este host y WebAssembly.
builder.Services.AddAuthorization(options => options.AddPoliticasPlataforma());

var autenticacionSettings = builder.Configuration.GetSection(AutenticacionSettings.Seccion).Get<AutenticacionSettings>() ?? new AutenticacionSettings();
builder.Services.Configure<AutenticacionSettings>(builder.Configuration.GetSection(AutenticacionSettings.Seccion));

builder.Services.AddIdentityCore<IrregularVerbs.Domain.Usuario.Usuario>(options =>
    {
        // Exigir el email confirmado para iniciar sesión es configurable (Autenticacion:ConfirmarEmail:RequiereConfirmarEmail) y solo
        // afecta a la autenticación. No puede haber dos cuentas con el mismo email (specs/politica-cuentas).
        options.SignIn.RequireConfirmedAccount = autenticacionSettings.ExigeConfirmarEmail;
        options.Stores.SchemaVersion = IdentitySchemaVersions.Version3;

        options.SignIn.RequireConfirmedEmail = autenticacionSettings.ExigeConfirmarEmail;
        options.User.RequireUniqueEmail = true;

        // Los intentos fallidos de contraseña y de código de verificación bloquean temporalmente la cuenta.
        options.Lockout.AllowedForNewUsers = true;
        options.Lockout.MaxFailedAccessAttempts = autenticacionSettings.Bloqueo.IntentosMaximos;
        options.Lockout.DefaultLockoutTimeSpan = TimeSpan.FromMinutes(autenticacionSettings.Bloqueo.MinutosBloqueo);

        // La misma longitud mínima que los formularios (StringLength de los DTO), para que la API no admita menos.
        options.Password.RequiredLength = 6;
        // El nombre de usuario es el correo: sin acentos (los mismos caracteres que Identity por defecto, declarados en
        // NombreUsuario para que el registro y el alta los comprueben antes con un mensaje propio).
        options.User.AllowedUserNameCharacters = IrregularVerbs.Shared.NombreUsuario.CaracteresAdmitidos;
        options.Password.RequireDigit = false;
        ////options.Password.RequiredUniqueChars = 1;
        options.Password.RequireLowercase = false;
        options.Password.RequireNonAlphanumeric = false;
        options.Password.RequireUppercase = false;

        // El enlace de recuperación de contraseña tiene su propio proveedor, con su duración (E01-HU04, R5).
        options.Tokens.PasswordResetTokenProvider = IrregularVerbsWeb.InfrastructureWeb.ProveedorTokenRecuperacionPassword.Nombre;

        // El enlace de confirmación del correo también tiene el suyo, con su duración y un solo uso (E01-HU17, R4).
        options.Tokens.EmailConfirmationTokenProvider = IrregularVerbsWeb.InfrastructureWeb.ProveedorTokenConfirmacionCorreo.Nombre;
    })
    .AddRoles<IdentityRole<int>>()
    .AddEntityFrameworkStores<DbContext>()
    // Rechaza las cuentas inactivas (Usuario.Activa) en el acceso, la revalidación de la cookie y los refresh tokens.
    .AddSignInManager<IrregularVerbsWeb.InfrastructureWeb.SignInManagerPlataforma>()
    //Clase que permite personalizar los claims que se incluyen en la cookie, y wasm.
    .AddClaimsPrincipalFactory<CustomClaimsPrincipalFactory>()
    // Errores de Identity traducidos (es/ca) en lugar de en inglés.
    .AddErrorDescriber<IdentityErrorDescriberTraducido>()
    .AddDefaultTokenProviders()
    .AddTokenProvider<IrregularVerbsWeb.InfrastructureWeb.ProveedorTokenRecuperacionPassword>(
        IrregularVerbsWeb.InfrastructureWeb.ProveedorTokenRecuperacionPassword.Nombre)
    .AddTokenProvider<IrregularVerbsWeb.InfrastructureWeb.ProveedorTokenConfirmacionCorreo>(
        IrregularVerbsWeb.InfrastructureWeb.ProveedorTokenConfirmacionCorreo.Nombre);
builder.Services.Configure<IrregularVerbsWeb.InfrastructureWeb.ProveedorTokenRecuperacionPasswordOptions>(
    options => options.Duracion = TimeSpan.FromMinutes(autenticacionSettings.RecuperacionPassword.MinutosEnlace));
builder.Services.Configure<IrregularVerbsWeb.InfrastructureWeb.ProveedorTokenConfirmacionCorreoOptions>(
    options => options.Duracion = TimeSpan.FromMinutes(autenticacionSettings.ConfirmarEmail.MinutosEnlace));

// Cada cuánto se comprueba el sello de seguridad de la cookie (y se recalculan sus claims): bloquear una cuenta, exigir o
// restablecer su contraseña renuevan el sello, y la sesión cae como mucho en este intervalo. Por defecto serían 30 minutos. Los refresh tokens se
// rechazan al instante (AuthorizationController.Exchange). Ver "Revocación de sesiones" en docs/dev-standards/autenticacion.md.
// El circuito de Blazor Server usa el mismo (IdentityRevalidatingAuthenticationStateProvider).
builder.Services.Configure<SecurityStampValidatorOptions>(options => options.ValidationInterval = IdentityRevalidatingAuthenticationStateProvider.Intervalo);


//Persoanliza servicio de envio de correo para login.
if (IsMicrosoft(emailProvider) || IsSmtp(emailProvider))
{
    builder.Services.AddScoped<IEmailSender<IrregularVerbs.Domain.Usuario.Usuario>, IdentityEmailSender>();
    builder.Services.AddScoped<ICorreoCredenciales, CorreoCredenciales>();

    if (IsMicrosoft(emailProvider))
    {
        builder.Services.AddMemoryCache(); // MsGraphEmailSender guarda en caché el token de Graph.
        builder.Services.AddHttpClient<IEmailClient, MsGraphEmailSender>().SetHandlerLifetime(TimeSpan.FromMinutes(5));
    }
    else
    {
        builder.Services.AddScoped<IEmailClient, SmtpEmailSender>();
    }
}
else
{
    builder.Services.AddScoped<IEmailSender<IrregularVerbs.Domain.Usuario.Usuario>, IdentityNoOpEmailSender>();
    builder.Services.AddScoped<IEmailClient, NoEmailSender>();
    builder.Services.AddScoped<ICorreoCredenciales, CorreoCredencialesNoDisponible>();
}

// ---------- OpenIddict (authorization server: authorization_code + client_credentials) ----------
builder.Services.AddOpenIddict()
    .AddCore(options =>
    {
        options.UseEntityFrameworkCore()
               .UseDbContext<DbContext>();
    })
    .AddServer(options =>
    {
        // Emisor fijo: sin esto OpenIddict lo deduce del host de la petición (en Docker, 7087 por fuera y 8081 por dentro).
        options.SetIssuer(new Uri(UrlsServidor.Emisor(builder.Configuration)));

        options.SetAuthorizationEndpointUris("connect/authorize")
               .SetTokenEndpointUris("connect/token")
               .SetUserInfoEndpointUris("connect/userinfo")
               .SetEndSessionEndpointUris("connect/logout");

        options.AllowAuthorizationCodeFlow()
               // PKCE opcional a nivel global, por compatibilidad con clientes externos que no lo admiten; se recomienda que cada
               // cliente lo exija en su alta (los del seed lo hacen). Ver "PKCE" en docs/dev-standards/autenticacion.md.
               //.RequireProofKeyForCodeExchange()
               .AllowRefreshTokenFlow()
               .AllowClientCredentialsFlow();

        options.RegisterScopes(
            OpenIddict.Abstractions.OpenIddictConstants.Scopes.Email,
            OpenIddict.Abstractions.OpenIddictConstants.Scopes.Profile,
            OpenIddict.Abstractions.OpenIddictConstants.Scopes.Roles,
            OpenIddict.Abstractions.OpenIddictConstants.Scopes.OfflineAccess,
            ScopeApi); //Se puede añadir scopes personalizados, que luego se pueden comprobar en los controladores de la API.


        // Register the signing and encryption credentials.
        ServerLoadSigningCerts(options, builder.Environment, builder.Configuration);

        options.UseAspNetCore()
               .EnableAuthorizationEndpointPassthrough()
               .EnableTokenEndpointPassthrough()
               .EnableUserInfoEndpointPassthrough()
               .EnableStatusCodePagesIntegration()
               .EnableEndSessionEndpointPassthrough();
    })
                // Note: API resource validation is handled by the plain JwtBearer "Bearer" scheme registered
                // above (it trusts this app's own OpenID Connect discovery document), not by
                // OpenIddict.Validation — this keeps the literal scheme name "Bearer" required by the spec.

                // Register the OpenIddict client components.
                .AddClient(options =>
                {
                    // Comprueba que al menos haya algun servicio de autenticación externo configurado.
                    // Cuando haya más de uno disponible, este if controlará que al menos haya uno configurado.
                    // Si no hay ninguno, se omitirá la configuración de OpenIddictClient.
                    if (
                        !String.IsNullOrEmpty(builder.Configuration.GetValue<string>("Microsoft:Authentication:ClientId"))
                         || !String.IsNullOrEmpty(builder.Configuration.GetValue<string>("Google:Authentication:ClientId"))
                        )
                    {
                        // Note: this sample uses the code flow, but you can enable the other flows if necessary.
                        options.AllowAuthorizationCodeFlow();

                        ClientLoadSigningCerts(options, builder.Environment, builder.Configuration);

                        // Register the ASP.NET Core host and configure the ASP.NET Core-specific options.
                        options.UseAspNetCore()
                               .EnableStatusCodePagesIntegration()
                               .EnableRedirectionEndpointPassthrough();

                        // Register the System.Net.Http integration and use the identity of the current
                        // assembly as a more specific user agent, which can be useful when dealing with
                        // providers that use the user agent as a way to throttle requests (e.g Reddit).
                        options.UseSystemNetHttp()
                               .SetProductInformation(typeof(OpenIddctWorker).Assembly);

                        // Register the Web providers integrations.
                        //
                        // Note: to mitigate mix-up attacks, it's recommended to use a unique redirection endpoint
                        // URI per provider, unless all the registered providers support returning a special "iss"
                        // parameter containing their URL as part of authorization responses. For more information,
                        // see https://datatracker.ietf.org/doc/html/draft-ietf-oauth-security-topics#section-4.4.

                        OpenIddictClientWebIntegrationBuilder builderweb = options.UseWebProviders();

                        // Si Microsoft está configurado.
                        if (!String.IsNullOrEmpty(builder.Configuration.GetValue<string>("Microsoft:Authentication:ClientId")))
                        {
                            builderweb.AddMicrosoft(options =>
                            {
                                options.SetClientId(builder.Configuration.GetValue<string>("Microsoft:Authentication:ClientId"))
                                        .SetClientSecret(builder.Configuration.GetValue<string>("Microsoft:Authentication:ClientSecret"))
                                        .SetRedirectUri(builder.Configuration.GetValue<string>("Microsoft:Authentication:RedirectURL"))
                                        .SetTenant(builder.Configuration.GetValue<string>("Microsoft:Authentication:TenantID"))
                                        .AddScopes("openid email");
                            });
                        }

                        if (!String.IsNullOrEmpty(builder.Configuration.GetValue<string>("Google:Authentication:ClientId")))
                        {
                            builderweb.AddGoogle(options =>
                            {
                                options.SetClientId(builder.Configuration.GetValue<string>("Google:Authentication:ClientId"))
                                        .SetClientSecret(builder.Configuration.GetValue<string>("Google:Authentication:ClientSecret"))
                                        .SetRedirectUri(builder.Configuration.GetValue<string>("Google:Authentication:RedirectURL"))
                                        .AddScopes("openid", "email", "profile");
                                // .SetTenant(builder.Configuration.GetValue<string>("Microsoft:Authentication:TenantID"));
                            });
                        }
                    }
                });



// ---------- API controllers ----------
builder.Services.AddControllers();

// Límite de peticiones del registro anónimo de errores y navegaciones del cliente (ClientLogsController).
builder.Services.AddLimitePeticionesLogsCliente(builder.Configuration);



// ---------- Named "ApiClient" HttpClient + client services (server-side render of Auto pages) ----------
// The visitor's browser calls /api/* directly (same-origin, cookie included automatically) once
// WebAssembly takes over; while a page is still rendered on the server, the client services use this
// client instead, which forwards the auth cookie itself (see CookieForwardingHandler). A bearer
// token can be attached the same way by adding another delegating handler for external callers.


builder.Services.AddTransient<CookieForwardingHandler>();
builder.Services.AddTransient<IdiomaClienteHandler>();
builder.Services.AddHttpClient("ApiClient", client =>
{
    // Llamada del servidor a sí mismo: dirección interna, que en Docker no es la que usa el navegador (ver UrlsServidor).
    client.BaseAddress = new Uri($"{UrlsServidor.Interna(builder.Configuration).TrimEnd('/')}/api/");
})
    .ConfigurePrimaryHttpMessageHandler(() => UrlsServidor.ManejadorInterno(builder.Configuration) ?? new HttpClientHandler())
    .AddHttpMessageHandler<CookieForwardingHandler>()
    // Idioma de la página que se está renderizando en el servidor (X-Idioma), igual que en WebAssembly.
    .AddHttpMessageHandler<IdiomaClienteHandler>();
// Un servicio por controller. Se registran también aquí porque, en InteractiveAuto, una página puede ejecutarse en el
// servidor (prerender y circuito de Server); en ese caso usan el "ApiClient" del host, que reenvía la cookie. Los servicios con
// caché se registran además con RegisterPersistentService (en AddRazorComponents).
builder.Services.AddServiciosCliente(webAssembly: false);
// Avisos de cambio que invalidan la caché de los servicios (ADR-T-0003). En un circuito de Server el receptor se suscribe al canal
// en memoria del servidor (WebAssembly usa el hub de SignalR). Scoped: uno por circuito.
builder.Services.AddScoped<IReceptorCambiosEntidades, ReceptorCambiosEntidadesServidor>();

// ---------- Swagger / OpenAPI, wired to the OpenIddict endpoints for interactive testing ----------

builder.Services.AddSwaggerGen(options =>
{
    options.SwaggerDoc("v1", new OpenApiInfo { Title = "IrregularVerbsWeb API", Version = "v1" });


});


builder.Services.AddEndpointsApiExplorer();

builder.Services.AddSwaggerGen(options =>
{
    const string schemeId = "bearer";

    // ...tus opciones existentes...
    options.EnableAnnotations();

    var xmlFile = $"{System.Reflection.Assembly.GetExecutingAssembly().GetName().Name}.xml";
    var xmlPath = Path.Combine(AppContext.BaseDirectory, xmlFile);
    options.IncludeXmlComments(xmlPath, includeControllerXmlComments: true);

    // Comentarios de los DTO (modelos de petición y respuesta, y propiedades de las queries por DTO).
    var xmlDtoPath = Path.Combine(AppContext.BaseDirectory, $"{typeof(IrregularVerbs.DTO.Errores.RespuestaError).Assembly.GetName().Name}.xml");
    if (File.Exists(xmlDtoPath))
    {
        options.IncludeXmlComments(xmlDtoPath);
    }

    options.CustomSchemaIds(IrregularVerbsWeb.Infrastructure.IdsEsquemaSwagger.De);

    // `error` de RespuestaApi es polimórfico (peticionInvalida/errorInesperado): se documenta como oneOf con discriminador `type`.
    // El polimorfismo se limita a ErrorApi: sin ello Swashbuckle trataría también RespuestaApi como base de RespuestaApi<T>.
    options.UseOneOfForPolymorphism();
    options.SelectSubTypesUsing(tipo => tipo == typeof(IrregularVerbs.DTO.Errores.ErrorApi)
        ? [typeof(IrregularVerbs.DTO.Errores.RespuestaPeticionInvalida), typeof(IrregularVerbs.DTO.Errores.RespuestaError)]
        : []);
    options.SelectDiscriminatorNameUsing(tipo => tipo == typeof(IrregularVerbs.DTO.Errores.ErrorApi) ? "type" : null);
    options.SelectDiscriminatorValueUsing(tipo =>
        tipo == typeof(IrregularVerbs.DTO.Errores.RespuestaPeticionInvalida) ? "peticionInvalida"
        : tipo == typeof(IrregularVerbs.DTO.Errores.RespuestaError) ? "errorInesperado"
        : null);
    options.SwaggerDoc("api", new Microsoft.OpenApi.OpenApiInfo
    {
        Title = "IrregularVerbs API",
        Version = "api",
        Description = "Documentación de la API de IrregularVerbs",
        Contact = new Microsoft.OpenApi.OpenApiContact
        {
            Name = "Equipo DISI",
            Email = "soporte@disi.es",
            Url = new Uri("https://disi.es"),
        },
    });

    options.SwaggerDoc("public", new Microsoft.OpenApi.OpenApiInfo
    {
        Title = "IrregularVerbs API pública",
        Version = "public",
        Description = "Endpoints públicos de IrregularVerbs (ApiExplorerSettings GroupName = \"public\")",
        Contact = new Microsoft.OpenApi.OpenApiContact
        {
            Name = "Equipo DISI",
            Email = "soporte@disi.es",
            Url = new Uri("https://disi.es"),
        },

    });

    options.DocInclusionPredicate((docName, apiDesc) =>
    {
        if (docName == "api")
        {
            return true;
        }

        if (docName == "public")
        {
            if (
                (apiDesc.GroupName?.Equals("public") ?? false) //||
                                                             //(apiDesc.GroupName?.Equals("auth") ?? false)
            )
            {
                return true;
            }
            else
            {
                return false;
            }
        }

        return false;
    });

    var authority = builder.Configuration["Server:BaseURL"] ?? "https://localhost:7087";
    options.AddSecurityDefinition("OAuth2", new OpenApiSecurityScheme
    {
        Type = SecuritySchemeType.OAuth2,
        // Solo el flujo interactivo: con ClientCredentials, "Authorize" mostraría antes un formulario que falla con el cliente
        // público del seed. El servidor sigue admitiendo client_credentials para los clientes de servicio.
        Flows = new OpenApiOAuthFlows
        {
            AuthorizationCode = new OpenApiOAuthFlow
            {
                AuthorizationUrl = new Uri($"{authority}/connect/authorize"),
                TokenUrl = new Uri($"{authority}/connect/token"),
                Scopes = new Dictionary<string, string>
                {
                    ["api"] = "Access to the sample API",
                    ["offline_access"] = "Refresh tokens",
                },
            },
        },
    });
    options.AddSecurityRequirement(document => new OpenApiSecurityRequirement
    {
        [new OpenApiSecuritySchemeReference("OAuth2", document)] = ["api"],
    });

});


if (signalREnabled)
{
    builder.Services.AddSignalR();
    builder.Services.AddSingleton<UserHubClientsService>();
    builder.Services.AddScoped<INotificacionesRealtimeSender, NotificacionesRealtimeSender>();
}


#region Configuración de background services / workers

// Inicialización de datos de Openiddict y de usuario administrador.
builder.Services.AddHostedService<OpenIddctWorker>();

static bool IsProvider(string? p, string expected) => string.Equals(p, expected, StringComparison.OrdinalIgnoreCase);

static bool IsMicrosoft(string? p) => IsProvider(p, "Microsoft");

static bool IsSmtp(string? p) => IsProvider(p, "SMTP");



//Para el arranque de DIIS supone un problema ya que haya años de historico, y necesitamos que se lance a un horario deterinado.
//Al menos durante el arranque. En su lugar se traspasa a método dentro de un Controlador,
//y se despliega una aplicación en cada instalación que ejecuta periodicamente (en horario nocturno) dicha llamada.
//if (builder.Configuration.GetValue<bool>("CalendarioSettings:EnabledGeneracionProgramadaAuto"))
//{
//    builder.Services.AddHostedService<CalculoDisponibilidadDiariaWorker>();
//}






#endregion

builder.Services.AddCors(options =>
{
    options.AddPolicy(name: myAllowSpecificOrigins,
                      policy =>
                      {
                          policy.AllowAnyOrigin();
                          policy.AllowAnyHeader();
                          policy.AllowAnyMethod();
                      });
});




// Disable automatic model state validation globally
builder.Services.Configure<ApiBehaviorOptions>(options =>
{
    options.SuppressModelStateInvalidFilter = true;
});


// ---------- Proxy inverso o túnel delante de la aplicación ----------
// Server:ForwardedHeaders = true: se usan X-Forwarded-Host/-Proto/-For. Hace falta cuando el proxy reenvía las peticiones
// con otro Host: sin esto, OpenIddict anunciaría sus endpoints (authorize, token...) con ese host, inalcanzable desde
// fuera, y la IP del límite de peticiones de los logs del cliente sería la del proxy. Solo se acepta como host reenviado
// el de Server:BaseURL, y no se restringe la IP del proxy porque en Docker llega desde la red del contenedor.
bool cabecerasReenviadas = builder.Configuration.GetValue<bool>("Server:ForwardedHeaders");
if (cabecerasReenviadas)
{
    builder.Services.Configure<Microsoft.AspNetCore.Builder.ForwardedHeadersOptions>(options =>
    {
        options.ForwardedHeaders = Microsoft.AspNetCore.HttpOverrides.ForwardedHeaders.XForwardedFor
            | Microsoft.AspNetCore.HttpOverrides.ForwardedHeaders.XForwardedProto
            | Microsoft.AspNetCore.HttpOverrides.ForwardedHeaders.XForwardedHost;
        options.KnownIPNetworks.Clear();
        options.KnownProxies.Clear();
        // Solo el host: AllowedHosts se compara sin el puerto.
        options.AllowedHosts = [new Uri(UrlsServidor.Publica(builder.Configuration)).IdnHost];
    });
}

var app = builder.Build();

if (cabecerasReenviadas)
{
    app.UseForwardedHeaders();
}

// Configuración incoherente: exigir la confirmación del email sin un proveedor de correo real dejaría a las cuentas nuevas
// sin forma de confirmarse. Se comprueba sobre el servicio registrado (y no sobre EmailProvider:Provider) para respetar
// las sustituciones de los tests. Sin usuarios locales la confirmación no aplica: las cuentas externas nacen confirmadas.
bool hayProveedorCorreo;
using (var scopeCorreo = app.Services.CreateScope())
{
    hayProveedorCorreo = scopeCorreo.ServiceProvider.GetRequiredService<IEmailSender<IrregularVerbs.Domain.Usuario.Usuario>>() is not INoOpEmailSender;
}

if (autenticacionSettings.ExigeConfirmarEmail)
{
    if (!hayProveedorCorreo)
    {
        throw new InvalidOperationException(
            "Configuración incoherente: Autenticacion:ConfirmarEmail:RequiereConfirmarEmail es true pero no hay ningún proveedor de correo real " +
            "configurado (EmailProvider:Provider). Configura un proveedor de correo o desactiva la confirmación del email.");
    }
}

// Configuración incoherente: sin usuarios locales y sin ningún proveedor externo nadie podría iniciar sesión.
if (!autenticacionSettings.LocalUsers
    && string.IsNullOrEmpty(builder.Configuration.GetValue<string>("Microsoft:Authentication:ClientId"))
    && string.IsNullOrEmpty(builder.Configuration.GetValue<string>("Google:Authentication:ClientId")))
{
    throw new InvalidOperationException(
        "Configuración incoherente: Autenticacion:LocalUsers es false pero no hay ningún proveedor externo configurado " +
        "(Microsoft:Authentication:ClientId o Google:Authentication:ClientId). Nadie podría iniciar sesión.");
}



// ---------- HTTP request pipeline ----------
if (app.Environment.IsDevelopment())
{
    app.UseWebAssemblyDebugging();
    app.UseMigrationsEndPoint();
    app.UseSwagger(c =>
    {
        c.PreSerializeFilters.Add((swaggerDoc, httpReq) =>
        {
            swaggerDoc.Servers = new List<Microsoft.OpenApi.OpenApiServer>
            {
                new Microsoft.OpenApi.OpenApiServer
                {
                    Url = $"{httpReq.Scheme}://{httpReq.Host.Value}",
                    Description = "Servidor actual"
                },
                new Microsoft.OpenApi.OpenApiServer
                {
                    Url = builder.Configuration.GetValue<string>("Server:BaseURL"),
                    Description = "Servidor configurado"
                }
            };
        });
    }
       );
    app.UseSwaggerUI(options =>
    {
        options.SwaggerEndpoint("/swagger/api/swagger.json", "IrregularVerbs API");
        options.RoutePrefix = "swagger"; // Hacer Swagger la página raíz
        ConfigurarOAuthSwagger(options);
    });
}
else
{
    app.UseExceptionHandler("/Error", createScopeForErrors: true);

    app.UseSwagger(c =>
    {
        c.PreSerializeFilters.Add((swaggerDoc, httpReq) =>
        {
            swaggerDoc.Servers = new List<Microsoft.OpenApi.OpenApiServer>
                {
                    new Microsoft.OpenApi.OpenApiServer { Url = builder.Configuration.GetValue<string>("Server:BaseURL") }
                };
        });
    }
       );
    //Activa swagger API's publicas.
    app.UseSwaggerUI(options =>
    {
        options.SwaggerEndpoint("/swagger/public/swagger.json", "IrregularVerbs API pública");
        options.RoutePrefix = "swagger-info"; // Hacer Swagger la página raíz
        ConfigurarOAuthSwagger(options);
    });
    app.UseHsts();
}
// La API no usa la página /not-found: re-ejecutar un POST/PUT/DELETE de /api/* contra un endpoint de componentes Razor
// lo convertiría en un 400 de antiforgery y el cliente no recibiría el 401/403 del contrato de errores. Tampoco
// /connect/userinfo: sus errores son un 401/403 sin cuerpo con la cabecera WWW-Authenticate (RFC 6750), y la página los
// convertiría en un 404.
app.UseWhen(
    context => !context.Request.Path.StartsWithSegments("/api")
        && !context.Request.Path.StartsWithSegments("/connect/userinfo"),
    branch => branch.UseStatusCodePagesWithReExecute("/not-found", createScopeForStatusCodePages: true));
app.UseHttpsRedirection();

// Idioma de la petición. En la API (/api/*), solo la cabecera X-Idioma, y sin ella es (CulturaApiRequestCultureProvider). En
// el resto, la cookie de cultura (solo la escribe /Culture/Set) y, si no hay, Accept-Language; por defecto es.
// Sin proveedor de query string: un ?culture= cambiaría una sola petición y la parte interactiva no lo tendría.
app.UseRequestLocalization(options =>
{
    options.SetDefaultCulture(CulturasPlataforma.PorDefecto)
        .AddSupportedCultures(CulturasPlataforma.Soportadas)
        .AddSupportedUICultures(CulturasPlataforma.Soportadas);
    options.RequestCultureProviders = new List<Microsoft.AspNetCore.Localization.IRequestCultureProvider>
    {
        new CulturaApiRequestCultureProvider(),
        new Microsoft.AspNetCore.Localization.CookieRequestCultureProvider(),
        new Microsoft.AspNetCore.Localization.AcceptLanguageHeaderRequestCultureProvider()
    };
});

// Páginas de cuenta no disponibles según Autenticacion:LocalUsers y Autenticacion:UserRegistration. Va antes de la
// autenticación para que una página de gestión no disponible responda 404 y no redirija al inicio de sesión.
app.UseDisponibilidadPaginasCuenta(autenticacionSettings, hayProveedorCorreo);

app.UseAuthentication();
// Las páginas de una persona con sesión no se guardan en la caché del navegador (cerrar sesión + Atrás, E01-HU01).
app.UseSinCachePaginasAutenticadas();
app.UseAuthorization();

// Después de la autorización: la política de ClientLogsController cuenta por usuario cuando hay sesión.
app.UseRateLimiter();

// FIX OpenIddict: quitar 'iss' SOLO en el callback de Google
app.Use(async (ctx, next) =>
{
    if (ctx.Request.Path.Equals("/callback/login/google", StringComparison.OrdinalIgnoreCase) &&
        ctx.Request.Query.ContainsKey("iss"))
    {
        var qb = new QueryBuilder();

        foreach (var kv in ctx.Request.Query)
        {
            if (!kv.Key.Equals("iss", StringComparison.OrdinalIgnoreCase))
            {
                foreach (var v in kv.Value)
                    qb.Add(kv.Key, v);
            }
        }

        ctx.Request.QueryString = qb.ToQueryString();
    }

    await next();
});

app.UseCors(myAllowSpecificOrigins);

app.UseAntiforgery();

app.MapStaticAssets();
app.MapControllers();

app.MapRazorComponents<App>()
    .AddInteractiveServerRenderMode()
    .AddInteractiveWebAssemblyRenderMode()
    .AddAdditionalAssemblies(typeof(IrregularVerbsWeb.Client._Imports).Assembly);

// Add additional endpoints required by the Identity /Account Razor components.
app.MapAdditionalIdentityEndpoints();

// Selector de idioma: único sitio que guarda la cookie de cultura.
app.MapCulturaEndpoints();

if (builder.Configuration.GetValue<bool>("SignalR:enabled"))
{
    // Lo usan los clientes WebAssembly para recibir los avisos de cambio que invalidan su caché (ADR-T-0003).
    app.MapHub<IrregularVerbsHub>(ContratoSincronizacionCache.RutaHub);
}


await app.Services.InitializeDatabasesAsync();

app.Run();



// "Authorize" de Swagger UI: flujo authorization_code con el cliente público "irregularverbs" del seed (OpenIddctWorker), que
// exige PKCE y tiene registrada la URI {Server:BaseURL}/swagger/oauth2-redirect.html.
static void ConfigurarOAuthSwagger(Swashbuckle.AspNetCore.SwaggerUI.SwaggerUIOptions options)
{
    options.OAuthClientId("irregularverbs");
    options.OAuthUsePkce();
    options.OAuthScopes("api");
}

// Los valores sensibles no están en appsettings.json: en desarrollo vienen de User Secrets, y en Docker, tests o
// despliegues de variables de entorno (p. ej. OpenIddict__SigningCertPassword). Si falta alguno se falla aquí con un
// mensaje claro, en vez de con un error de PostgreSQL o del certificado.
static void ComprobarConfiguracionObligatoria(IConfiguration cfg, IHostEnvironment env)
{
    List<string> claves =
    [
        "ConnectionStrings:DefaultConnection",
        "Autenticacion:UsuarioAdmin",
        "Autenticacion:PasswordUsuarioAdmin",
    ];

    // Los .pfx de OpenIddict y sus contraseñas solo se exigen en Production: en los demás entornos se usan los
    // certificados de desarrollo (ver UsaCertificadosDesarrollo).
    if (!UsaCertificadosDesarrollo(env))
    {
        claves.Add("OpenIddict:SigningCertPassword");
        claves.Add("OpenIddict:EncryptionCertPassword");
    }

    // Correo por SMTP: servidor y remitente y, si el servidor exige autenticación, usuario y contraseña (sensibles).
    var smtp = IsSmtp(cfg.GetValue<string>("EmailProvider:Provider"));
    if (smtp)
    {
        claves.Add("Smtp:Host");
        claves.Add("Smtp:EmailFrom");
        if (cfg.GetValue("Smtp:RequiereAutenticacion", true))
        {
            claves.Add("Smtp:Usuario");
            claves.Add("Smtp:Password");
        }
    }

    var errores = claves
        .Where(clave => string.IsNullOrWhiteSpace(cfg[clave]))
        .Select(clave => $"falta la clave de configuración '{clave}'")
        .ToList();

    errores.AddRange(AlumnosPruebasConfiguracion.Leer(cfg).Errores);

    if (cfg.GetValue("Autenticacion:RecuperacionPassword:MinutosEnlace", 30) <= 0)
    {
        errores.Add("'Autenticacion:RecuperacionPassword:MinutosEnlace' debe ser mayor que cero");
    }

    if (cfg.GetValue("Autenticacion:ConfirmarEmail:MinutosEnlace", 30) <= 0)
    {
        errores.Add("'Autenticacion:ConfirmarEmail:MinutosEnlace' debe ser mayor que cero");
    }

    if (smtp)
    {
        try
        {
            SmtpEmailSender.OpcionSeguridad(cfg["Smtp:Seguridad"]);
        }
        catch (InvalidOperationException ex)
        {
            errores.Add(ex.Message);
        }
    }

    if (!UsaCertificadosDesarrollo(env))
    {
        foreach (var fichero in new[] { "signing.pfx", "encryption.pfx" })
        {
            var ruta = Path.Combine(env.ContentRootPath, "certs", fichero);
            if (!File.Exists(ruta))
            {
                errores.Add($"falta el certificado '{ruta}'");
            }
        }
    }

    if (errores.Count > 0)
    {
        throw new InvalidOperationException(
            "Configuración incompleta: " + string.Join("; ", errores) + ". "
            + "Los valores sensibles se definen con User Secrets (dotnet user-secrets set \"<clave>\" \"<valor>\" "
            + "--project src/IrregularVerbsWeb) o con variables de entorno (sustituyendo ':' por '__'). Ver AGENTS.md.");
    }
}

// La versión del cliente que sirve este despliegue (VersionCliente.Actual) MUST estar en la entrada Version: si no, el
// FiltroVersionCliente rechazaría a sus propios clientes. Falla al arrancar, con el motivo, en vez de en producción.
static void ComprobarVersionClienteAdmitida(IConfiguration cfg)
{
    if (!VersionesCliente.Admitidas(cfg).Contains(VersionCliente.Actual, StringComparer.Ordinal))
    {
        throw new InvalidOperationException(
            $"La versión del cliente que sirve la aplicación ('{VersionCliente.Actual}', IrregularVerbsWeb.Client/VersionCliente.cs) "
            + "no está en la entrada 'Version' de la configuración (appsettings.json, o variables de entorno Version__0, Version__1...). "
            + "Añádela: si no, el servidor rechazaría a sus propios clientes. Ver \"Versión del cliente\" en docs/dev-standards/api-cliente.md.");
    }
}

// La zona horaria de la plataforma decide qué día es «hoy» en las rondas: una mal escrita impide arrancar.
static void ComprobarZonaHoraria(IConfiguration cfg)
{
    var ajustes = cfg.GetSection(PlataformaSettings.Seccion).Get<PlataformaSettings>() ?? new PlataformaSettings();

    if (!TimeZoneInfo.TryFindSystemTimeZoneById(ajustes.ZonaHoraria, out _))
    {
        throw new InvalidOperationException(
            $"La zona horaria '{ajustes.ZonaHoraria}' (Plataforma:ZonaHoraria) no existe. Usa un identificador IANA, p. ej. Europe/Madrid.");
    }
}

// Opciones de los esquemas JWT bearer: validan los access tokens de esta misma aplicación. El emisor es el configurado
// (no el host de la petición) y los metadatos se piden a la dirección interna, que en Docker no es la pública (ver
// UrlsServidor).
static void ConfigurarJwtBearer(Microsoft.AspNetCore.Authentication.JwtBearer.JwtBearerOptions options, IConfiguration configuration)
{
    options.Authority = UrlsServidor.Emisor(configuration);
    options.MetadataAddress = $"{UrlsServidor.Interna(configuration).TrimEnd('/')}/.well-known/openid-configuration";
    options.BackchannelHttpHandler = UrlsServidor.ManejadorInterno(configuration);
    options.MapInboundClaims = false;
    options.TokenValidationParameters.NameClaimType = OpenIddict.Abstractions.OpenIddictConstants.Claims.Name;
    options.TokenValidationParameters.RoleClaimType = OpenIddict.Abstractions.OpenIddictConstants.Claims.Role;
    // Solo access tokens: OpenIddict los emite con la cabecera typ "at+jwt" (RFC 9068), y los ID tokens con "JWT". Sin esto,
    // un ID token del mismo emisor (firmado con la misma clave) se aceptaría como access token.
    options.TokenValidationParameters.ValidTypes = [OpenIddict.Abstractions.OpenIddictConstants.JsonWebTokenTypes.AccessToken];
}

// Certificados de firma y cifrado de OpenIddict (servidor y cliente). Solo en Production se cargan los .pfx de la carpeta
// certs con sus contraseñas (OpenIddict:SigningCertPassword/EncryptionCertPassword). En cualquier otro entorno
// (Development, Staging, tests...) se usan los certificados de desarrollo de OpenIddict: se generan la primera vez y se
// guardan en el almacén X509 del usuario (CurrentUser/My; en Linux, ~/.dotnet/corefx/cryptography/x509stores/my), así que
// no hace falta ningún .pfx ni contraseña para depurar. Si ese almacén se pierde (p. ej. un contenedor sin volumen), se
// generan otros y los tokens, códigos y refresh tokens emitidos antes dejan de ser válidos.
static bool UsaCertificadosDesarrollo(IHostEnvironment env) => !env.IsProduction();

static (X509Certificate2 Firma, X509Certificate2 Cifrado) CargarCertificadosPfx(IHostEnvironment env, IConfiguration cfg)
{
    var flags = X509KeyStorageFlags.EphemeralKeySet | X509KeyStorageFlags.Exportable;
    // Alternativa habitual en servidor Windows: añadir MachineKeySet si aplica.

    var firma = X509CertificateLoader.LoadPkcs12FromFile(
        Path.Combine(env.ContentRootPath, "certs", "signing.pfx"), cfg["OpenIddict:SigningCertPassword"], flags);
    var cifrado = X509CertificateLoader.LoadPkcs12FromFile(
        Path.Combine(env.ContentRootPath, "certs", "encryption.pfx"), cfg["OpenIddict:EncryptionCertPassword"], flags);
    return (firma, cifrado);
}

static void ClientLoadSigningCerts(OpenIddictClientBuilder b,
                                   IHostEnvironment env,
                                   IConfiguration cfg)
{
    if (UsaCertificadosDesarrollo(env))
    {
        b.AddDevelopmentEncryptionCertificate()
         .AddDevelopmentSigningCertificate();
        return;
    }

    var (firma, cifrado) = CargarCertificadosPfx(env, cfg);
    b.AddSigningCertificate(firma);
    b.AddEncryptionCertificate(cifrado);
}

static void ServerLoadSigningCerts(OpenIddictServerBuilder b,
                                   IHostEnvironment env,
                                   IConfiguration cfg)
{
    if (UsaCertificadosDesarrollo(env))
    {
        b.AddDevelopmentEncryptionCertificate()
         .AddDevelopmentSigningCertificate();
    }
    else
    {
        var (firma, cifrado) = CargarCertificadosPfx(env, cfg);
        b.AddSigningCertificate(firma);
        b.AddEncryptionCertificate(cifrado);
    }

    // Los access tokens se emiten firmados y sin cifrar (claims en claro): el esquema JWT "Bearer" los valida contra el
    // discovery document y no dispone de clave de descifrado.
    b.DisableAccessTokenEncryption();
}

/// <summary>Expone Program a los tests de integración (WebApplicationFactory&lt;Program&gt;).</summary>
public partial class Program { }
