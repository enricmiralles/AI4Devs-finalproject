using Microsoft.AspNetCore.DataProtection;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using IrregularVerbs.Application.Configuration;
using IrregularVerbs.Application.Usuario.Auth.Login;
using IrregularVerbs.Application.Usuario.Auth.Registration;
using UsuarioDominio = IrregularVerbs.Domain.Usuario.Usuario;

namespace Tests.IrregularVerbs.UnitTests.Application.Usuario.Auth.Login
{
    /// <summary>
    /// E01-HU01: acceso con correo y contraseña. Lo que impide entrar (cuenta inactiva, correo sin confirmar, bloqueo) solo se
    /// muestra con la contraseña correcta y por este orden (RN6); con una incorrecta, siempre el acceso no válido.
    /// </summary>
    public class LoginHandlerTests
    {
        private const string Email = "laura@centro.org";
        private const string Password = "Prueba123";

        private readonly UserManager<UsuarioDominio> userManager = Substitute.For<UserManager<UsuarioDominio>>(
            Substitute.For<IUserStore<UsuarioDominio>>(), null, null, null, null, null, null, null, null);

        private readonly SignInManager<UsuarioDominio> signInManager;
        private readonly UsuarioDominio cuenta = new() { Id = 7, UserName = Email, Email = Email };
        private readonly AutenticacionSettings settings = new() { ConfirmarEmail = new ConfirmarEmailSettings { RequiereConfirmarEmail = true } };

        public LoginHandlerTests()
        {
            this.signInManager = Substitute.For<SignInManager<UsuarioDominio>>(
                this.userManager,
                new HttpContextAccessor { HttpContext = new DefaultHttpContext() },
                Substitute.For<IUserClaimsPrincipalFactory<UsuarioDominio>>(),
                Options.Create(new IdentityOptions()),
                Substitute.For<ILogger<SignInManager<UsuarioDominio>>>(),
                Substitute.For<Microsoft.AspNetCore.Authentication.IAuthenticationSchemeProvider>(),
                Substitute.For<IUserConfirmation<UsuarioDominio>>());

            this.userManager.FindByNameAsync(Email).Returns(this.cuenta);
            this.userManager.CheckPasswordAsync(this.cuenta, Password).Returns(true);
            this.userManager.IsEmailConfirmedAsync(this.cuenta).Returns(true);
            this.userManager.GetUserIdAsync(this.cuenta).Returns("7");
            this.signInManager.PasswordSignInAsync(this.cuenta, Password, Arg.Any<bool>(), true).Returns(SignInResult.Success);
        }

        private Task<LoginResult> Ejecutar(string email = Email, string password = Password, bool recordarme = false)
        {
            var proveedor = new EphemeralDataProtectionProvider();

            return new LoginHandler(
                    this.signInManager, this.userManager, new TokenCorreoSinConfirmar(proveedor), new TokenCambioPassword(proveedor),
                    Options.Create(this.settings))
                .Handle(new LoginCommand(email, password, recordarme), CancellationToken.None);
        }

        private static void AssertAccesoNoValido(LoginResult resultado)
        {
            Assert.False(resultado.Succeeded);
            Assert.False(resultado.RequiresTwoFactor);
            Assert.False(resultado.IsLockedOut);
            Assert.False(resultado.CuentaInactiva);
            Assert.Null(resultado.TokenCorreoSinConfirmar);
            Assert.Null(resultado.TokenCambioPassword);
        }

        private void Bloqueada() => this.userManager.IsLockedOutAsync(this.cuenta).Returns(true);

        private void SinConfirmar() => this.userManager.IsEmailConfirmedAsync(this.cuenta).Returns(false);

        [Fact]
        public async Task Con_la_cuenta_activa_y_la_contrasena_correcta_entra()
        {
            var resultado = await Ejecutar(recordarme: true);

            Assert.True(resultado.Succeeded);
            await this.signInManager.Received(1).PasswordSignInAsync(this.cuenta, Password, true, true);
        }

        // CA2
        [Fact]
        public async Task Con_la_contrasena_incorrecta_no_entra_y_cuenta_el_intento()
        {
            var resultado = await Ejecutar(password: "incorrecta");

            AssertAccesoNoValido(resultado);
            await this.userManager.Received(1).AccessFailedAsync(this.cuenta);
            await this.signInManager.DidNotReceiveWithAnyArgs().PasswordSignInAsync(Arg.Any<UsuarioDominio>(), Arg.Any<string>(), Arg.Any<bool>(), Arg.Any<bool>());
        }

        // CA3
        [Fact]
        public async Task Con_un_correo_sin_cuenta_da_el_mismo_acceso_no_valido()
        {
            this.userManager.FindByNameAsync("nadie@centro.org").Returns((UsuarioDominio?)null);

            AssertAccesoNoValido(await Ejecutar(email: "nadie@centro.org"));
        }

