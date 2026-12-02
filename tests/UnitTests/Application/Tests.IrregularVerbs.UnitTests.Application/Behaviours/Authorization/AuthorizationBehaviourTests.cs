using IrregularVerbs.Application.AdministracionUsuarios.Commands;
using IrregularVerbs.Application.AdministracionUsuarios.Queries;
using IrregularVerbs.Application.Behaviours.Authorization;
using IrregularVerbs.Application.Interfaces;
using IrregularVerbs.Application.Usuario.Queries;
using IrregularVerbs.DTO.Usuarios;
using IrregularVerbs.Shared;
using IrregularVerbs.Shared.Exceptions;
using MediatR;

namespace Tests.IrregularVerbs.UnitTests.Application.Behaviours.Authorization
{
    /// <summary>
    /// Comprueba el <see cref="AuthorizationBehaviour{TRequest, TResponse}"/> real con un usuario simulado: sin usuario
    /// 401, política que falla 403, AND de varios atributos y las marcas <see cref="RequiereSesionAttribute"/>,
    /// <see cref="RequiereUsuarioAttribute"/> y <see cref="SinReglasAccesoAttribute"/>.
    /// </summary>
    public class AuthorizationBehaviourTests
    {
        [AuthorizeActions("PoliticaA")]
        private sealed class ConUnaPolitica : IRequest<Unit>
        {
        }

        [AuthorizeActions("PoliticaA")]
        [AuthorizeActions("PoliticaB")]
        private sealed class ConDosPoliticas : IRequest<Unit>
        {
        }

        [RequiereSesion]
        private sealed class SoloSesion : IRequest<Unit>
        {
        }

        [RequiereUsuario]
        private sealed class SoloUsuario : IRequest<Unit>
        {
        }

        [SinReglasAcceso("Prueba")]
        private sealed class SinReglas : IRequest<Unit>
        {
        }

        private sealed class SinNada : IRequest<Unit>
        {
        }

        /// <summary>Sesión de una aplicación (token de client_credentials): autenticada, pero sin persona ni políticas.</summary>
        private static ICurrentUser Aplicacion()
        {
            var aplicacion = Usuario(true);
            aplicacion.EsUsuario.Returns(false);

            return aplicacion;
        }

        /// <summary>Usuario simulado: autenticado o no (como persona), y las políticas que cumple.</summary>
        private static ICurrentUser Usuario(bool autenticado, params string[] politicas)
        {
            var usuario = Substitute.For<ICurrentUser>();
            usuario.EstaAutenticado.Returns(autenticado);
            usuario.EsUsuario.Returns(autenticado);
            usuario.CumplePoliticaAsync(Arg.Any<string>()).Returns(call => Task.FromResult(politicas.Contains(call.Arg<string>())));

            return usuario;
        }

        private static async Task<bool> SePermite<TRequest, TResponse>(ICurrentUser usuario, TRequest request)
            where TRequest : IRequest<TResponse>
        {
            var behaviour = new AuthorizationBehaviour<TRequest, TResponse>(usuario);
            bool ejecutado = false;

            await behaviour.Handle(request, _ =>
            {
                ejecutado = true;

                return Task.FromResult(default(TResponse)!);
            }, CancellationToken.None);

            return ejecutado;
        }

        private static async Task<bool> SePermiteUnit<TRequest>(ICurrentUser usuario, TRequest request)
            where TRequest : IRequest<Unit>
        {
            try
            {
                return await SePermite<TRequest, Unit>(usuario, request);
            }
            catch (ForbidenException)
            {
                return false;
            }
        }

        [Fact]
        public async Task SinUsuarioAutenticado_Lanza401()
        {
            await Assert.ThrowsAsync<UnauthorizedAccessException>(() => SePermite<ConUnaPolitica, Unit>(Usuario(false), new ConUnaPolitica()));
            await Assert.ThrowsAsync<UnauthorizedAccessException>(() => SePermite<SoloSesion, Unit>(Usuario(false), new SoloSesion()));
            await Assert.ThrowsAsync<UnauthorizedAccessException>(() => SePermite<SoloUsuario, Unit>(Usuario(false), new SoloUsuario()));
        }

