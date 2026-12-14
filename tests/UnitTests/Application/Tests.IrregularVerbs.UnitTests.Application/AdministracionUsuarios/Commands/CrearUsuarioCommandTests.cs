using IrregularVerbs.Application.AdministracionUsuarios;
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
    /// <summary>E01-HU06: alta por invitación (datos obligatorios, correo en minúsculas, confirmación y envío atómico).</summary>
    public class CrearUsuarioCommandTests
    {
        private readonly UserManager<UsuarioDominio> userManager = Substitute.For<UserManager<UsuarioDominio>>(
            Substitute.For<IUserStore<UsuarioDominio>>(), null, null, null, null, null, null, null, null);

        private readonly ICorreoCredenciales correoCredenciales = Substitute.For<ICorreoCredenciales>();
        private readonly IEmailSender<UsuarioDominio> emailSender = Substitute.For<IEmailSender<UsuarioDominio>>();
        private readonly IDireccionPublica direccionPublica = Substitute.For<IDireccionPublica>();
        private readonly TimeProvider timeProvider = Substitute.For<TimeProvider>();
        private UsuarioDominio? creada;

        public CrearUsuarioCommandTests()
        {
            this.correoCredenciales.Disponible.Returns(true);
            this.direccionPublica.Base.Returns("https://plataforma.example");
            this.timeProvider.GetUtcNow().Returns(DateTimeOffset.UtcNow);
            this.timeProvider.LocalTimeZone.Returns(TimeZoneInfo.Utc);
            this.userManager.CreateAsync(Arg.Any<UsuarioDominio>(), Arg.Any<string>())
                .Returns(call => { this.creada = call.Arg<UsuarioDominio>(); this.creada.Id = 7; return IdentityResult.Success; });
            this.userManager.GenerateEmailConfirmationTokenAsync(Arg.Any<UsuarioDominio>()).Returns("codigo");
        }

        private Task<CrearUsuarioResultadoDTO> Crear(CrearUsuarioRequest datos, bool exigeConfirmar = false)
        {
            var settings = Options.Create(new AutenticacionSettings { LocalUsers = true, ConfirmarEmail = new ConfirmarEmailSettings { RequiereConfirmarEmail = exigeConfirmar } });
            var generador = new GeneradorPassword(Options.Create(new IdentityOptions()));

            return new CrearUsuarioCommandHandler(this.userManager, settings, generador, this.correoCredenciales, this.timeProvider,
                    this.emailSender, this.direccionPublica, Substitute.For<ILogger<CrearUsuarioCommandHandler>>())
                .Handle(new CrearUsuarioCommand(datos), CancellationToken.None);
        }

        private static CrearUsuarioRequest Invitacion(string email = "marta@centro.org", string nombre = "Marta", string? apellidos = "Gil") => new()
        {
            Email = email,
            Nombre = nombre,
            Apellidos = apellidos,
            EnviarCredencialesPorCorreo = true,
        };

        private static async Task AssertClave(string clave, Task accion)
        {
            var ex = await Assert.ThrowsAsync<ValidationException>(() => accion);
            Assert.Equal(clave, ex.Codigo);
            Assert.Equal(string.Empty, ex.Mensaje);
            Assert.Null(ex.InnerException);
        }

        // CA4
        [Fact]
        public async Task Sin_nombre_o_sin_apellidos_no_se_crea_la_cuenta()
        {
            await AssertClave("UsuarioNombreObligatorio", Crear(Invitacion(nombre: " ")));
            await AssertClave("UsuarioApellidosObligatorios", Crear(Invitacion(apellidos: null)));

            await this.userManager.DidNotReceiveWithAnyArgs().CreateAsync(default!, default!);
        }

        // CA4, R9
        [Theory]
        [InlineData("nombre")]
        [InlineData("apellidos")]
        [InlineData("correo")]
        public async Task Un_dato_de_mas_de_200_caracteres_no_se_admite(string dato)
        {
            string largo = new('a', 201);
            var datos = dato switch
            {
                "nombre" => Invitacion(nombre: largo),
                "apellidos" => Invitacion(apellidos: largo),
                _ => Invitacion(largo + "@centro.org"),
            };

            await AssertClave("UsuarioDatoDemasiadoLargo", Crear(datos));
        }

        // CA4
        [Fact]
        public async Task Un_correo_no_valido_no_se_admite()
        {
            await AssertClave("UsuarioEmailInvalido", Crear(Invitacion("esto-no-es-un-correo")));
        }

        // CA10, RN7, RN8
        [Theory]
        [InlineData(" Marta@Centro.org ", "marta@centro.org")]
        [InlineData("laura+ingles@centro.org", "laura+ingles@centro.org")]
        public async Task El_correo_se_guarda_sin_espacios_y_en_minusculas(string escrito, string guardado)
        {
            await this.Crear(Invitacion(escrito));

            Assert.Equal(guardado, this.creada!.Email);
            Assert.Equal(guardado, this.creada.UserName);
        }

        // CA3, RN1
        [Fact]
        public async Task Un_correo_que_ya_tiene_cuenta_no_crea_otra_ni_envia_nada()
        {
            this.userManager.FindByEmailAsync("laura@centro.org").Returns(new UsuarioDominio { Id = 1 });

            await AssertClave("UsuarioEmailEnUso", Crear(Invitacion(" LAURA@centro.org ")));

            await this.userManager.DidNotReceiveWithAnyArgs().CreateAsync(default!, default!);
            await this.correoCredenciales.DidNotReceiveWithAnyArgs().EnviarCuentaCreadaAsync(default!, default!, default!, default);
            await this.emailSender.DidNotReceiveWithAnyArgs().SendConfirmationLinkAsync(default!, default!, default!);
        }

        // CA1, R2, R3, RN2
        [Fact]
        public async Task La_invitacion_genera_la_contrasena_marca_el_cambio_y_no_asigna_perfiles()
        {
            await this.Crear(Invitacion());

            Assert.True(this.creada!.DebeCambiarPassword);
            await this.correoCredenciales.Received(1).EnviarCuentaCreadaAsync("marta@centro.org", "Marta Gil", Arg.Is<string>(p => p.Length >= GeneradorPassword.LongitudMinima), Arg.Any<CancellationToken>());
            await this.userManager.DidNotReceiveWithAnyArgs().AddToRoleAsync(default!, default!);
            await this.userManager.DidNotReceiveWithAnyArgs().AddToRolesAsync(default!, default!);
        }

        // R7, CA8
        [Fact]
        public async Task Si_se_exige_confirmar_el_correo_la_cuenta_queda_sin_confirmar_y_se_envia_la_confirmacion()
        {
            await this.Crear(Invitacion(), exigeConfirmar: true);

            Assert.False(this.creada!.EmailConfirmed);
            await this.emailSender.Received(1).SendConfirmationLinkAsync(this.creada, "marta@centro.org",
                Arg.Is<string>(e => e.StartsWith("https://plataforma.example/Account/ConfirmEmail?userId=7&amp;code=")));
        }

        [Fact]
        public async Task Si_no_se_exige_confirmar_el_correo_la_cuenta_queda_confirmada_y_no_se_envia_confirmacion()
        {
            await this.Crear(Invitacion(), exigeConfirmar: false);

            Assert.True(this.creada!.EmailConfirmed);
            await this.emailSender.DidNotReceiveWithAnyArgs().SendConfirmationLinkAsync(default!, default!, default!);
        }

        // R10, CA9
        [Fact]
        public async Task Si_la_invitacion_no_se_puede_enviar_se_rechaza_con_un_error_entendible()
        {
            this.correoCredenciales.EnviarCuentaCreadaAsync(Arg.Any<string>(), Arg.Any<string>(), Arg.Any<string>(), Arg.Any<CancellationToken>())
                .Returns(Task.FromException(new InvalidOperationException("detalle técnico")));

            await AssertClave("UsuarioCorreoNoEnviado", Crear(Invitacion()));
        }

        // R10, CA11
        [Fact]
        public async Task Si_la_confirmacion_no_se_puede_enviar_se_rechaza_con_un_error_entendible()
        {
            this.emailSender.SendConfirmationLinkAsync(Arg.Any<UsuarioDominio>(), Arg.Any<string>(), Arg.Any<string>())
                .Returns(Task.FromException(new InvalidOperationException("detalle técnico")));

            await AssertClave("UsuarioCorreoNoEnviado", Crear(Invitacion(), exigeConfirmar: true));
        }

        private static CrearUsuarioRequest Permanente(string? password = "Permanente1") => new()
        {
            Email = "marta@centro.org",
            Nombre = "Marta",
            Apellidos = "Gil",
            Password = password,
        };

        // E01-HU07 R3, RN4, CA1: la contraseña permanente no lleva la marca ni envía ninguna contraseña por correo.
        [Fact]
        public async Task La_contrasena_permanente_no_lleva_la_marca_ni_envia_credenciales_ni_perfiles()
        {
            await this.Crear(Permanente());

            Assert.False(this.creada!.DebeCambiarPassword);
            await this.userManager.Received(1).CreateAsync(this.creada, "Permanente1");
            await this.correoCredenciales.DidNotReceiveWithAnyArgs().EnviarCuentaCreadaAsync(default!, default!, default!, default);
            await this.userManager.DidNotReceiveWithAnyArgs().AddToRoleAsync(default!, default!);
        }

        // E01-HU07 R2: sin confirmación obligatoria no se envía ningún correo.
        [Fact]
        public async Task La_contrasena_permanente_sin_confirmacion_obligatoria_no_envia_ningun_correo()
        {
            await this.Crear(Permanente(), exigeConfirmar: false);

            await this.emailSender.DidNotReceiveWithAnyArgs().SendConfirmationLinkAsync(default!, default!, default!);
        }

        // E01-HU07 R2, CA6
        [Fact]
        public async Task La_contrasena_permanente_con_confirmacion_obligatoria_envia_la_confirmacion_sin_la_contrasena()
        {
            await this.Crear(Permanente(), exigeConfirmar: true);

            Assert.False(this.creada!.EmailConfirmed);
            await this.emailSender.Received(1).SendConfirmationLinkAsync(this.creada, "marta@centro.org",
                Arg.Is<string>(e => e.StartsWith("https://plataforma.example/Account/ConfirmEmail") && !e.Contains("Permanente1")));
        }

        [Fact]
        public async Task Si_la_confirmacion_de_una_contrasena_permanente_no_se_puede_enviar_se_rechaza()
        {
            this.emailSender.SendConfirmationLinkAsync(Arg.Any<UsuarioDominio>(), Arg.Any<string>(), Arg.Any<string>())
                .Returns(Task.FromException(new InvalidOperationException("detalle técnico")));

            await AssertClave("UsuarioCorreoNoEnviado", Crear(Permanente(), exigeConfirmar: true));
        }

        // E01-HU07 RN2, CA3
        [Theory]
        [InlineData(null, "UsuarioPasswordObligatoria")]
        [InlineData("", "UsuarioPasswordObligatoria")]
        [InlineData("abcde", "UsuarioPasswordLongitud")]
        public async Task La_contrasena_permanente_es_obligatoria_y_de_al_menos_6_caracteres(string? password, string clave)
        {
            await AssertClave(clave, Crear(Permanente(password)));

            await this.userManager.DidNotReceiveWithAnyArgs().CreateAsync(default!, default!);
        }

        // E01-HU07 RN3, CA4
        [Fact]
        public async Task Con_contrasena_permanente_un_correo_existente_no_cambia_la_cuenta()
        {
            this.userManager.FindByEmailAsync("marta@centro.org").Returns(new UsuarioDominio { Id = 1 });

            await AssertClave("UsuarioEmailEnUso", Crear(Permanente()));

            await this.userManager.DidNotReceiveWithAnyArgs().CreateAsync(default!, default!);
        }

        // E01-HU08 CA7
        [Fact]
        public async Task Sin_perfiles_no_se_asigna_ningun_rol()
        {
            await this.Crear(Invitacion());

            await this.userManager.DidNotReceiveWithAnyArgs().AddToRolesAsync(default!, default!);
        }

        // E01-HU08 CA1, CA6, R1
        [Fact]
        public async Task Con_perfiles_se_asignan_en_su_nombre_canonico_y_sin_duplicados()
        {
            this.userManager.AddToRolesAsync(Arg.Any<UsuarioDominio>(), Arg.Any<IEnumerable<string>>()).Returns(IdentityResult.Success);
            var datos = Invitacion();
            datos.Roles = ["profesor", "Administrador", "PROFESOR"];

            await this.Crear(datos);

            await this.userManager.Received(1).AddToRolesAsync(this.creada!, Arg.Is<IEnumerable<string>>(r => r.SequenceEqual(new[] { "Profesor", "Administrador" })));
        }

        // E01-HU08: un rol desconocido rechaza el alta antes de crear nada
        [Fact]
        public async Task Un_perfil_desconocido_rechaza_el_alta_sin_crear_la_cuenta()
        {
            var datos = Invitacion();
            datos.Roles = ["Inventado"];

            await AssertClave("RolDesconocido", Crear(datos));

            await this.userManager.DidNotReceiveWithAnyArgs().CreateAsync(default!, default!);
        }

        // E01-HU08 CA2, R7
        [Fact]
        public async Task Un_correo_existente_con_perfiles_no_crea_ni_asigna_nada()
        {
            this.userManager.FindByEmailAsync("marta@centro.org").Returns(new UsuarioDominio { Id = 1 });
            var datos = Invitacion();
            datos.Roles = ["Profesor"];

            await AssertClave("UsuarioEmailEnUso", Crear(datos));

            await this.userManager.DidNotReceiveWithAnyArgs().CreateAsync(default!, default!);
            await this.userManager.DidNotReceiveWithAnyArgs().AddToRolesAsync(default!, default!);
        }
    }
}
