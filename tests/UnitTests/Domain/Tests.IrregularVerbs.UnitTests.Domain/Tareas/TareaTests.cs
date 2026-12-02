using IrregularVerbs.Domain.Tareas;
using IrregularVerbs.Domain.Tareas.Events;
using IrregularVerbs.Shared;
using IrregularVerbs.Shared.Exceptions;

namespace Tests.IrregularVerbs.UnitTests.Domain.Tareas
{
    public class TareaTests
    {
        private static void AssertClave(string clave, ValidationException ex)
        {
            Assert.Equal(clave, ex.Codigo);
            Assert.Equal(string.Empty, ex.Mensaje);
            Assert.Null(ex.InnerException);
        }

        [Fact]
        public void Crear_guarda_los_datos_y_registra_el_evento_de_tarea_creada()
        {
            var tarea = new Tarea("  Llamar  ", EstadoTarea.EnCurso, 5);

            Assert.Equal("Llamar", tarea.Nombre);
            Assert.Equal(EstadoTarea.EnCurso, tarea.Estado);
            Assert.Equal(5, tarea.IdCliente);
            var evento = Assert.IsType<TareaCreadaEvent>(Assert.Single(tarea.Events));
            Assert.Equal(5, evento.IdCliente);
        }

        [Theory]
        [InlineData("")]
        [InlineData("   ")]
        [InlineData(null)]
        public void Crear_rechaza_un_nombre_vacio(string? nombre)
        {
            AssertClave("TareaNombreObligatorio", Assert.Throws<ValidationException>(() => new Tarea(nombre!, EstadoTarea.Pendiente, 1)));
        }

        [Fact]
        public void Crear_rechaza_un_nombre_demasiado_largo_un_estado_desconocido_y_un_cliente_sin_indicar()
        {
            AssertClave("TareaNombreLongitud", Assert.Throws<ValidationException>(() => new Tarea(new string('a', Tarea.NombreLongitudMaxima + 1), EstadoTarea.Pendiente, 1)));
            AssertClave("TareaEstadoNoValido", Assert.Throws<ValidationException>(() => new Tarea("x", (EstadoTarea)99, 1)));
            AssertClave("ClienteNoEncontrado", Assert.Throws<ValidationException>(() => new Tarea("x", EstadoTarea.Pendiente, 0)));
        }

        [Fact]
        public void Editar_cambia_los_datos_y_no_registra_eventos()
        {
            var tarea = new Tarea("Llamar", EstadoTarea.Pendiente, 1);
            tarea.ClearEvents();

            tarea.Editar("Escribir", EstadoTarea.Completado, 2);

            Assert.Equal("Escribir", tarea.Nombre);
            Assert.Equal(EstadoTarea.Completado, tarea.Estado);
            Assert.Equal(2, tarea.IdCliente);
            Assert.Empty(tarea.Events);
        }

        [Fact]
        public void Editar_con_datos_no_validos_no_cambia_la_tarea()
        {
            var tarea = new Tarea("Llamar", EstadoTarea.Pendiente, 1);

            Assert.Throws<ValidationException>(() => tarea.Editar("Escribir", EstadoTarea.Completado, 0));
            Assert.Throws<ValidationException>(() => tarea.Editar("", EstadoTarea.Completado, 2));

            Assert.Equal("Llamar", tarea.Nombre);
            Assert.Equal(EstadoTarea.Pendiente, tarea.Estado);
            Assert.Equal(1, tarea.IdCliente);
        }
    }
}