        [Fact]
        public async Task PoliticaQueCumple_Permitido()
        {
            Assert.True(await SePermiteUnit(Usuario(true, "PoliticaA"), new ConUnaPolitica()));
        }

        [Fact]
        public async Task PoliticaQueFalla_Lanza403_SinEjecutar()
        {
            Assert.False(await SePermiteUnit(Usuario(true, "PoliticaB"), new ConUnaPolitica()));
        }

        [Fact]
        public async Task VariosAtributos_SeCombinanConAnd()
        {
            Assert.True(await SePermiteUnit(Usuario(true, "PoliticaA", "PoliticaB"), new ConDosPoliticas()));
            Assert.False(await SePermiteUnit(Usuario(true, "PoliticaA"), new ConDosPoliticas()));
            Assert.False(await SePermiteUnit(Usuario(true, "PoliticaB"), new ConDosPoliticas()));
        }

        [Fact]
        public async Task RequiereSesion_BastaConEstarAutenticado()
        {
            Assert.True(await SePermiteUnit(Usuario(true), new SoloSesion()));
        }

        [Fact]
        public async Task RequiereSesion_AdmiteLaSesionDeUnaAplicacion()
        {
            Assert.True(await SePermiteUnit(Aplicacion(), new SoloSesion()));
        }

        [Fact]
        public async Task RequiereUsuario_AdmiteUnaPersona()
        {
            Assert.True(await SePermiteUnit(Usuario(true), new SoloUsuario()));
        }

        [Fact]
        public async Task RequiereUsuario_ConLaSesionDeUnaAplicacion_Lanza403_SinEjecutar()
        {
            Assert.False(await SePermiteUnit(Aplicacion(), new SoloUsuario()));
        }

        [Fact]
        public async Task SinReglasAcceso_NoComprobaNada()
        {
            var usuario = Usuario(false);

            Assert.True(await SePermiteUnit(usuario, new SinReglas()));
            await usuario.DidNotReceive().CumplePoliticaAsync(Arg.Any<string>());
        }

        [Fact]
        public async Task SinAtributos_NoComprobaNada()
        {
            Assert.True(await SePermiteUnit(Usuario(false), new SinNada()));
        }

        // ---- Requests reales ----

        [Fact]
        public async Task ActualizarRoles_UsaLaPoliticaDelRol()
        {
            var request = new ActualizarRolesUsuarioCommand(1, [nameof(Rol.Administrador)]);

            Assert.True(await SePermite<ActualizarRolesUsuarioCommand, RolesUsuarioDTO>(Usuario(true, nameof(Rol.Administrador)), request));
            await Assert.ThrowsAsync<ForbidenException>(() => SePermite<ActualizarRolesUsuarioCommand, RolesUsuarioDTO>(Usuario(true), request));
        }

        [Fact]
        public async Task ListarUsuarios_SoloAdministrador()
        {
            await Assert.ThrowsAsync<ForbidenException>(() => SePermite<ListarUsuariosAdministracionQuery, AdministracionUsuariosDTO>(
                Usuario(true), new ListarUsuariosAdministracionQuery()));
        }

        [Fact]
        public async Task MiCuenta_BastaConLaSesion()
        {
            Assert.True(await SePermite<ObtenerMiCuentaQuery, MiCuentaDTO>(Usuario(true), new ObtenerMiCuentaQuery()));
            await Assert.ThrowsAsync<UnauthorizedAccessException>(() => SePermite<ObtenerMiCuentaQuery, MiCuentaDTO>(Usuario(false), new ObtenerMiCuentaQuery()));
            await Assert.ThrowsAsync<ForbidenException>(() => SePermite<ObtenerMiCuentaQuery, MiCuentaDTO>(Aplicacion(), new ObtenerMiCuentaQuery()));
        }
    }
}
