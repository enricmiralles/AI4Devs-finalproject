using System.Globalization;
using System.Net;
using IrregularVerbs.Shared;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.DependencyInjection;
using Tests.IrregularVerbs.IntegrationTests.Support;
using Auth = IrregularVerbs.Idioma.Recursos.Auth;
using UsuarioDominio = IrregularVerbs.Domain.Usuario.Usuario;

namespace Tests.IrregularVerbs.IntegrationTests.Cuentas
{
    /// <summary>
    /// E01-HU17 (spec confirmacion-de-correo): página de cuenta pendiente (reenvío solo sin enlace vigente), enlace de
    /// confirmación (botón, un solo uso, un solo enlace vigente, caducidad) y cuentas que no pasan por ahí.
    /// </summary>
    [Collection(IntegrationCollection.Name)]
    [Trait("Category", "Integration")]
    public class ConfirmacionCorreoTests(IrregularVerbsWebFactory factory)
    {
        private const string FormularioReenvio = "reenviar-confirmacion";
        private const string FormularioConfirmar = "confirmar-correo";

        private async Task<(HttpClient Cliente, string Pagina, string Email, int Id)> CuentaPendienteEnSuPaginaAsync(string prefijo)
        {
            string email = TestApp.EmailUnico(prefijo);
            int id = await factory.CrearCuentaAsync(email, emailConfirmado: false);
            var cliente = factory.CrearCliente();
            var login = await cliente.EnviarFormularioAsync("/Account/Login", new Dictionary<string, string>
            {
                ["Input.Email"] = email,
                ["Input.Password"] = TestApp.PasswordPorDefecto,
                ["Input.RememberMe"] = "false",
            });
            Assert.Equal(HttpStatusCode.Redirect, login.StatusCode);
            string pagina = login.Headers.Location!.OriginalString;
            Assert.Contains("Account/CorreoSinConfirmar", pagina);

            return (cliente, pagina, email, id);
        }

        /// <summary>Texto de <c>Auth</c> en español, el idioma por defecto de la app (no depende de la cultura del equipo).</summary>
        private static string TextoAuth(string clave)
            => WebUtility.HtmlDecode(Auth.ResourceManager.GetString(clave, CultureInfo.GetCultureInfo("es"))!);

        private static async Task<string> HtmlAsync(HttpClient cliente, string pagina)
            => WebUtility.HtmlDecode(await cliente.GetStringAsync(pagina));

        private static Task<HttpResponseMessage> PedirReenvioAsync(HttpClient cliente, string pagina)
            => cliente.EnviarFormularioAsync(pagina, new Dictionary<string, string> { ["_handler"] = FormularioReenvio });

        private async Task<T> ConReloj<T>(TimeSpan avance, Func<Task<T>> accion)
        {
            DateTimeOffset ahora = factory.Reloj.GetUtcNow();
            try
            {
                factory.Reloj.SetUtcNow(ahora + avance);

                return await accion();
            }
            finally
            {
                factory.Reloj.SetUtcNow(ahora);
            }
        }

        private async Task<bool> ConfirmadoAsync(int id)
        {
            using var scope = factory.Services.CreateScope();
            var userManager = scope.ServiceProvider.GetRequiredService<UserManager<UsuarioDominio>>();

            return await userManager.IsEmailConfirmedAsync((await userManager.FindByIdAsync(id.ToString()))!);
        }

        // R2, CA3, CA9: sin ningún enlace enviado (cuenta anterior a exigir la confirmación) la página ofrece enviarlo
        [Fact]
        public async Task Sin_enlace_vigente_la_pagina_ofrece_enviarlo_y_al_pedirlo_llega_un_correo()
        {
            var (cliente, pagina, email, _) = await CuentaPendienteEnSuPaginaAsync("sin-enlace");
            using var _ = cliente;

            Assert.Contains(FormularioReenvio, await HtmlAsync(cliente, pagina));
            Assert.Empty(factory.Correo.EnviadosA(email));

            Assert.Equal(HttpStatusCode.OK, (await PedirReenvioAsync(cliente, pagina)).StatusCode);

            Assert.Single(factory.Correo.EnviadosA(email), c => c.Tipo == CorreoDePrueba.Confirmacion);
        }

