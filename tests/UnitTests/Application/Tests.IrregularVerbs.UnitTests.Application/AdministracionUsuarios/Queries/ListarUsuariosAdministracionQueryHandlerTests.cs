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
        private static ListarUsuariosAdministracionQueryHandler Handler(IRepositoryUsuario usuarios)
        {
            var currentUser = Substitute.For<ICurrentUser>();
            currentUser.GetUserId(Arg.Any<CancellationToken>()).Returns(1);

            return new ListarUsuariosAdministracionQueryHandler(
                usuarios,
                currentUser,
                TimeProvider.System,
                Options.Create(new AutenticacionSettings()),
                Substitute.For<ICorreoCredenciales>());
        }

        [Fact]
        public async Task DevuelveLosRolesDisponibles()
        {
            var usuarios = Substitute.For<IRepositoryUsuario>();
            usuarios.ListarParaAdministracion(Arg.Any<CancellationToken>()).Returns([]);

            AdministracionUsuariosDTO dto = await Handler(usuarios).Handle(new ListarUsuariosAdministracionQuery(), CancellationToken.None);

            Assert.Equal([nameof(Rol.Administrador)], dto.RolesDisponibles);
        }

        [Fact]
        public async Task CadaCuentaLlevaSusRolesYMarcaLaPropia()
        {
            var usuarios = Substitute.For<IRepositoryUsuario>();
            usuarios.ListarParaAdministracion(Arg.Any<CancellationToken>()).Returns(
            [
                new UsuarioParaAdministracion(1, "a@x.es", "Ana", null, null, DateTime.UtcNow, true, null, true, false, [], [nameof(Rol.Administrador)]),
                new UsuarioParaAdministracion(2, "b@x.es", "Bea", "Gil", "600123123", DateTime.UtcNow, true, null, true, false, [], []),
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
                new UsuarioParaAdministracion(2, "b@x.es", "Bea", "Gil", "600123123", DateTime.UtcNow, true, null, true, false, [], []),
                new UsuarioParaAdministracion(3, "c@x.es", "", null, null, DateTime.UtcNow, true, null, true, false, [], []),
            ]);

            AdministracionUsuariosDTO dto = await Handler(usuarios).Handle(new ListarUsuariosAdministracionQuery(), CancellationToken.None);

            Assert.Equal(("Bea Gil", "Bea", "Gil", "600123123"), (dto.Usuarios[0].NombreCompleto, dto.Usuarios[0].Nombre, dto.Usuarios[0].Apellidos, dto.Usuarios[0].Telefono));
            Assert.Equal(("c@x.es", "", null, null), (dto.Usuarios[1].NombreCompleto, dto.Usuarios[1].Nombre, dto.Usuarios[1].Apellidos, dto.Usuarios[1].Telefono));
        }
    }
}
