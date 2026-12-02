using IrregularVerbs.Application.Interfaces;
using IrregularVerbs.Application.MensajeLog.Commands;
using IrregularVerbs.Application.MensajeLog.IRepositories;
using IrregularVerbs.DTO.MensajeLog;
using IrregularVerbs.Shared.Exceptions;
using EstadisticaUsoDominio = IrregularVerbs.Domain.MensajesLog.EstadisticaUso;

namespace Tests.IrregularVerbs.UnitTests.Application.MensajeLog.Commands
{
    public class RegistrarNavegacionClienteCommandTests
    {
        private static readonly DateTime Ahora = new(2026, 10, 22, 9, 30, 0);

        private readonly IRepositoryMensajeLog repositorio = Substitute.For<IRepositoryMensajeLog>();
        private readonly TimeProvider reloj = Substitute.For<TimeProvider>();
        private readonly ICurrentUser usuarioActual = Substitute.For<ICurrentUser>();

        public RegistrarNavegacionClienteCommandTests()
        {
            // Zona UTC: la hora local que guarda el handler es la misma que la UTC simulada.
            this.reloj.LocalTimeZone.Returns(TimeZoneInfo.Utc);
            this.reloj.GetUtcNow().Returns(new DateTimeOffset(Ahora, TimeSpan.Zero));
        }

        private RegistrarNavegacionClienteCommandHandler Handler() => new(this.repositorio, this.reloj, this.usuarioActual);

        private EstadisticaUsoDominio Guardada()
            => (EstadisticaUsoDominio)this.repositorio.ReceivedCalls().Single().GetArguments()[0]!;

        [Theory]
        [InlineData("/usuarios", "/usuarios")]
        [InlineData("usuarios", "/usuarios")]
        [InlineData(" /tareas?pagina=2#fila ", "/tareas")]
        [InlineData("/", "/")]
        public async Task Guarda_la_ruta_sin_consulta_ni_fragmento(string direccion, string esperada)
        {
            await Handler().Handle(new RegistrarNavegacionClienteCommand(new NavegacionClienteDTO { Direccion = direccion }), CancellationToken.None);

            var estadistica = Guardada();
            Assert.Equal(esperada, estadistica.Path);
            Assert.Equal(Ahora, estadistica.Fecha);
        }

        [Fact]
        public async Task Con_sesion_guarda_el_usuario_de_la_sesion()
        {
            this.usuarioActual.EstaAutenticado.Returns(true);
            this.usuarioActual.GetUserName().Returns("persona@ejemplo.es");

            await Handler().Handle(new RegistrarNavegacionClienteCommand(new NavegacionClienteDTO { Direccion = "/" }), CancellationToken.None);

            Assert.Equal("persona@ejemplo.es", Guardada().Usuario);
        }

        [Fact]
        public async Task Sin_sesion_guarda_la_navegacion_sin_usuario()
        {
            this.usuarioActual.EstaAutenticado.Returns(false);

            await Handler().Handle(new RegistrarNavegacionClienteCommand(new NavegacionClienteDTO { Direccion = "/" }), CancellationToken.None);

            Assert.Null(Guardada().Usuario);
        }

        [Theory]
        [InlineData("")]
        [InlineData("  ")]
        [InlineData("?solo=consulta")]
        public async Task Sin_ruta_responde_LogClienteDireccionObligatoria_y_no_guarda_nada(string direccion)
        {
            var ex = await Assert.ThrowsAsync<ValidationException>(() => Handler().Handle(
                new RegistrarNavegacionClienteCommand(new NavegacionClienteDTO { Direccion = direccion }), CancellationToken.None));

            Assert.Equal("LogClienteDireccionObligatoria", ex.Codigo);
            Assert.Equal(string.Empty, ex.Mensaje);
            Assert.Null(ex.InnerException);
            await this.repositorio.DidNotReceive().Add(Arg.Any<EstadisticaUsoDominio>(), Arg.Any<CancellationToken>());
        }
    }
}