        // CA9
        [Fact]
        public async Task El_correo_se_busca_sin_espacios_al_principio_ni_al_final()
        {
            var resultado = await Ejecutar(email: "  laura@centro.org \t");

            Assert.True(resultado.Succeeded);
            await this.userManager.Received(1).FindByNameAsync(Email);
        }

        // CA5
        [Fact]
        public async Task Una_cuenta_inactiva_con_la_contrasena_correcta_no_entra_y_se_le_dice_que_esta_inactiva()
        {
            this.cuenta.Desactivar();

            var resultado = await Ejecutar();

            Assert.True(resultado.CuentaInactiva);
            Assert.False(resultado.Succeeded);
            await this.signInManager.DidNotReceiveWithAnyArgs().PasswordSignInAsync(Arg.Any<UsuarioDominio>(), Arg.Any<string>(), Arg.Any<bool>(), Arg.Any<bool>());
        }

        // CA13
        [Fact]
        public async Task Una_cuenta_inactiva_con_la_contrasena_incorrecta_da_el_acceso_no_valido_sin_mencionar_que_esta_inactiva()
        {
            this.cuenta.Desactivar();

            AssertAccesoNoValido(await Ejecutar(password: "incorrecta"));
        }

        // CA11
        [Fact]
        public async Task Inactiva_y_bloqueada_con_la_contrasena_correcta_muestra_solo_inactiva()
        {
            this.cuenta.Desactivar();
            this.Bloqueada();

            var resultado = await Ejecutar();

            Assert.True(resultado.CuentaInactiva);
            Assert.False(resultado.IsLockedOut);
        }

        // CA12
        [Fact]
        public async Task Pendiente_de_confirmar_y_bloqueada_con_la_contrasena_correcta_lleva_a_la_pagina_de_pendiente()
        {
            this.SinConfirmar();
            this.Bloqueada();

            var resultado = await Ejecutar();

            Assert.NotNull(resultado.TokenCorreoSinConfirmar);
            Assert.False(resultado.IsLockedOut);
        }

        // CA14
        [Fact]
        public async Task Pendiente_de_confirmar_con_la_contrasena_incorrecta_da_el_acceso_no_valido()
        {
            this.SinConfirmar();

            AssertAccesoNoValido(await Ejecutar(password: "incorrecta"));
        }

        // CA14
        [Fact]
        public async Task Bloqueada_con_la_contrasena_incorrecta_da_el_acceso_no_valido_y_no_cuenta_el_intento()
        {
            this.Bloqueada();

            AssertAccesoNoValido(await Ejecutar(password: "incorrecta"));
            await this.userManager.DidNotReceive().AccessFailedAsync(this.cuenta);
        }

        // CA14: el intento que activa el bloqueo también muestra el acceso no válido, no el bloqueo.
        [Fact]
        public async Task El_intento_incorrecto_que_activa_el_bloqueo_muestra_el_acceso_no_valido()
        {
            this.userManager.IsLockedOutAsync(this.cuenta).Returns(false, true);

            AssertAccesoNoValido(await Ejecutar(password: "incorrecta"));
        }

        [Fact]
        public async Task Bloqueada_con_la_contrasena_correcta_muestra_el_bloqueo()
        {
            this.Bloqueada();

            var resultado = await Ejecutar();

            Assert.True(resultado.IsLockedOut);
            Assert.False(resultado.Succeeded);
        }

        [Fact]
        public async Task Sin_confirmar_el_correo_pero_sin_exigirlo_en_la_instalacion_entra()
        {
            this.settings.ConfirmarEmail.RequiereConfirmarEmail = false;
            this.SinConfirmar();

            Assert.True((await Ejecutar()).Succeeded);
        }

        [Fact]
        public async Task Con_el_cambio_de_contrasena_exigido_no_inicia_la_sesion_y_da_el_token_de_cambio()
        {
            this.cuenta.ExigirCambioPassword();

            var resultado = await Ejecutar();

            Assert.NotNull(resultado.TokenCambioPassword);
            Assert.False(resultado.Succeeded);
            await this.signInManager.DidNotReceiveWithAnyArgs().PasswordSignInAsync(Arg.Any<UsuarioDominio>(), Arg.Any<string>(), Arg.Any<bool>(), Arg.Any<bool>());
        }

        [Fact]
        public async Task Sin_usuarios_locales_no_se_acepta_usuario_y_contrasena()
        {
            this.settings.LocalUsers = false;

            AssertAccesoNoValido(await Ejecutar());
            await this.userManager.DidNotReceiveWithAnyArgs().FindByNameAsync(default!);
        }
    }
}
