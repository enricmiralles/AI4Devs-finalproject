using Microsoft.AspNetCore.Identity;
using OpenIddict.Abstractions;
using static OpenIddict.Abstractions.OpenIddictConstants;

namespace IrregularVerbsWeb
{
    public class OpenIddctWorker : IHostedService
    {
        private readonly IServiceProvider _serviceProvider;

        public OpenIddctWorker(IServiceProvider serviceProvider)
        {
            _serviceProvider = serviceProvider;
        }

        public async Task StartAsync(CancellationToken cancellationToken)
        {
            await using var scope = _serviceProvider.CreateAsyncScope();
            
            var scopeManager = scope.ServiceProvider.GetRequiredService<IOpenIddictScopeManager>();
            var manager = scope.ServiceProvider.GetRequiredService<IOpenIddictApplicationManager>();
            IConfiguration configuration = scope.ServiceProvider.GetRequiredService<IConfiguration>();
            // irregularverbs-wasm vuelve a Server:ClientBaseURL (por defecto, esta misma app); irregularverbs, a Swagger, que sirve esta
            // app en su dirección pública (Server:BaseURL).
            string clientURL = InfrastructureWeb.UrlsServidor.Cliente(configuration);
            string serverURL = InfrastructureWeb.UrlsServidor.Publica(configuration);


            if (await scopeManager.FindByNameAsync("api") is null)
            {
                await scopeManager.CreateAsync(new OpenIddictScopeDescriptor
                {
                    Name = "api",
                    DisplayName = "Access to the sample API",
                    Resources = { "resource_server" },
                });
            }


            // Clientes del seed: se crean si no existen y, si ya existen, se actualizan con la configuración actual (URI de
            // redirección, permisos, requisitos...), así que un cambio de Server:BaseURL o Server:ClientBaseURL se aplica al reiniciar. Los
            // clientes de la BD que no están en el seed no se tocan.
            await CrearOActualizarClienteAsync(manager, new OpenIddictApplicationDescriptor
            {
                ClientId = "irregularverbs-wasm",
                ConsentType = ConsentTypes.Implicit,
                DisplayName = "irregularverbs",
                ClientType = ClientTypes.Public,
                PostLogoutRedirectUris =
                {
                    new Uri(clientURL + "/authentication/logout-callback"),
                },
                RedirectUris =
                {
                    new Uri(clientURL + "/authentication/login-callback"),
                },
                Permissions =
                {
                    Permissions.Endpoints.Authorization,
                    Permissions.Endpoints.EndSession,
                    Permissions.Endpoints.Token,
                    Permissions.GrantTypes.AuthorizationCode,
                    Permissions.GrantTypes.RefreshToken,
                    Permissions.ResponseTypes.Code,
                    Permissions.Scopes.Email,
                    Permissions.Scopes.Profile,
                    Permissions.Scopes.Roles,
                    // El cliente Blazor llama a la API con sus tokens: pide el scope "api", que exige el esquema Bearer.
                    Permissions.Prefixes.Scope + "api",
                },
                Requirements =
                {
                    Requirements.Features.ProofKeyForCodeExchange,
                },
            }, cancellationToken);

            await CrearOActualizarClienteAsync(manager, new OpenIddictApplicationDescriptor
            {
                ClientId = "irregularverbs",
                ClientType = ClientTypes.Public,
                ConsentType = ConsentTypes.Implicit,
                DisplayName = "Interactive client (authorization code)",
                RedirectUris =
                {
                    new Uri($"{serverURL}/swagger/oauth2-redirect.html"),
                    new Uri("https://oauth.pstmn.io/v1/callback"),
                },
                PostLogoutRedirectUris = { new Uri($"{serverURL}/") },
                Permissions =
                {
                    Permissions.Endpoints.Authorization,
                    Permissions.Endpoints.Token,
                    Permissions.Endpoints.EndSession,
                    Permissions.GrantTypes.AuthorizationCode,
                    Permissions.GrantTypes.RefreshToken,
                    Permissions.ResponseTypes.Code,
                    Permissions.Scopes.Email,
                    Permissions.Scopes.Profile,
                    Permissions.Scopes.Roles,
                    Permissions.Prefixes.Scope + "api",
                },
                Requirements = { Requirements.Features.ProofKeyForCodeExchange },
            }, cancellationToken);

            // Ejemplo (comentado) de cliente de servicio: una aplicación externa que llama a la API sin persona, con el flujo
            // client_credentials (sus tokens no llevan roles ni datos de persona; ver "Autorización de commands y queries" en
            // docs/dev-standards/backend.md). Para usarlo, se descomenta, se renombra y se definen EjemploAplicacionCliente:ClientId
            // y EjemploAplicacionCliente:ClientSecret en User Secrets o variables de entorno (el secreto MUST NOT ir en
            // appsettings*.json). Como los demás clientes del seed, se crea si no existe y se actualiza si existe.
            //
            //string? clientIdEjemplo = configuration["EjemploAplicacionCliente:ClientId"];
            //string? clientSecretEjemplo = configuration["EjemploAplicacionCliente:ClientSecret"];
            //
            //if (!string.IsNullOrWhiteSpace(clientIdEjemplo) && !string.IsNullOrWhiteSpace(clientSecretEjemplo))
            //{
            //    await CrearOActualizarClienteAsync(manager, new OpenIddictApplicationDescriptor
            //    {
            //        ClientId = clientIdEjemplo,
            //        ClientSecret = clientSecretEjemplo,
            //        DisplayName = "EjemploAplicacionCliente",
            //        ClientType = ClientTypes.Confidential,
            //        Permissions =
            //        {
            //            Permissions.Endpoints.Token,
            //            Permissions.GrantTypes.ClientCredentials,
            //            Permissions.Prefixes.Scope + "api",
            //        },
            //    }, cancellationToken);
            //}

            var userManager = scope.ServiceProvider.GetRequiredService<UserManager<IrregularVerbs.Domain.Usuario.Usuario>>();

            // Los roles de la plataforma existen siempre: salen del catálogo Rol (IrregularVerbs.Shared).
            RoleManager<IdentityRole<int>> roleManager = scope.ServiceProvider.GetRequiredService<RoleManager<IdentityRole<int>>>();
            TimeProvider timeProvider = scope.ServiceProvider.GetRequiredService<TimeProvider>();

            foreach (string rol in IrregularVerbs.Shared.RolesPlataforma.Todos)
            {
                if (!await roleManager.RoleExistsAsync(rol))
                {
                    IdentityResult rolResult = await roleManager.CreateAsync(new IdentityRole<int>(rol));

                    if (!rolResult.Succeeded)
                    {
                        throw new Exception("error rol " + rol + " " + string.Join(" ", rolResult.Errors.Select(e => e.Description)));
                    }
                }
            }

            // Cuenta administradora inicial: sale de User Secrets o variables de entorno, sin valores por defecto
            // (ComprobarConfiguracionObligatoria de Program.cs garantiza que existen).
            string usuarioAdmin = configuration.GetValue<string>("Autenticacion:UsuarioAdmin")!;
            string passwordUsuarioAdmin = configuration.GetValue<string>("Autenticacion:PasswordUsuarioAdmin")!;

            IrregularVerbs.Domain.Usuario.Usuario? user = await userManager.FindByNameAsync(usuarioAdmin);
            if (user != null)
            {
                // La cuenta administradora ya existe: no se modifica.
            }
            else
            {
                user = new IrregularVerbs.Domain.Usuario.Usuario(usuarioAdmin, usuarioAdmin, timeProvider.GetLocalNow().DateTime, "Administrador", null);

                // Nace con el email confirmado: con RequireConfirmedAccount activo, si no, la plataforma se quedaría
                // sin ninguna cuenta capaz de iniciar sesión.
                user.EmailConfirmed = true;

                var result = await userManager.CreateAsync(user);
                if (result.Succeeded)
                {
                    // User created successfully

                    // Establecer la contraseña del usuario
                    var passwordResult = await userManager.AddPasswordAsync(user, passwordUsuarioAdmin);
                    if (passwordResult.Succeeded)
                    {
                        var rolAdminResult = await userManager.AddToRoleAsync(user, nameof(IrregularVerbs.Shared.Rol.Administrador));

                        if (!rolAdminResult.Succeeded)
                        {
                            throw new Exception("error rol administrador " + string.Join(" ", rolAdminResult.Errors.Select(e => e.Description)));
                        }
                    }
                    else
                    {
                        // Manejar el error al establecer la contraseña

                        string error = "error contraseña ";

                        foreach (var errordetalle in passwordResult.Errors)
                        {
                            error = error + " " + errordetalle.Description;
                        }

                        throw new Exception(error);
                    }
                }
                else
                {
                    string error = "error usuario ";

                    foreach (var errordetalle in result.Errors)
                    {
                        error = error + " " + errordetalle.Description;
                    }

                    // Handle error
                    throw new Exception(error);
                }
            }

            await CursoPruebasSeed.EjecutarAsync(scope.ServiceProvider, user, cancellationToken);
        }

        /// <summary>
        /// Crea el cliente si no existe y, si existe, sustituye su definición por la del seed (URI, permisos, requisitos,
        /// tipo y nombre visible), para que los cambios de configuración se apliquen sin borrarlo a mano.
        /// </summary>
        private static async Task CrearOActualizarClienteAsync(IOpenIddictApplicationManager manager, OpenIddictApplicationDescriptor descriptor, CancellationToken cancellationToken)
        {
            object? cliente = await manager.FindByClientIdAsync(descriptor.ClientId!, cancellationToken);

            if (cliente is null)
            {
                await manager.CreateAsync(descriptor, cancellationToken);
            }
            else
            {
                await manager.UpdateAsync(cliente, descriptor, cancellationToken);
            }
        }

        public async Task StopAsync(CancellationToken cancellationToken) => await Task.CompletedTask;
    }
}
