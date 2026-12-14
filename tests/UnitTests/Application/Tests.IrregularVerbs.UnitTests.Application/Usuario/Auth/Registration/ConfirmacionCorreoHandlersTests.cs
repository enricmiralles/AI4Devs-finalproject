using System.Text;
using IrregularVerbs.Application.Configuration;
using IrregularVerbs.Application.Interfaces;
using IrregularVerbs.Application.Usuario.Auth.Registration;
using Microsoft.AspNetCore.DataProtection;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.WebUtilities;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using UsuarioDominio = IrregularVerbs.Domain.Usuario.Usuario;

namespace Tests.IrregularVerbs.UnitTests.Application.Usuario.Auth.Registration
{
    /// <summary>
    /// E01-HU17 (spec confirmacion-de-correo): reenvío del correo de confirmación desde la página de cuenta pendiente, estado de
    /// esa página y confirmación del correo con un solo uso.
    /// </summary>
    public class ConfirmacionCorreoHandlersTests
    {
        private const int MinutosEnlace = 30;

        private sealed class RelojDePrueba : TimeProvider
        {
            public DateTimeOffset Ahora { get; set; } = new(2026, 12, 14, 10, 0, 0, TimeSpan.Zero);

            public override DateTimeOffset GetUtcNow() => this.Ahora;
        }

        private readonly UserManager<UsuarioDominio> userManager = Substitute.For<UserManager<UsuarioDominio>>(
            Substitute.For<IUserStore<UsuarioDominio>>(), null, null, null, null, null, null, null, null);

        private readonly IEmailSender<UsuarioDominio> emailSender = Substitute.For<IEmailSender<UsuarioDominio>>();
        private readonly IDireccionPublica direccionPublica = Substitute.For<IDireccionPublica>();
        private readonly TokenCorreoSinConfirmar tokenPagina = new(new EphemeralDataProtectionProvider());
        private readonly RelojDePrueba reloj = new();
        private readonly UsuarioDominio cuenta = new("ana@ejemplo.es", "ana@ejemplo.es", DateTime.UtcNow, "Ana", null) { Id = 7, EmailConfirmed = false };

        // Lo que haría AspNetUserTokens y el sello de seguridad.
        private string? registroVigencia;
        private string sello = "sello-1";

        public ConfirmacionCorreoHandlersTests()
        {
            this.direccionPublica.Base.Returns("https://publica.ejemplo.es");
            this.userManager.FindByIdAsync("7").Returns(this.cuenta);
            this.userManager.GetEmailAsync(this.cuenta).Returns("ana@ejemplo.es");
            this.userManager.IsEmailConfirmedAsync(this.cuenta).Returns(_ => this.cuenta.EmailConfirmed);
            this.userManager.GetSecurityStampAsync(this.cuenta).Returns(_ => this.sello);
            this.userManager.UpdateSecurityStampAsync(this.cuenta).Returns(_ =>
            {
                this.sello += "+";

                return IdentityResult.Success;
            });
            this.userManager.GenerateEmailConfirmationTokenAsync(this.cuenta).Returns("token-de-identity");
            this.userManager.SetAuthenticationTokenAsync(this.cuenta, Arg.Any<string>(), Arg.Any<string>(), Arg.Any<string>()).Returns(llamada =>
            {
                this.registroVigencia = llamada.ArgAt<string>(3);

                return IdentityResult.Success;
            });
            this.userManager.GetAuthenticationTokenAsync(this.cuenta, Arg.Any<string>(), Arg.Any<string>()).Returns(_ => this.registroVigencia);
            this.userManager.RemoveAuthenticationTokenAsync(this.cuenta, Arg.Any<string>(), Arg.Any<string>()).Returns(_ =>
            {
                this.registroVigencia = null;

                return IdentityResult.Success;
            });
            this.userManager.ConfirmEmailAsync(this.cuenta, Arg.Any<string>()).Returns(_ =>
            {
                this.cuenta.EmailConfirmed = true;

                return IdentityResult.Success;
            });
        }

        private string Token => this.tokenPagina.Emitir("7");

        private static IOptions<AutenticacionSettings> Settings()
            => Options.Create(new AutenticacionSettings { ConfirmarEmail = new ConfirmarEmailSettings { MinutosEnlace = MinutosEnlace } });

