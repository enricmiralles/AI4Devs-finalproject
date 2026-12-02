using IrregularVerbs.Domain.Clientes;
using IrregularVerbs.Domain.Clientes.Events;
using IrregularVerbs.Shared;
using IrregularVerbs.Shared.Exceptions;

namespace Tests.IrregularVerbs.UnitTests.Domain.Clientes
{
    public class ClienteTests
    {
        private static void AssertClave(string clave, ValidationException ex)
        {
            Assert.Equal(clave, ex.Codigo);
            Assert.Equal(string.Empty, ex.Mensaje);
            Assert.Null(ex.InnerException);
        }

        [Fact]
        public void Crear_guarda_el_nombre_sin_espacios_sobrantes_y_el_estado()
        {
            var cliente = new Cliente("  Acme  ", EstadoCliente.Potencial);

            Assert.Equal("Acme", cliente.Nombre);
            Assert.Equal(EstadoCliente.Potencial, cliente.Estado);
        }

        [Theory]
        [InlineData("")]
        [InlineData("   ")]
        [InlineData(null)]
        public void Crear_rechaza_un_nombre_vacio(string? nombre)
        {
            var ex = Assert.Throws<ValidationException>(() => new Cliente(nombre!, EstadoCliente.Activo));

            AssertClave("ClienteNombreObligatorio", ex);
        }

        [Fact]
        public void Crear_rechaza_un_nombre_mas_largo_que_el_maximo()
        {
            var ex = Assert.Throws<ValidationException>(() => new Cliente(new string('a', Cliente.NombreLongitudMaxima + 1), EstadoCliente.Activo));

            AssertClave("ClienteNombreLongitud", ex);
            Assert.Equal(Cliente.NombreLongitudMaxima, new Cliente(new string('a', Cliente.NombreLongitudMaxima), EstadoCliente.Activo).Nombre.Length);
        }

        [Fact]
        public void Crear_rechaza_un_estado_desconocido()
        {
            var ex = Assert.Throws<ValidationException>(() => new Cliente("Acme", (EstadoCliente)99));

            AssertClave("ClienteEstadoNoValido", ex);
        }

        [Fact]
        public void Editar_cambia_el_nombre_y_el_estado()
        {
            var cliente = new Cliente("Acme", EstadoCliente.Potencial);

            cliente.Editar("Acme SL", EstadoCliente.Activo);

            Assert.Equal("Acme SL", cliente.Nombre);
            Assert.Equal(EstadoCliente.Activo, cliente.Estado);
        }

        [Fact]
        public void Editar_con_datos_no_validos_no_cambia_el_cliente()
        {
            var cliente = new Cliente("Acme", EstadoCliente.Potencial);

            Assert.Throws<ValidationException>(() => cliente.Editar(" ", EstadoCliente.Activo));
            Assert.Throws<ValidationException>(() => cliente.Editar("Otro", (EstadoCliente)99));

            Assert.Equal("Acme", cliente.Nombre);
            Assert.Equal(EstadoCliente.Potencial, cliente.Estado);
        }

        [Theory]
        [InlineData(EstadoCliente.Potencial, EstadoCliente.Activo, true)]
        [InlineData(EstadoCliente.Activo, EstadoCliente.Activo, false)]
        [InlineData(EstadoCliente.Obsoleto, EstadoCliente.Obsoleto, false)]
        public void ActivarSiEsPotencial_solo_cambia_a_un_cliente_potencial(EstadoCliente antes, EstadoCliente despues, bool cambia)
        {
            var cliente = new Cliente("Acme", antes);

            Assert.Equal(cambia, cliente.ActivarSiEsPotencial());
            Assert.Equal(despues, cliente.Estado);
        }

        [Fact]
        public void PrepararBorrado_registra_el_evento_de_cliente_eliminado_y_el_de_cambio()
        {
            var cliente = new Cliente("Acme", EstadoCliente.Activo);
            cliente.ClearEvents();

            cliente.PrepararBorrado();

            Assert.Collection(
                cliente.Events,
                e => Assert.IsType<ClienteEliminadoEvent>(e),
                e => Assert.Equal(TipoCambioEntidad.Baja, Assert.IsType<ClienteCambiadoEvent>(e).Tipo));
        }

        [Fact]
        public void Crear_registra_el_evento_de_cambio_de_alta()
        {
            var cliente = new Cliente("Acme", EstadoCliente.Activo);

            var evento = Assert.IsType<ClienteCambiadoEvent>(Assert.Single(cliente.Events));
            Assert.Equal(TipoCambioEntidad.Alta, evento.Tipo);
        }

        [Fact]
        public void El_evento_de_cambio_lee_el_id_del_cliente_al_tratarlo()
        {
            // En un alta el id lo asigna la BD al guardar, después de registrar el evento.
            var cliente = new Cliente("Acme", EstadoCliente.Activo);
            var evento = Assert.IsType<ClienteCambiadoEvent>(Assert.Single(cliente.Events));

            typeof(Cliente).GetProperty(nameof(Cliente.Id))!.SetValue(cliente, 42L);

            Assert.Equal(42, evento.IdCliente);
        }

        [Fact]
        public void Editar_registra_el_evento_de_cambio_de_modificacion()
        {
            var cliente = new Cliente("Acme", EstadoCliente.Potencial);
            cliente.ClearEvents();

            cliente.Editar("Acme SL", EstadoCliente.Activo);

            Assert.Equal(TipoCambioEntidad.Modificacion, Assert.IsType<ClienteCambiadoEvent>(Assert.Single(cliente.Events)).Tipo);
        }

        [Fact]
        public void Editar_con_datos_no_validos_no_registra_eventos()
        {
            var cliente = new Cliente("Acme", EstadoCliente.Potencial);
            cliente.ClearEvents();

            Assert.Throws<ValidationException>(() => cliente.Editar(" ", EstadoCliente.Activo));

            Assert.Empty(cliente.Events);
        }

        [Theory]
        [InlineData(EstadoCliente.Potencial, true)]
        [InlineData(EstadoCliente.Activo, false)]
        [InlineData(EstadoCliente.Obsoleto, false)]
        public void ActivarSiEsPotencial_solo_registra_el_evento_de_cambio_si_cambia(EstadoCliente antes, bool cambia)
        {
            var cliente = new Cliente("Acme", antes);
            cliente.ClearEvents();

            cliente.ActivarSiEsPotencial();

            Assert.Equal(cambia ? 1 : 0, cliente.Events.OfType<ClienteCambiadoEvent>().Count(e => e.Tipo == TipoCambioEntidad.Modificacion));
        }
    }
}
