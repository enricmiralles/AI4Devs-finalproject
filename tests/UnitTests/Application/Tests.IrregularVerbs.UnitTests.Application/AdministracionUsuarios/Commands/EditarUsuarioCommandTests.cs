using IrregularVerbs.Application.AdministracionUsuarios.Commands;
using IrregularVerbs.Application.Configuration;
using IrregularVerbs.Application.Interfaces;
using IrregularVerbs.DTO.Usuarios;
using IrregularVerbs.Shared.Exceptions;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using UsuarioDominio = IrregularVerbs.Domain.Usuario.Usuario;

namespace Tests.IrregularVerbs.UnitTests.Application.AdministracionUsuarios.Commands
{
    /// <summary>E01-HU14: corrección de nombre, apellidos y correo por el Administrador (los perfiles, en <c>EditarUsuarioPerfilesTests</c>).</summary>
    public class EditarUsuarioCommandTests
    {
        private readonly UserManager<UsuarioDominio> userManager = Substitute.For<UserManager<UsuarioDominio>>(
            Substitute.For<IUserStore<UsuarioDominio>>(), null, null, null, null, null, null, null, null);

        private readonly ICurrentUser currentUser = Substitute.For<ICurrentUser>();
        private readonly IEmailSender<UsuarioDominio> emailSender = Substitute.For<IEmailSender<UsuarioDominio>>();
        private readonly IDireccionPublica direccionPublica = Substitute.For<IDireccionPublica>();

        private readonly UsuarioDominio cuenta = new("ana@ejemplo.es", "ana@ejemplo.es", DateTime.UtcNow, "Ana", "Pérez") { Id = 5, EmailConfirmed = true };

        public EditarUsuarioCommandTests()
        {
            this.currentUser.GetUserId(Arg.Any<CancellationToken>()).Returns(1);
            this.direccionPublica.Base.Returns("https://plataforma.example");
            this.userManager.FindByIdAsync("5").Returns(this.cuenta);
            this.userManager.UpdateAsync(this.cuenta).Returns(IdentityResult.Success);
            this.userManager.GenerateEmailConfirmationTokenAsync(this.cuenta).Returns("codigo");
            this.userManager.SetEmailAsync(this.cuenta, Arg.Any<string>()).Returns(call =>
            {
                this.cuenta.Email = call.Arg<string>();
                this.cuenta.EmailConfirmed = false;
                return IdentityResult.Success;
            });
            this.userManager.SetUserNameAsync(this.cuenta, Arg.Any<string>()).Returns(call =>
            {
                this.cuenta.UserName = call.Arg<string>();
                return IdentityResult.Success;
            });
        }

        private Task Ejecutar(int id, EditarUsuarioRequest datos, bool exigeConfirmar = false)
        {
            var settings = Options.Create(new AutenticacionSettings { LocalUsers = true, ConfirmarEmail = new ConfirmarEmailSettings { RequiereConfirmarEmail = exigeConfirmar } });

            return new EditarUsuarioCommandHandler(this.userManager, this.currentUser, settings, this.emailSender, this.direccionPublica,
                    TimeProvider.System, Substitute.For<ILogger<EditarUsuarioCommandHandler>>())
                .Handle(new EditarUsuarioCommand(id, datos), CancellationToken.None);
        }

        private static EditarUsuarioRequest Datos(string email = "ana@ejemplo.es", string nombre = "Ana", string? apellidos = "Pérez")
            => new() { Email = email, Nombre = nombre, Apellidos = apellidos };

        private static async Task AssertClave(string clave, Task accion)
        {
            var ex = await Assert.ThrowsAsync<ValidationException>(() => accion);
            Assert.Equal(clave, ex.Codigo);
            Assert.Equal(string.Empty, ex.Mensaje);
            Assert.Null(ex.InnerException);
        }

        // CA4
        [Fact]
        public async Task Guarda_nombre_y_apellidos()
        {
            await Ejecutar(5, Datos(nombre: " Anna ", apellidos: " Puig "));

            Assert.Equal(("Anna", "Puig"), (this.cuenta.Nombre, this.cuenta.Apellidos));
            Assert.Equal("ana@ejemplo.es", this.cuenta.Email);
            await this.userManager.Received(1).UpdateAsync(this.cuenta);
        }

        // E01-HU05 R6: la edición no toca el teléfono, que la plataforma no guarda.
        [Fact]
        public async Task La_edicion_no_guarda_ningun_telefono()
        {
            await Ejecutar(5, Datos());

            Assert.Null(this.cuenta.PhoneNumber);
        }

        // CA16
        [Theory]
        [InlineData(" ", "Pérez")]
        [InlineData("Ana", null)]
        [InlineData("Ana", " ")]
        public async Task Nombre_o_apellidos_sin_rellenar_no_guardan_nada(string nombre, string? apellidos)
        {
            await AssertClave("UsuarioDatosObligatorios", Ejecutar(5, Datos(nombre: nombre, apellidos: apellidos)));

            await this.userManager.DidNotReceiveWithAnyArgs().UpdateAsync(default!);
        }

        // CA16
        [Theory]
        [InlineData(201, "Pérez")]
        [InlineData(1, "")]
        public async Task Nombre_o_apellidos_de_mas_de_200_no_guardan_nada(int largoNombre, string apellidosCortos)
        {
            string apellidos = apellidosCortos.Length == 0 ? new string('a', 201) : apellidosCortos;

            await AssertClave("UsuarioDatosLongitud", Ejecutar(5, Datos(nombre: new string('a', largoNombre), apellidos: apellidos)));

            await this.userManager.DidNotReceiveWithAnyArgs().UpdateAsync(default!);
        }

