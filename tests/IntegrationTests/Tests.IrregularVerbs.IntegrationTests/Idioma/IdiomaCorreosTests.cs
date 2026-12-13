using DireccionPublica = global::IrregularVerbs.Application.Interfaces.IDireccionPublica;
using System.Globalization;
using System.Net;
using IrregularVerbs.Application.Interfaces;
using IrregularVerbs.Infrastructure.AuthMail;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Localization;
using RecursosApp = IrregularVerbs.Idioma.Textos;
using UsuarioDominio = IrregularVerbs.Domain.Usuario.Usuario;

namespace Tests.IrregularVerbs.IntegrationTests.Idioma
{
    /// <summary>
    /// specs/idioma: los correos salen siempre en español, sea cual sea el idioma activo de quien provoca el envío, y el envío
    /// no deja cambiada la cultura del hilo. Los textos esperados se leen del recurso en español, no se escriben en el test.
    /// </summary>
    [Collection(IntegrationCollection.Name)]
    [Trait("Category", "Integration")]
    public class IdiomaCorreosTests(IrregularVerbsWebFactory factory)
    {
        private sealed class ClienteDeCorreoQueCaptura : IEmailClient
        {
            public List<(string Email, string Asunto, string Cuerpo)> Enviados { get; } = [];

            public Task SendEmailAsync(string email, string subject, string htmlMessage)
            {
                Enviados.Add((email, subject, htmlMessage));

                return Task.CompletedTask;
            }
        }

        [Fact]
        public async Task Las_credenciales_del_administrador_salen_en_espanol_con_la_cultura_en_catalan()
        {
            var cliente = new ClienteDeCorreoQueCaptura();
            var localizer = factory.Services.GetRequiredService<IStringLocalizer<RecursosApp>>();
            var configuracion = factory.Services.GetRequiredService<IConfiguration>();
            var sender = new CorreoCredenciales(cliente, localizer, factory.Services.GetRequiredService<DireccionPublica>());
            string url = $"{factory.Services.GetRequiredService<DireccionPublica>().Base.TrimEnd('/')}/Account/Login";

            using (CulturaActiva("ca"))
            {
                await sender.EnviarCuentaCreadaAsync("persona@ejemplo.es", "Ana <b>", "Clave&1", CancellationToken.None);
                await sender.EnviarPasswordRestablecidaAsync("persona@ejemplo.es", "Ana <b>", "Clave&2", CancellationToken.None);

                Assert.Equal("ca", CultureInfo.CurrentUICulture.Name);
            }

            (string, string) Esperado(string claveAsunto, string claveCuerpo, string password) => EnEspanol(() =>
                (localizer[claveAsunto].Value,
                localizer[claveCuerpo, WebUtility.HtmlEncode("Ana <b>"), "persona@ejemplo.es", WebUtility.HtmlEncode(password), WebUtility.HtmlEncode(url)].Value));

            Assert.Equal(2, cliente.Enviados.Count);
            Assert.Equal(Esperado(nameof(global::IrregularVerbs.Idioma.Recursos.Textos.CorreoCuentaCreadaAsunto), nameof(global::IrregularVerbs.Idioma.Recursos.Textos.CorreoCuentaCreadaCuerpo), "Clave&1"), (cliente.Enviados[0].Asunto, cliente.Enviados[0].Cuerpo));
            Assert.Equal(Esperado(nameof(global::IrregularVerbs.Idioma.Recursos.Textos.CorreoPasswordRestablecidaAsunto), nameof(global::IrregularVerbs.Idioma.Recursos.Textos.CorreoPasswordRestablecidaCuerpo), "Clave&2"), (cliente.Enviados[1].Asunto, cliente.Enviados[1].Cuerpo));
        }

        [Fact]
        public async Task Los_correos_de_cuenta_salen_en_espanol_con_la_cultura_en_catalan()
        {
            var cliente = new ClienteDeCorreoQueCaptura();
            var localizer = factory.Services.GetRequiredService<IStringLocalizer<RecursosApp>>();
            var sender = new IdentityEmailSender(cliente, localizer);
            var usuario = new UsuarioDominio("a@ejemplo.es", "a@ejemplo.es", DateTime.UtcNow, "", null);

            using (CulturaActiva("ca"))
            {
                await sender.SendConfirmationLinkAsync(usuario, usuario.Email!, "https://localhost/confirmar?x=1&amp;y=2");
                await sender.SendPasswordResetLinkAsync(usuario, usuario.Email!, "https://localhost/restablecer?x=1&amp;y=2");
                await sender.SendPasswordResetCodeAsync(usuario, usuario.Email!, "CODIGO-123");

                Assert.Equal("ca", CultureInfo.CurrentUICulture.Name);
            }

            (string, string) Esperado(string claveAsunto, string claveCuerpo, string valor) => EnEspanol(() =>
                (localizer[claveAsunto].Value, localizer[claveCuerpo, valor].Value));

            Assert.Equal(3, cliente.Enviados.Count);
            Assert.Equal(Esperado(nameof(global::IrregularVerbs.Idioma.Recursos.Textos.CorreoConfirmarEmailAsunto), nameof(global::IrregularVerbs.Idioma.Recursos.Textos.CorreoConfirmarEmailCuerpo), "https://localhost/confirmar?x=1&amp;y=2"), (cliente.Enviados[0].Asunto, cliente.Enviados[0].Cuerpo));
            Assert.Equal(Esperado(nameof(global::IrregularVerbs.Idioma.Recursos.Textos.CorreoRestablecerEnlaceAsunto), nameof(global::IrregularVerbs.Idioma.Recursos.Textos.CorreoRestablecerEnlaceCuerpo), "https://localhost/restablecer?x=1&amp;y=2"), (cliente.Enviados[1].Asunto, cliente.Enviados[1].Cuerpo));
            Assert.Equal(Esperado(nameof(global::IrregularVerbs.Idioma.Recursos.Textos.CorreoRestablecerCodigoAsunto), nameof(global::IrregularVerbs.Idioma.Recursos.Textos.CorreoRestablecerCodigoCuerpo), "CODIGO-123"), (cliente.Enviados[2].Asunto, cliente.Enviados[2].Cuerpo));
        }

        /// <summary>Fija la cultura del hilo (de formato y de interfaz) y la restaura al salir.</summary>
        private static IDisposable CulturaActiva(string cultura)
        {
            var anterior = (CultureInfo.CurrentCulture, CultureInfo.CurrentUICulture);
            CultureInfo.CurrentCulture = CultureInfo.CurrentUICulture = new CultureInfo(cultura);

            return new Restaurar(() => (CultureInfo.CurrentCulture, CultureInfo.CurrentUICulture) = anterior);
        }

        private static (string, string) EnEspanol(Func<(string, string)> leer)
        {
            using (CulturaActiva("es"))
            {
                return leer();
            }
        }

        private sealed class Restaurar(Action accion) : IDisposable
        {
            public void Dispose() => accion();
        }
    }
}
