using System.Net;
using System.Security.Claims;
using IrregularVerbs.Application.Usuario.Auth.Login;
using IrregularVerbs.Application.Usuario.Auth.ManageExternalLogins;
using IrregularVerbs.Application.Usuario.Auth.Registration;
using MediatR;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.Extensions.DependencyInjection;
using Tests.IrregularVerbs.IntegrationTests.Support;
using UsuarioDominio = IrregularVerbs.Domain.Usuario.Usuario;

namespace Tests.IrregularVerbs.IntegrationTests.Cuentas
{
    /// <summary>
    /// Autenticacion:LocalUsers y Autenticacion:UserRegistration. Cada test levanta otra instancia de la app sobre la misma
    /// base de datos con la configuración que necesita.
    /// </summary>
    [Collection(IntegrationCollection.Name)]
    [Trait("Category", "Integration")]
    public class UsuariosLocalesYRegistroTests(IrregularVerbsWebFactory factory)
    {
        // Sin usuarios locales la app exige un proveedor externo: appsettings.json ya no trae ninguno (sin secretos),
        // así que el test configura uno ficticio. No se llega a contactar con Microsoft.
        private WebApplicationFactory<Program> SinUsuariosLocales() =>
            factory.WithWebHostBuilder(b => b
                .UseSetting("Autenticacion:LocalUsers", "false")
                .UseSetting("Microsoft:Authentication:ClientId", "00000000-0000-0000-0000-000000000000")
                .UseSetting("Microsoft:Authentication:ClientSecret", "secreto-de-prueba")
                .UseSetting("Microsoft:Authentication:TenantID", "common")
                .UseSetting("Microsoft:Authentication:RedirectURL", "https://localhost:7087/callback/login/microsoft"));

        private WebApplicationFactory<Program> SinRegistro() =>
            factory.WithWebHostBuilder(b => b.UseSetting("Autenticacion:UserRegistration", "false"));

        [Fact]
        public async Task Sin_usuarios_locales_el_inicio_de_sesion_solo_ofrece_proveedores_externos()
        {
            using var app = SinUsuariosLocales();
            using var cliente = app.CrearCliente();

            string html = await (await cliente.GetAsync("/Account/Login")).Content.ReadAsStringAsync();

            Assert.DoesNotContain("Input.Password", html);
            Assert.DoesNotContain("Account/Register", html);
            Assert.DoesNotContain("Account/ForgotPassword", html);
        }

        // El login solo ofrece los proveedores de ProveedoresLoginExterno cuyo ClientId está configurado, no todos los esquemas.
        [Fact]
        public async Task El_inicio_de_sesion_solo_ofrece_los_proveedores_externos_configurados()
        {
            using var app = SinUsuariosLocales();
            using var cliente = app.CrearCliente();

            string html = await (await cliente.GetAsync("/Account/Login")).Content.ReadAsStringAsync();

            Assert.Contains("value=\"Microsoft\"", html);
            Assert.DoesNotContain("value=\"Google\"", html);
        }

        [Theory]
        [InlineData("/Account/Register")]
        [InlineData("/Account/RegisterConfirmation?email=x@ejemplo.es")]
        [InlineData("/Account/ForgotPassword")]
        [InlineData("/Account/ResetPassword?code=abc")]
        [InlineData("/Account/LoginWith2fa")]
        [InlineData("/Account/LoginWithRecoveryCode")]
        [InlineData("/Account/CorreoSinConfirmar?t=abc")]
        public async Task Sin_usuarios_locales_las_paginas_de_acceso_local_redirigen_al_inicio_de_sesion(string ruta)
        {
            using var app = SinUsuariosLocales();
            using var cliente = app.CrearCliente();

            var respuesta = await cliente.GetAsync(ruta);

            Assert.Equal(HttpStatusCode.Redirect, respuesta.StatusCode);
            Assert.Equal("/Account/Login", respuesta.Headers.Location?.OriginalString);
        }

        [Theory]
        [InlineData("/Account/Manage/ChangePassword")]
        [InlineData("/Account/Manage/SetPassword")]
        [InlineData("/Account/Manage/TwoFactorAuthentication")]
        [InlineData("/Account/Manage/EnableAuthenticator")]
        public async Task Sin_usuarios_locales_las_paginas_de_contrasena_y_2fa_responden_404(string ruta)
        {
            using var app = SinUsuariosLocales();
            using var cliente = app.CrearCliente();

            Assert.Equal(HttpStatusCode.NotFound, (await cliente.GetAsync(ruta)).StatusCode);
        }

