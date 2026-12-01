using IrregularVerbs.Application.Interfaces;
using IrregularVerbs.Application.MensajeLog.Commands;
using IrregularVerbs.Application.MensajeLog.IRepositories;
using IrregularVerbs.DTO.MensajeLog;
using IrregularVerbs.Shared;
using IrregularVerbs.Shared.Exceptions;
using MensajeLogDominio = IrregularVerbs.Domain.MensajesLog.MensajeLog;

namespace Tests.IrregularVerbs.UnitTests.Application.MensajeLog.Commands
{
    public class RegistrarErrorClienteCommandTests
    {
        private static readonly DateTime Ahora = new(2026, 10, 22, 9, 30, 0);

        private readonly IRepositoryMensajeLog repositorio = Substitute.For<IRepositoryMensajeLog>();
        private readonly TimeProvider reloj = Substitute.For<TimeProvider>();
        private readonly ICurrentUser usuarioActual = Substitute.For<ICurrentUser>();

        public RegistrarErrorClienteCommandTests()
        {
            // Zona UTC: la hora local que guarda el handler es la misma que la UTC simulada.
            this.reloj.LocalTimeZone.Returns(TimeZoneInfo.Utc);
            this.reloj.GetUtcNow().Returns(new DateTimeOffset(Ahora, TimeSpan.Zero));
        }

        private RegistrarErrorClienteCommandHandler Handler() => new(this.repositorio, this.reloj, this.usuarioActual);

        private MensajeLogDominio Guardado()
            => (MensajeLogDominio)this.repositorio.ReceivedCalls().Single().GetArguments()[0]!;

        [Fact]
        public async Task Registra_el_error_con_la_ruta_sin_consulta_el_detalle_y_el_usuario_de_la_sesion()
        {
            this.usuarioActual.EstaAutenticado.Returns(true);
            this.usuarioActual.GetUserName().Returns("persona@ejemplo.es");

            await Handler().Handle(new RegistrarErrorClienteCommand(new ErrorClienteDTO
            {
                Mensaje = " Fallo ",
                Detalle = "System.Exception: Fallo\n   at Pagina",
                Direccion = "usuarios?email=otra@ejemplo.es#fila",
            }), CancellationToken.None);

            var log = Guardado();
            Assert.Equal(Ahora, log.Fecha);
            Assert.Equal(TipoAviso.Error, log.Tipo);
            Assert.Equal("persona@ejemplo.es", log.Usuario);
            Assert.Equal($"[Cliente] /usuarios - Fallo{Environment.NewLine}System.Exception: Fallo\n   at Pagina", log.Mensaje);
        }

        [Fact]
        public async Task Sin_sesion_se_registra_sin_usuario()
        {
            this.usuarioActual.EstaAutenticado.Returns(false);

            await Handler().Handle(new RegistrarErrorClienteCommand(new ErrorClienteDTO { Mensaje = "Fallo" }), CancellationToken.None);

            var log = Guardado();
            Assert.Null(log.Usuario);
            Assert.Equal("[Cliente] - - Fallo", log.Mensaje);
            this.usuarioActual.DidNotReceive().GetUserName();
        }

        [Fact]
        public async Task Recorta_los_textos_demasiado_largos()
        {
            await Handler().Handle(new RegistrarErrorClienteCommand(new ErrorClienteDTO
            {
                Mensaje = new string('m', 5000),
                Detalle = new string('d', 20000),
                Direccion = "/" + new string('r', 1000),
            }), CancellationToken.None);

            string[] partes = Guardado().Mensaje.Split(Environment.NewLine);
            Assert.Equal($"[Cliente] /{new string('r', 499)} - {new string('m', 2000)}", partes[0]);
            Assert.Equal(new string('d', 8000), partes[1]);
        }

        [Theory]
        [InlineData(null)]
        [InlineData("")]
        [InlineData("   ")]
        public async Task Sin_mensaje_responde_LogClienteMensajeObligatorio_y_no_guarda_nada(string? mensaje)
        {
            var ex = await Assert.ThrowsAsync<ValidationException>(() => Handler().Handle(
                new RegistrarErrorClienteCommand(new ErrorClienteDTO { Mensaje = mensaje! }), CancellationToken.None));

            Assert.Equal("LogClienteMensajeObligatorio", ex.Codigo);
            Assert.Equal(string.Empty, ex.Mensaje);
            Assert.Null(ex.InnerException);
            await this.repositorio.DidNotReceive().Add(Arg.Any<MensajeLogDominio>(), Arg.Any<CancellationToken>());
        }

        [Fact]
        public async Task Un_cuerpo_vacio_responde_LogClienteMensajeObligatorio()
        {
            var ex = await Assert.ThrowsAsync<ValidationException>(() => Handler().Handle(
                new RegistrarErrorClienteCommand(null!), CancellationToken.None));

            Assert.Equal("LogClienteMensajeObligatorio", ex.Codigo);
        }
    }
}