        // R3, CA4: con el enlace vigente no se ofrece reenviarlo y, aunque se fuerce, no se envía otro
        [Fact]
        public async Task Con_un_enlace_vigente_no_se_ofrece_reenviarlo_ni_se_envia_otro()
        {
            var (cliente, pagina, email, _) = await CuentaPendienteEnSuPaginaAsync("vigente");
            using var _ = cliente;
            await PedirReenvioAsync(cliente, pagina);

            Assert.DoesNotContain(FormularioReenvio, await HtmlAsync(cliente, pagina));

            await PedirReenvioAsync(cliente, pagina);

            Assert.Single(factory.Correo.EnviadosA(email), c => c.Tipo == CorreoDePrueba.Confirmacion);
        }

        // CA3: caducado el enlace se ofrece otro, y el anterior deja de valer (R4)
        [Fact]
        public async Task Con_el_enlace_caducado_se_ofrece_otro_y_el_anterior_deja_de_valer()
        {
            var (cliente, pagina, email, id) = await CuentaPendienteEnSuPaginaAsync("caducado");
            using var _ = cliente;
            await PedirReenvioAsync(cliente, pagina);
            string primero = factory.Correo.UltimoEnlaceDeConfirmacion(email);

            await ConReloj(TimeSpan.FromMinutes(31), async () =>
            {
                Assert.Contains(FormularioReenvio, await HtmlAsync(cliente, pagina));
                await PedirReenvioAsync(cliente, pagina);

                return true;
            });

            string segundo = factory.Correo.UltimoEnlaceDeConfirmacion(email);
            Assert.NotEqual(primero, segundo);
            await cliente.ConfirmarCorreoAsync(primero);
            Assert.False(await ConfirmadoAsync(id));
            await cliente.ConfirmarCorreoAsync(segundo);
            Assert.True(await ConfirmadoAsync(id));
        }

        // R4, CA8: el enlace caduca pasado un tiempo
        [Fact]
        public async Task Un_enlace_caducado_no_confirma_el_correo()
        {
            var (cliente, pagina, email, id) = await CuentaPendienteEnSuPaginaAsync("enlace-caduca");
            using var _ = cliente;
            await PedirReenvioAsync(cliente, pagina);
            string enlace = factory.Correo.UltimoEnlaceDeConfirmacion(email);

            var respuesta = await ConReloj(TimeSpan.FromMinutes(31), () => cliente.ConfirmarCorreoAsync(enlace));

            Assert.Contains(TextoAuth("ErrorConfirmingEmail"), WebUtility.HtmlDecode(await respuesta.Content.ReadAsStringAsync()));
            Assert.False(await ConfirmadoAsync(id));
        }

        // CA8: un enlace usado deja de valer
        [Fact]
        public async Task Un_enlace_ya_usado_da_enlace_no_valido()
        {
            var (cliente, pagina, email, id) = await CuentaPendienteEnSuPaginaAsync("enlace-usado");
            using var _ = cliente;
            await PedirReenvioAsync(cliente, pagina);
            string enlace = factory.Correo.UltimoEnlaceDeConfirmacion(email);
            await cliente.ConfirmarCorreoAsync(enlace);
            Assert.True(await ConfirmadoAsync(id));

            var segunda = await cliente.ConfirmarCorreoAsync(enlace);

            Assert.Contains(TextoAuth("ErrorConfirmingEmail"), WebUtility.HtmlDecode(await segunda.Content.ReadAsStringAsync()));
        }

        // R5, CA7: abrir el enlace no confirma; solo el botón
        [Fact]
        public async Task Abrir_el_enlace_muestra_un_boton_y_no_confirma_el_correo()
        {
            var (cliente, pagina, email, id) = await CuentaPendienteEnSuPaginaAsync("solo-abrir");
            using var _ = cliente;
            await PedirReenvioAsync(cliente, pagina);
            string enlace = factory.Correo.UltimoEnlaceDeConfirmacion(email);

            var abierto = await cliente.GetAsync(enlace);
            string html = WebUtility.HtmlDecode(await abierto.Content.ReadAsStringAsync());

            Assert.Equal(HttpStatusCode.OK, abierto.StatusCode);
            Assert.Contains(FormularioConfirmar, html);
            Assert.DoesNotContain(TextoAuth("ThankYouForConfirmingEmail"), html);
            Assert.False(await ConfirmadoAsync(id));
            Assert.False(await cliente.IntentarIniciarSesionAsync(email));
        }

