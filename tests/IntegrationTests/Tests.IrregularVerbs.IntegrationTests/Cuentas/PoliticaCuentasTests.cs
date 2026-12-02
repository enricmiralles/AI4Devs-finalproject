using System.Net;
using System.Security.Claims;
using IrregularVerbs.Application.Usuario.Auth.ManageEmail;
using MediatR;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Tests.IrregularVerbs.IntegrationTests.Support;
using UsuarioDominio = IrregularVerbs.Domain.Usuario.Usuario;

namespace Tests.IrregularVerbs.IntegrationTests.Cuentas
{
    /// <summary>specs/politica-cuentas: acceso solo con email confirmado y emails únicos.</summary>
    [Collection(IntegrationCollection.Name)]
    [Trait("Category", "Integration")]
    public class PoliticaCuentasTests(IrregularVerbsWebFactory factory)
    {
        [Fact]
        public async Task Una_cuenta_con_el_email_sin_confirmar_no_puede_iniciar_sesion()
        {
            string email = TestApp.EmailUnico("sinconfirmar");
            await factory.CrearCuentaAsync(email, emailConfirmado: false);
            using var cliente = factory.CrearCliente();

            Assert.False(await cliente.IntentarIniciarSesionAsync(email));
            Assert.Equal(HttpStatusCode.Unauthorized, (await cliente.GetAsync("/api/mi-cuenta")).StatusCode);
        }

        [Fact]
        public async Task Una_cuenta_con_el_email_confirmado_inicia_sesion()
        {
            string email = TestApp.EmailUnico("confirmada");
            await factory.CrearCuentaAsync(email, emailConfirmado: true);
            using var cliente = factory.CrearCliente();

            Assert.True(await cliente.IntentarIniciarSesionAsync(email));
            Assert.Equal(HttpStatusCode.OK, (await cliente.GetAsync("/api/mi-cuenta")).StatusCode);
        }

        [Fact]
        public async Task Registrarse_con_email_y_contrasena_lleva_al_mensaje_de_confirmacion_y_no_inicia_sesion()
        {
            string email = TestApp.EmailUnico("registro");
            using var cliente = factory.CrearCliente();

            var respuesta = await cliente.EnviarFormularioAsync("/Account/Register", new Dictionary<string, string>
            {
                ["Input.Email"] = email,
                ["Input.Password"] = TestApp.PasswordPorDefecto,
                ["Input.ConfirmPassword"] = TestApp.PasswordPorDefecto,
            });

            Assert.Equal(HttpStatusCode.Redirect, respuesta.StatusCode);
            Assert.Contains("RegisterConfirmation", respuesta.Headers.Location?.OriginalString);

            // La cuenta existe, sin confirmar, y no hay sesión iniciada.
            using (var scope = factory.Services.CreateScope())
            {
                var cuenta = await scope.ServiceProvider.GetRequiredService<UserManager<UsuarioDominio>>().FindByEmailAsync(email);
                Assert.NotNull(cuenta);
                Assert.False(cuenta!.EmailConfirmed);
            }

            Assert.Equal(HttpStatusCode.Unauthorized, (await cliente.GetAsync("/api/mi-cuenta")).StatusCode);
            Assert.False(await cliente.IntentarIniciarSesionAsync(email, TestApp.PasswordPorDefecto));
        }

        [Fact]
        public async Task El_registro_envia_el_enlace_por_correo_sin_ofrecer_autoconfirmar_y_al_abrirlo_ya_puede_iniciar_sesion()
        {
            string email = TestApp.EmailUnico("registroconfirmado");
            using var cliente = factory.CrearCliente();

            var registro = await cliente.EnviarFormularioAsync("/Account/Register", new Dictionary<string, string>
            {
                ["Input.Email"] = email,
                ["Input.Password"] = TestApp.PasswordPorDefecto,
                ["Input.ConfirmPassword"] = TestApp.PasswordPorDefecto,
            });
            Assert.Equal(HttpStatusCode.Redirect, registro.StatusCode);

            // La página de confirmación solo pide revisar el correo: nunca enseña el enlace para confirmar sin abrirlo.
            string html = await (await cliente.GetAsync(registro.Headers.Location!)).Content.ReadAsStringAsync();
            Assert.DoesNotContain("Account/ConfirmEmail", html);

            Assert.False(await cliente.IntentarIniciarSesionAsync(email, TestApp.PasswordPorDefecto));

            var confirmacion = await cliente.GetAsync(factory.Correo.UltimoEnlaceDeConfirmacion(email));
            Assert.Equal(HttpStatusCode.OK, confirmacion.StatusCode);
            // Registro sin otra operación que retomar: "Continuar" lleva a la página de inicio.
            Assert.Contains("href=\"https://localhost/\"", await confirmacion.Content.ReadAsStringAsync());

            Assert.True(await cliente.IntentarIniciarSesionAsync(email, TestApp.PasswordPorDefecto));
            Assert.Equal(HttpStatusCode.OK, (await cliente.GetAsync("/api/mi-cuenta")).StatusCode);
        }

