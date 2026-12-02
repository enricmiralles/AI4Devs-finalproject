using IrregularVerbs.Application.Tareas.Commands;
using IrregularVerbs.Application.Tareas.IRepositories;
using IrregularVerbs.DTO.Tareas;
using IrregularVerbs.Shared;
using IrregularVerbs.Shared.Exceptions;
using TareaDominio = IrregularVerbs.Domain.Tareas.Tarea;

namespace Tests.IrregularVerbs.UnitTests.Application.Tareas.Commands
{
    public class TareaCommandsTests
    {
        private readonly IRepositoryTarea repositorio = Substitute.For<IRepositoryTarea>();

        [Fact]
        public async Task Crear_guarda_la_tarea_y_devuelve_sus_datos()
        {
            var handler = new CrearTareaCommandHandler(this.repositorio);

            var dto = await handler.Handle(
                new CrearTareaCommand(new GuardarTareaRequest { Nombre = " Llamar ", Estado = EstadoTarea.EnCurso, IdCliente = 4 }),
                CancellationToken.None);

            Assert.Equal("Llamar", dto.Nombre);
            Assert.Equal(EstadoTarea.EnCurso, dto.Estado);
            Assert.Equal(4, dto.IdCliente);
            await this.repositorio.Received(1).Add(
                Arg.Is<TareaDominio>(t => t.Nombre == "Llamar" && t.IdCliente == 4), Arg.Any<CancellationToken>());
        }

        [Fact]
        public async Task Crear_sin_cliente_no_guarda_nada()
        {
            var handler = new CrearTareaCommandHandler(this.repositorio);

            var ex = await Assert.ThrowsAsync<ValidationException>(() => handler.Handle(
                new CrearTareaCommand(new GuardarTareaRequest { Nombre = "Llamar" }), CancellationToken.None));

            Assert.Equal("ClienteNoEncontrado", ex.Codigo);
            await this.repositorio.DidNotReceive().Add(Arg.Any<TareaDominio>(), Arg.Any<CancellationToken>());
        }

        [Fact]
        public async Task Actualizar_cambia_la_tarea_y_guarda()
        {
            this.repositorio.Obtener(7, Arg.Any<CancellationToken>()).Returns(new TareaDominio("Llamar", EstadoTarea.Pendiente, 1));
            var handler = new ActualizarTareaCommandHandler(this.repositorio);

            var dto = await handler.Handle(
                new ActualizarTareaCommand(7, new GuardarTareaRequest { Nombre = "Escribir", Estado = EstadoTarea.Completado, IdCliente = 2 }),
                CancellationToken.None);

            Assert.Equal("Escribir", dto.Nombre);
            Assert.Equal(EstadoTarea.Completado, dto.Estado);
            Assert.Equal(2, dto.IdCliente);
            await this.repositorio.Received(1).SaveChangesAsync(Arg.Any<CancellationToken>());
        }

        [Fact]
        public async Task Actualizar_y_eliminar_una_tarea_inexistente_responden_tarea_no_encontrada()
        {
            this.repositorio.Obtener(7, Arg.Any<CancellationToken>()).Returns((TareaDominio?)null);

            var ex1 = await Assert.ThrowsAsync<ValidationException>(() => new ActualizarTareaCommandHandler(this.repositorio).Handle(
                new ActualizarTareaCommand(7, new GuardarTareaRequest { Nombre = "x", IdCliente = 1 }), CancellationToken.None));
            var ex2 = await Assert.ThrowsAsync<ValidationException>(() => new EliminarTareaCommandHandler(this.repositorio).Handle(
                new EliminarTareaCommand(7), CancellationToken.None));

            Assert.Equal("TareaNoEncontrada", ex1.Codigo);
            Assert.Equal("TareaNoEncontrada", ex2.Codigo);
            await this.repositorio.DidNotReceive().SaveChangesAsync(Arg.Any<CancellationToken>());
            await this.repositorio.DidNotReceive().Delete(Arg.Any<TareaDominio>(), Arg.Any<CancellationToken>());
        }

        [Fact]
        public async Task Eliminar_borra_la_tarea()
        {
            var tarea = new TareaDominio("Llamar", EstadoTarea.Pendiente, 1);
            this.repositorio.Obtener(7, Arg.Any<CancellationToken>()).Returns(tarea);

            await new EliminarTareaCommandHandler(this.repositorio).Handle(new EliminarTareaCommand(7), CancellationToken.None);

            await this.repositorio.Received(1).Delete(tarea, Arg.Any<CancellationToken>());
        }
    }
}