        // R5, CA5: pulsar el botón confirma y la persona puede entrar
        [Fact]
        public async Task Pulsar_el_boton_confirma_el_correo_y_permite_entrar()
        {
            var (cliente, pagina, email, id) = await CuentaPendienteEnSuPaginaAsync("pulsar");
            using var _ = cliente;
            await PedirReenvioAsync(cliente, pagina);

            var respuesta = await cliente.ConfirmarCorreoAsync(factory.Correo.UltimoEnlaceDeConfirmacion(email));

            Assert.Contains(TextoAuth("ThankYouForConfirmingEmail"), WebUtility.HtmlDecode(await respuesta.Content.ReadAsStringAsync()));
            Assert.True(await ConfirmadoAsync(id));
            Assert.True(await cliente.IntentarIniciarSesionAsync(email));
        }

        // RN7: confirmar el correo no reactiva una cuenta inactiva
        [Fact]
        public async Task Confirmar_el_correo_de_una_cuenta_inactiva_no_la_reactiva()
        {
            string emailAdmin = TestApp.EmailUnico("admin-hu17");
            await factory.CrearCuentaAsync(emailAdmin, roles: nameof(Rol.Administrador));
            using var admin = await factory.IniciarSesionAsync(emailAdmin);
            string email = TestApp.EmailUnico("inactiva-pendiente");
            int id = await factory.CrearCuentaAsync(email, emailConfirmado: false);
            Assert.Equal(HttpStatusCode.OK, (await admin.PostAsync($"/api/usuarios/{id}/desactivacion", null)).StatusCode);
            Assert.Equal(HttpStatusCode.OK, (await admin.PostAsync($"/api/usuarios/{id}/confirmacion-correo", null)).StatusCode);
            using var cliente = factory.CrearCliente();

            await cliente.ConfirmarCorreoAsync(factory.Correo.UltimoEnlaceDeConfirmacion(email));

            Assert.True(await ConfirmadoAsync(id));
            using var scope = factory.Services.CreateScope();
            var userManager = scope.ServiceProvider.GetRequiredService<UserManager<UsuarioDominio>>();
            Assert.False((await userManager.FindByIdAsync(id.ToString()))!.Activa);
            Assert.False(await cliente.IntentarIniciarSesionAsync(email));
        }

        // RN3: una cuenta inactiva y pendiente ve el mensaje de cuenta inactiva, no la página de cuenta pendiente
        [Fact]
        public async Task Una_cuenta_inactiva_y_pendiente_no_llega_a_la_pagina_de_cuenta_pendiente()
        {
            string emailAdmin = TestApp.EmailUnico("admin-hu17b");
            await factory.CrearCuentaAsync(emailAdmin, roles: nameof(Rol.Administrador));
            using var admin = await factory.IniciarSesionAsync(emailAdmin);
            string email = TestApp.EmailUnico("inactiva-login");
            int id = await factory.CrearCuentaAsync(email, emailConfirmado: false);
            await admin.PostAsync($"/api/usuarios/{id}/desactivacion", null);
            using var cliente = factory.CrearCliente();

            var login = await cliente.EnviarFormularioAsync("/Account/Login", new Dictionary<string, string>
            {
                ["Input.Email"] = email,
                ["Input.Password"] = TestApp.PasswordPorDefecto,
                ["Input.RememberMe"] = "false",
            });

            Assert.DoesNotContain("CorreoSinConfirmar", login.Headers.Location?.OriginalString ?? string.Empty);
        }

        // CA11, RN5: el administrador inicial nace confirmado
        [Fact]
        public async Task El_administrador_inicial_entra_sin_pasar_por_la_pagina_de_cuenta_pendiente()
        {
            using var cliente = factory.CrearCliente();

            Assert.True(await cliente.IntentarIniciarSesionAsync(
                IrregularVerbsWebFactory.EmailAdministradorInicial, IrregularVerbsWebFactory.PasswordAdministradorInicial));
        }

        // Configuración: la duración del enlace debe ser mayor que cero
        [Fact]
        public void Una_duracion_del_enlace_de_cero_minutos_impide_arrancar()
        {
            using var app = factory.WithWebHostBuilder(b => b.UseSetting("Autenticacion:ConfirmarEmail:MinutosEnlace", "0"));

            var error = Assert.ThrowsAny<Exception>(() => app.CreateClient());

            Assert.Contains("Autenticacion:ConfirmarEmail:MinutosEnlace", error.GetBaseException().Message);
        }
    }
}