        // RN6, CA11
        [Fact]
        public async Task Rechaza_cambiar_el_correo_de_la_cuenta_propia()
        {
            this.currentUser.GetUserId(Arg.Any<CancellationToken>()).Returns(5);

            await AssertClave("UsuarioNoPuedeGestionarSuCuenta", Ejecutar(5, Datos(email: "otro@ejemplo.es")));

            await this.userManager.DidNotReceiveWithAnyArgs().UpdateAsync(default!);
        }

        // RN6, CA11: el Administrador sí corrige su propio nombre y apellidos.
        [Fact]
        public async Task La_cuenta_propia_corrige_su_nombre_y_apellidos()
        {
            this.currentUser.GetUserId(Arg.Any<CancellationToken>()).Returns(5);

            await Ejecutar(5, Datos(nombre: "Anna", apellidos: "Puig"));

            Assert.Equal(("Anna", "Puig"), (this.cuenta.Nombre, this.cuenta.Apellidos));
            await this.userManager.Received(1).UpdateAsync(this.cuenta);
        }

        [Fact]
        public async Task Otro_administrador_si_se_puede_editar()
        {
            await Ejecutar(5, Datos(nombre: "Anna"));

            Assert.Equal("Anna", this.cuenta.Nombre);
        }

        // CA12, R10
        [Theory]
        [InlineData("ana@ejemplo.es")]
        [InlineData("  ANA@Ejemplo.es ")]
        public async Task Sin_cambio_de_correo_no_envia_nada_ni_toca_la_confirmacion(string email)
        {
            await Ejecutar(5, Datos(email: email, nombre: "Anna"), exigeConfirmar: true);

            Assert.True(this.cuenta.EmailConfirmed);
            await this.userManager.DidNotReceiveWithAnyArgs().SetEmailAsync(default!, default!);
            await this.userManager.DidNotReceiveWithAnyArgs().SetUserNameAsync(default!, default!);
            await this.emailSender.DidNotReceiveWithAnyArgs().SendConfirmationLinkAsync(default!, default!, default!);
        }

        // CA6
        [Fact]
        public async Task Cambio_de_correo_sin_confirmacion_se_aplica_enseguida_y_sin_aviso()
        {
            await Ejecutar(5, Datos(email: " Nuevo@Ejemplo.es "), exigeConfirmar: false);

            Assert.Equal(("nuevo@ejemplo.es", "nuevo@ejemplo.es", true), (this.cuenta.Email, this.cuenta.UserName, this.cuenta.EmailConfirmed));
            await this.emailSender.DidNotReceiveWithAnyArgs().SendConfirmationLinkAsync(default!, default!, default!);
        }

        // CA7
        [Fact]
        public async Task Cambio_de_correo_con_confirmacion_deja_la_cuenta_pendiente_y_envia_la_confirmacion()
        {
            await Ejecutar(5, Datos(email: "nuevo@ejemplo.es"), exigeConfirmar: true);

            Assert.Equal(("nuevo@ejemplo.es", false), (this.cuenta.Email, this.cuenta.EmailConfirmed));
            await this.emailSender.Received(1).SendConfirmationLinkAsync(this.cuenta, "nuevo@ejemplo.es", Arg.Any<string>());
        }

        // CA9, RN5
        [Fact]
        public async Task El_correo_de_otra_cuenta_se_rechaza_aunque_cambien_las_mayusculas()
        {
            this.userManager.FindByEmailAsync("otra@ejemplo.es").Returns(new UsuarioDominio("otra@ejemplo.es", "otra@ejemplo.es", DateTime.UtcNow, "Otra", "Gil") { Id = 9 });

            await AssertClave("UsuarioEmailEnUso", Ejecutar(5, Datos(email: " OTRA@ejemplo.es ")));

            await this.userManager.DidNotReceiveWithAnyArgs().SetEmailAsync(default!, default!);
            await this.userManager.DidNotReceiveWithAnyArgs().UpdateAsync(default!);
        }

        // RN5
        [Theory]
        [InlineData("sin-arroba", "UsuarioEmailInvalido")]
        [InlineData("núria@ejemplo.es", "UsuarioEmailConAcentos")]
        public async Task Un_correo_con_formato_no_valido_no_cambia(string email, string clave)
        {
            await AssertClave(clave, Ejecutar(5, Datos(email: email)));

            await this.userManager.DidNotReceiveWithAnyArgs().SetEmailAsync(default!, default!);
        }

        // CA15, R11
        [Fact]
        public async Task Si_la_confirmacion_no_se_puede_enviar_falla_con_UsuarioCorreoNoEnviado()
        {
            this.emailSender.SendConfirmationLinkAsync(Arg.Any<UsuarioDominio>(), Arg.Any<string>(), Arg.Any<string>())
                .Returns(Task.FromException(new InvalidOperationException("smtp")));

            await AssertClave("UsuarioCorreoNoEnviado", Ejecutar(5, Datos(email: "nuevo@ejemplo.es"), exigeConfirmar: true));
        }

        [Fact]
        public async Task Una_cuenta_inexistente_es_UsuarioNoEncontrado()
        {
            await AssertClave("UsuarioNoEncontrado", Ejecutar(99, Datos()));
        }
    }
}