        [Fact]
        public async Task Sin_usuarios_locales_no_se_acepta_usuario_y_contrasena_ni_siquiera_llamando_al_command()
        {
            string email = TestApp.EmailUnico("sinlocales");
            await factory.CrearCuentaAsync(email);
            using var app = SinUsuariosLocales();
            using var scope = app.Services.CreateScope();

            var resultado = await scope.ServiceProvider.GetRequiredService<IMediator>()
                .Send(new LoginCommand(email, TestApp.PasswordPorDefecto, false));

            Assert.False(resultado.Succeeded);
        }

        [Fact]
        public async Task Sin_usuarios_locales_no_se_puede_quitar_el_unico_proveedor_aunque_la_cuenta_tenga_contrasena()
        {
            string email = TestApp.EmailUnico("ultimovinculo");
            int id = await factory.CrearCuentaAsync(email);
            await VincularProveedorAsync(id);
            var usuario = new ClaimsPrincipal(new ClaimsIdentity([new Claim(ClaimTypes.NameIdentifier, id.ToString())], "Prueba"));

            using var app = SinUsuariosLocales();
            using (var scope = app.Services.CreateScope())
            {
                var mediator = scope.ServiceProvider.GetRequiredService<IMediator>();
                Assert.False((await mediator.Send(new GetExternalLoginsQuery(usuario)))!.ShowRemoveButton);
                Assert.False((await mediator.Send(new RemoveExternalLoginCommand(usuario, "Microsoft", $"clave-{id}"))).Succeeded);
            }

            // Con usuarios locales, la contraseña sirve para entrar y el vínculo se puede quitar.
            using (var scope = factory.Services.CreateScope())
            {
                var mediator = scope.ServiceProvider.GetRequiredService<IMediator>();
                Assert.True((await mediator.Send(new GetExternalLoginsQuery(usuario)))!.ShowRemoveButton);
            }
        }

        [Fact]
        public void Sin_usuarios_locales_ni_proveedores_externos_la_app_no_arranca()
        {
            using var app = factory.WithWebHostBuilder(b => b
                .UseSetting("Autenticacion:LocalUsers", "false")
                .UseSetting("Microsoft:Authentication:ClientId", "")
                .UseSetting("Google:Authentication:ClientId", ""));

            var error = Assert.ThrowsAny<Exception>(() => app.CreateClient());

            Assert.Contains("LocalUsers", error.GetBaseException().Message);
        }

        [Theory]
        [InlineData("/Account/Register")]
        [InlineData("/Account/RegisterConfirmation?email=x@ejemplo.es")]
        public async Task Sin_registro_las_paginas_de_registro_dan_error_404(string ruta)
        {
            using var app = SinRegistro();
            using var cliente = app.CrearCliente();

            Assert.Equal(HttpStatusCode.NotFound, (await cliente.GetAsync(ruta)).StatusCode);
            Assert.Equal(HttpStatusCode.NotFound, (await cliente.PostAsync(ruta, new FormUrlEncodedContent([]))).StatusCode);
        }

        [Fact]
        public async Task Sin_registro_el_inicio_de_sesion_no_ofrece_registrarse_pero_si_entrar()
        {
            string email = TestApp.EmailUnico("sinregistro");
            await factory.CrearCuentaAsync(email);
            using var app = SinRegistro();
            using var cliente = app.CrearCliente();

            string html = await (await cliente.GetAsync("/Account/Login")).Content.ReadAsStringAsync();

            Assert.DoesNotContain("Account/Register", html);
            Assert.Contains("Input.Password", html);
            Assert.True(await cliente.IntentarIniciarSesionAsync(email));
        }

        [Fact]
        public async Task Sin_registro_los_commands_de_alta_dan_error()
        {
            using var app = SinRegistro();
            using var scope = app.Services.CreateScope();
            var mediator = scope.ServiceProvider.GetRequiredService<IMediator>();
            string email = TestApp.EmailUnico("altabloqueada");

            Assert.False((await mediator.Send(new RegisterUserCommand(email, TestApp.PasswordPorDefecto, null))).Succeeded);
            Assert.False((await mediator.Send(new CompleteExternalRegistrationCommand())).Succeeded);
            Assert.Null(await scope.ServiceProvider.GetRequiredService<UserManager<UsuarioDominio>>().FindByEmailAsync(email));
        }

        private async Task VincularProveedorAsync(int id)
        {
            using var scope = factory.Services.CreateScope();
            var userManager = scope.ServiceProvider.GetRequiredService<UserManager<UsuarioDominio>>();
            var cuenta = (await userManager.FindByIdAsync(id.ToString()))!;

            Assert.True((await userManager.AddLoginAsync(cuenta, new UserLoginInfo("Microsoft", $"clave-{id}", "Microsoft"))).Succeeded);
        }
    }
}
