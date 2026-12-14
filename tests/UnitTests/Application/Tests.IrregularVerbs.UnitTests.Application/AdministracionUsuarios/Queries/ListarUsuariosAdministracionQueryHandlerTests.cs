using IrregularVerbs.Application.AdministracionUsuarios.Queries;
using IrregularVerbs.Application.Configuration;
using IrregularVerbs.Application.Interfaces;
using IrregularVerbs.Application.Usuario.IRepositories;
using IrregularVerbs.DTO.Usuarios;
using IrregularVerbs.Shared;
using Microsoft.Extensions.Options;

namespace Tests.IrregularVerbs.UnitTests.Application.AdministracionUsuarios.Queries
{
    public class ListarUsuariosAdministracionQueryHandlerTests
    {
        private static ListarUsuariosAdministracionQueryHandler Handler(IRepositoryUsuario usuarios, bool exigeConfirmarEmail = false)
        {
            var currentUser = Substitute.For<ICurrentUser>();
            currentUser.GetUserId(Arg.Any<CancellationToken>()).Returns(1);

            return new ListarUsuariosAdministracionQueryHandler(
                usuarios,
                currentUser,
                TimeProvider.System,
                Options.Create(new AutenticacionSettings { LocalUsers = true, ConfirmarEmail = new ConfirmarEmailSettings { RequiereConfirmarEmail = exigeConfirmarEmail } }),
                Substitute.For<ICorreoCredenciales>());
        }

        [Fact]
        public async Task DevuelveLosRolesDisponibles()
        {
            var usuarios = Substitute.For<IRepositoryUsuario>();
            usuarios.ListarParaAdministracion(Arg.Any<CancellationToken>()).Returns([]);

            AdministracionUsuariosDTO dto = await Handler(usuarios).Handle(new ListarUsuariosAdministracionQuery(), CancellationToken.None);

            Assert.Equal([nameof(Rol.Administrador), nameof(Rol.Profesor)], dto.RolesDisponibles);
        }

        [Theory]
        [InlineData(true)]
        [InlineData(false)]
        public async Task InformaSiLaInstalacionExigeConfirmarElCorreo(bool exige)
        {
            var usuarios = Substitute.For<IRepositoryUsuario>();
            usuarios.ListarParaAdministracion(Arg.Any<CancellationToken>()).Returns([]);

            AdministracionUsuariosDTO dto = await Handler(usuarios, exige).Handle(new ListarUsuariosAdministracionQuery(), CancellationToken.None);

            Assert.Equal(exige, dto.ExigeConfirmarEmail);
        }

        [Fact]
        public async Task CadaCuentaLlevaSusRolesYMarcaLaPropia()
        {
            var usuarios = Substitute.For<IRepositoryUsuario>();
            usuarios.ListarParaAdministracion(Arg.Any<CancellationToken>()).Returns(
            [
                new UsuarioParaAdministracion(1, "a@x.es", "Ana", null, DateTime.UtcNow, true, null, true, false, [], [nameof(Rol.Administrador)]),
                new UsuarioParaAdministracion(2, "b@x.es", "Bea", "Gil", DateTime.UtcNow, true, null, true, false, [], []),
            ]);

            AdministracionUsuariosDTO dto = await Handler(usuarios).Handle(new ListarUsuariosAdministracionQuery(), CancellationToken.None);

            Assert.Equal([nameof(Rol.Administrador)], dto.Usuarios[0].Roles);
            Assert.True(dto.Usuarios[0].EsCuentaPropia);
            Assert.Empty(dto.Usuarios[1].Roles);
            Assert.False(dto.Usuarios[1].EsCuentaPropia);
        }

        [Fact]
        public async Task CadaCuentaLlevaSusDatosParaMostrarYParaEditar()
        {
            var usuarios = Substitute.For<IRepositoryUsuario>();
            usuarios.ListarParaAdministracion(Arg.Any<CancellationToken>()).Returns(
            [
                new UsuarioParaAdministracion(2, "b@x.es", "Bea", "Gil", DateTime.UtcNow, true, null, true, false, [], []),
                new UsuarioParaAdministracion(3, "c@x.es", "", null, DateTime.UtcNow, true, null, true, false, [], []),
            ]);

            AdministracionUsuariosDTO dto = await Handler(usuarios).Handle(new ListarUsuariosAdministracionQuery(), CancellationToken.None);

            Assert.Equal(("Bea Gil", "Bea", "Gil"), (dto.Usuarios[0].NombreCompleto, dto.Usuarios[0].Nombre, dto.Usuarios[0].Apellidos));
            Assert.Equal(("c@x.es", "", null), (dto.Usuarios[1].NombreCompleto, dto.Usuarios[1].Nombre, dto.Usuarios[1].Apellidos));
        }

        private static async Task<List<SituacionCuenta>> Situaciones(bool exigeConfirmarEmail, params UsuarioParaAdministracion[] cuentas)
        {
            var usuarios = Substitute.For<IRepositoryUsuario>();
            usuarios.ListarParaAdministracion(Arg.Any<CancellationToken>()).Returns(cuentas.ToList());

            AdministracionUsuariosDTO dto = await Handler(usuarios, exigeConfirmarEmail).Handle(new ListarUsuariosAdministracionQuery(), CancellationToken.None);

            return dto.Usuarios.Select(u => u.Situacion).ToList();
        }

        private static UsuarioParaAdministracion Cuenta(int id, bool activa = true, bool confirmada = true, bool bloqueada = false)
            => new(id, $"c{id}@x.es", "N", null, DateTime.UtcNow, confirmada, bloqueada ? DateTimeOffset.UtcNow.AddMinutes(10) : null, true, false, [], [], activa);

        [Fact]
        public async Task CadaCuentaTieneUnaSituacion()
        {
            List<SituacionCuenta> situaciones = await Situaciones(
                true,
                Cuenta(1),
                Cuenta(2, activa: false),
                Cuenta(3, bloqueada: true),
                Cuenta(4, confirmada: false));

            Assert.Equal(
                [SituacionCuenta.Activa, SituacionCuenta.Inactiva, SituacionCuenta.BloqueadaTemporalmente, SituacionCuenta.PendienteConfirmarCorreo],
                situaciones);
        }

        [Fact]
        public async Task InactivaPrevaleceSobreBloqueadaYPendienteDeConfirmar()
        {
            List<SituacionCuenta> situaciones = await Situaciones(
                true,
                Cuenta(1, activa: false, bloqueada: true),
                Cuenta(2, activa: false, confirmada: false));

            Assert.All(situaciones, s => Assert.Equal(SituacionCuenta.Inactiva, s));
        }

        [Fact]
        public async Task PendienteDeConfirmarPrevaleceSobreBloqueada()
        {
            List<SituacionCuenta> situaciones = await Situaciones(true, Cuenta(1, confirmada: false, bloqueada: true));

            Assert.Equal([SituacionCuenta.PendienteConfirmarCorreo], situaciones);
        }

        [Fact]
        public async Task SinExigirConfirmarElCorreoNoHayPendientes()
        {
            List<SituacionCuenta> situaciones = await Situaciones(false, Cuenta(1, confirmada: false), Cuenta(2, confirmada: false, bloqueada: true));

            Assert.Equal([SituacionCuenta.Activa, SituacionCuenta.BloqueadaTemporalmente], situaciones);
        }
    }
}