        private Task<ReenvioConfirmacionResultado> Reenviar(string? token = null)
            => new ReenviarConfirmacionCorreoHandler(this.userManager, this.emailSender, this.direccionPublica, this.tokenPagina, Settings(),
                    this.reloj, Substitute.For<ILogger<ReenviarConfirmacionCorreoHandler>>())
                .Handle(new ReenviarConfirmacionCorreoCommand(token ?? this.Token), CancellationToken.None);

        private Task<CorreoSinConfirmarDto> Consultar(string? token = null)
            => new ObtenerCorreoSinConfirmarHandler(this.userManager, this.tokenPagina, Settings(), this.reloj)
                .Handle(new ObtenerCorreoSinConfirmarQuery(token ?? this.Token), CancellationToken.None);

        private Task<ConfirmEmailResult> Confirmar()
            => new ConfirmEmailHandler(this.userManager)
                .Handle(new ConfirmEmailCommand("7", WebEncoders.Base64UrlEncode(Encoding.UTF8.GetBytes("token-de-identity"))), CancellationToken.None);

        // ---- Reenvío ----

        // R2, CA3, CA9: sin ningún enlace (cuenta anterior a exigir la confirmación) o con el enlace caducado
        [Fact]
        public async Task Sin_enlace_registrado_envia_uno_nuevo_con_sello_nuevo_y_lo_registra()
        {
            var resultado = await this.Reenviar();

            Assert.Equal(ReenvioConfirmacionResultado.Enviado, resultado);
            await this.userManager.Received(1).UpdateSecurityStampAsync(this.cuenta);
            await this.emailSender.Received(1).SendConfirmationLinkAsync(this.cuenta, "ana@ejemplo.es", Arg.Any<string>());
            Assert.NotNull(this.registroVigencia);
        }

        // R4, ADR-T-0006: dirección pública y vuelta a la página de inicio
        [Fact]
        public async Task El_enlace_se_construye_con_la_direccion_publica_y_vuelve_al_inicio()
        {
            await this.Reenviar();

            string enlace = (string)this.emailSender.ReceivedCalls().Single().GetArguments()[2]!;
            Assert.StartsWith("https://publica.ejemplo.es/Account/ConfirmEmail?", System.Net.WebUtility.HtmlDecode(enlace));
            Assert.Contains("returnUrl=%2F", enlace);
        }

        // R3, CA4
        [Fact]
        public async Task Con_un_enlace_vigente_no_envia_nada_ni_renueva_el_sello()
        {
            await this.Reenviar();
            this.reloj.Ahora = this.reloj.Ahora.AddMinutes(MinutosEnlace - 1);

            var resultado = await this.Reenviar();

            Assert.Equal(ReenvioConfirmacionResultado.YaVigente, resultado);
            await this.userManager.Received(1).UpdateSecurityStampAsync(this.cuenta);
            await this.emailSender.Received(1).SendConfirmationLinkAsync(Arg.Any<UsuarioDominio>(), Arg.Any<string>(), Arg.Any<string>());
        }

        [Fact]
        public async Task Con_el_enlace_caducado_envia_otro()
        {
            await this.Reenviar();
            this.reloj.Ahora = this.reloj.Ahora.AddMinutes(MinutosEnlace + 1);

            var resultado = await this.Reenviar();

            Assert.Equal(ReenvioConfirmacionResultado.Enviado, resultado);
            await this.emailSender.Received(2).SendConfirmationLinkAsync(Arg.Any<UsuarioDominio>(), Arg.Any<string>(), Arg.Any<string>());
        }

        // R4: un cambio de correo (sello nuevo) deja sin vigencia el enlace registrado
        [Fact]
        public async Task Si_el_sello_cambia_el_enlace_registrado_ya_no_esta_vigente()
        {
            await this.Reenviar();
            this.sello = "otro-sello";

            var resultado = await this.Reenviar();

            Assert.Equal(ReenvioConfirmacionResultado.Enviado, resultado);
        }