        [Fact]
        public async Task Registrarse_con_un_email_ya_usado_se_rechaza_sin_distinguir_mayusculas()
        {
            string email = TestApp.EmailUnico("existente");
            await factory.CrearCuentaAsync(email);
            using var cliente = factory.CrearCliente();

            var respuesta = await cliente.EnviarFormularioAsync("/Account/Register", new Dictionary<string, string>
            {
                ["Input.Email"] = email.ToUpperInvariant(),
                ["Input.Password"] = TestApp.PasswordPorDefecto,
                ["Input.ConfirmPassword"] = TestApp.PasswordPorDefecto,
            });

            // No avanza a la confirmación: vuelve a mostrar el formulario con el error.
            Assert.NotEqual(HttpStatusCode.Redirect, respuesta.StatusCode);

            using var scope = factory.Services.CreateScope();
            var userManager = scope.ServiceProvider.GetRequiredService<UserManager<UsuarioDominio>>();
            Assert.Equal(1, await userManager.Users.CountAsync(u => u.NormalizedEmail == email.ToUpperInvariant()));
        }

        [Fact]
        public async Task Solicitar_el_cambio_a_un_email_que_ya_es_de_otra_cuenta_se_rechaza_sin_distinguir_mayusculas_y_mantiene_el_actual()
        {
            string emailActual = TestApp.EmailUnico("actual");
            string emailOcupado = TestApp.EmailUnico("ocupado");
            int id = await factory.CrearCuentaAsync(emailActual);
            await factory.CrearCuentaAsync(emailOcupado);

            using var scope = factory.Services.CreateScope();
            var mediator = scope.ServiceProvider.GetRequiredService<IMediator>();
            var usuario = new ClaimsPrincipal(new ClaimsIdentity([new Claim(ClaimTypes.NameIdentifier, id.ToString())], "Prueba"));

            var resultado = await mediator.Send(new ChangeEmailRequestCommand(usuario, emailOcupado.ToUpperInvariant()));

            Assert.True(resultado.UserFound);
            Assert.True(resultado.EmailInUse);
            Assert.False(resultado.Unchanged);

            var userManager = scope.ServiceProvider.GetRequiredService<UserManager<UsuarioDominio>>();
            Assert.Equal(emailActual, (await userManager.FindByIdAsync(id.ToString()))!.Email);
        }

        [Fact]
        public async Task La_unicidad_de_email_tambien_se_aplica_al_crear_cuentas_directamente()
        {
            string email = TestApp.EmailUnico("duplicada");
            await factory.CrearCuentaAsync(email);

            // Mismo email con otro nombre de usuario: lo rechaza RequireUniqueEmail, no la unicidad del nombre de usuario.
            using var scope = factory.Services.CreateScope();
            var userManager = scope.ServiceProvider.GetRequiredService<UserManager<UsuarioDominio>>();
            var duplicada = new UsuarioDominio("otro-usuario", email.ToUpperInvariant(), DateTime.UtcNow, "", null, "");

            var resultado = await userManager.CreateAsync(duplicada, TestApp.PasswordPorDefecto);

            Assert.False(resultado.Succeeded);
            Assert.Contains(resultado.Errors, e => e.Code == "DuplicateEmail");
        }

        [Fact]
        public async Task Una_contrasena_de_menos_de_6_caracteres_se_rechaza_tambien_fuera_de_los_formularios()
        {
            // E1 RF-07.5 / E1.37: la política de Identity exige los mismos 6 caracteres que los formularios.
            using var scope = factory.Services.CreateScope();
            var userManager = scope.ServiceProvider.GetRequiredService<UserManager<UsuarioDominio>>();
            string email = TestApp.EmailUnico("corta");

            var corta = await userManager.CreateAsync(new UsuarioDominio(email, email, DateTime.UtcNow, "", null, ""), "abcde");
            var minima = await userManager.CreateAsync(new UsuarioDominio($"min-{email}", $"min-{email}", DateTime.UtcNow, "", null, ""), "abcdef");

            Assert.Contains(corta.Errors, e => e.Code == "PasswordTooShort");
            Assert.True(minima.Succeeded);
        }
    }
}
