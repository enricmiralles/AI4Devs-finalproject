using IrregularVerbs.Domain.Usuario.Events;
using UsuarioDominio = IrregularVerbs.Domain.Usuario.Usuario;

namespace Tests.IrregularVerbs.UnitTests.Domain.Usuario
{
    public class UsuarioTests
    {
        [Fact]
        public void ActualizarDatos_guarda_nombre_y_apellidos_sin_espacios_sobrantes()
        {
            var usuario = new UsuarioDominio("ana@ejemplo.es", "ana@ejemplo.es", DateTime.UtcNow, "Ana", "Pérez", "");

            usuario.ActualizarDatos("  Anna  ", "  Puig  ");

            Assert.Equal("Anna", usuario.Nombre);
            Assert.Equal("Puig", usuario.Apellidos);
            Assert.Equal("Anna Puig", usuario.NombreCompleto);
        }

        [Theory]
        [InlineData(null)]
        [InlineData("")]
        [InlineData("   ")]
        public void ActualizarDatos_sin_apellidos_los_deja_vacios(string? apellidos)
        {
            var usuario = new UsuarioDominio("ana@ejemplo.es", "ana@ejemplo.es", DateTime.UtcNow, "Ana", "Pérez", "");

            usuario.ActualizarDatos(null, apellidos);

            Assert.Equal(string.Empty, usuario.Nombre);
            Assert.Null(usuario.Apellidos);
        }

        [Fact]
        public void ActualizarDatos_no_cambia_el_email_ni_el_nombre_de_usuario()
        {
            var usuario = new UsuarioDominio("ana@ejemplo.es", "ana@ejemplo.es", DateTime.UtcNow, "Ana", null, "");

            usuario.ActualizarDatos("Otra", "Persona");

            Assert.Equal("ana@ejemplo.es", usuario.Email);
            Assert.Equal("ana@ejemplo.es", usuario.UserName);
        }

        [Fact]
        public void PrepararBorrado_registra_el_evento_con_la_cuenta()
        {
            var usuario = new UsuarioDominio("ana@ejemplo.es", "ana@ejemplo.es", DateTime.UtcNow, "Ana", null, "") { Id = 7 };

            usuario.PrepararBorrado();

            var evento = Assert.IsType<UsuarioEliminadoEvent>(Assert.Single(usuario.Events));
            Assert.Equal(7, evento.IdUsuario);
            Assert.Equal("ana@ejemplo.es", evento.UserName);
        }
    }
}