        // R7, CA10
        [Fact]
        public async Task Si_el_correo_no_se_puede_enviar_informa_del_fallo_y_no_deja_un_enlace_vigente()
        {
            this.emailSender.SendConfirmationLinkAsync(Arg.Any<UsuarioDominio>(), Arg.Any<string>(), Arg.Any<string>())
                .Returns(Task.FromException(new InvalidOperationException("SMTP caído")));

            var resultado = await this.Reenviar();

            Assert.Equal(ReenvioConfirmacionResultado.FalloEnvio, resultado);
            Assert.Null(this.registroVigencia);

            // La página sigue ofreciendo enviarlo: el siguiente intento no queda bloqueado por un enlace que nadie recibió.
            this.emailSender.SendConfirmationLinkAsync(Arg.Any<UsuarioDominio>(), Arg.Any<string>(), Arg.Any<string>()).Returns(Task.CompletedTask);
            Assert.Equal(ReenvioConfirmacionResultado.Enviado, await this.Reenviar());
        }

        [Fact]
        public async Task Un_token_no_valido_o_una_cuenta_ya_confirmada_no_envian_nada()
        {
            Assert.Equal(ReenvioConfirmacionResultado.TokenNoValido, await this.Reenviar("manipulado"));

            this.cuenta.EmailConfirmed = true;
            Assert.Equal(ReenvioConfirmacionResultado.YaConfirmado, await this.Reenviar());

            await this.emailSender.DidNotReceive().SendConfirmationLinkAsync(Arg.Any<UsuarioDominio>(), Arg.Any<string>(), Arg.Any<string>());
            await this.userManager.DidNotReceive().UpdateSecurityStampAsync(Arg.Any<UsuarioDominio>());
        }

        // ---- Estado de la página ----

        [Fact]
        public async Task La_pagina_sabe_si_hay_un_enlace_vigente()
        {
            Assert.False((await this.Consultar()).EnlaceVigente);

            await this.Reenviar();
            Assert.True((await this.Consultar()).EnlaceVigente);

            this.reloj.Ahora = this.reloj.Ahora.AddMinutes(MinutosEnlace + 1);
            Assert.False((await this.Consultar()).EnlaceVigente);
        }

        [Fact]
        public async Task Con_un_token_no_valido_la_pagina_no_revela_nada()
        {
            var datos = await this.Consultar("manipulado");

            Assert.False(datos.TokenValido);
            Assert.Null(datos.Email);
            Assert.False(datos.EnlaceVigente);
        }

        // ---- Confirmar ----

        // R5, CA5, CA8: un solo uso
        [Fact]
        public async Task Confirmar_confirma_renueva_el_sello_y_borra_el_registro_del_enlace()
        {
            await this.Reenviar();
            string selloAntes = this.sello;

            var resultado = await this.Confirmar();

            Assert.True(resultado.Succeeded);
            Assert.True(this.cuenta.EmailConfirmed);
            Assert.NotEqual(selloAntes, this.sello);
            Assert.Null(this.registroVigencia);
        }

        [Fact]
        public async Task Si_el_enlace_no_es_valido_no_confirma_ni_toca_el_sello()
        {
            this.userManager.ConfirmEmailAsync(this.cuenta, Arg.Any<string>()).Returns(IdentityResult.Failed(new IdentityError { Code = "InvalidToken" }));

            var resultado = await this.Confirmar();

            Assert.True(resultado.UserFound);
            Assert.False(resultado.Succeeded);
            Assert.False(this.cuenta.EmailConfirmed);
            await this.userManager.DidNotReceive().UpdateSecurityStampAsync(Arg.Any<UsuarioDominio>());
        }

        // RN7: confirmar el correo no reactiva una cuenta inactiva
        [Fact]
        public async Task Confirmar_el_correo_de_una_cuenta_inactiva_no_la_reactiva()
        {
            this.cuenta.Desactivar();

            await this.Confirmar();

            Assert.True(this.cuenta.EmailConfirmed);
            Assert.False(this.cuenta.Activa);
        }

        [Fact]
        public async Task Una_cuenta_inexistente_no_se_encuentra()
        {
            this.userManager.FindByIdAsync("7").Returns((UsuarioDominio?)null);

            var resultado = await this.Confirmar();

            Assert.False(resultado.UserFound);
        }
    }
}
