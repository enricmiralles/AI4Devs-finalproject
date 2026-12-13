using System.ComponentModel.DataAnnotations;
using System.Globalization;
using IrregularVerbs.DTO.Usuarios;

namespace Tests.IrregularVerbs.UnitTests.Application.DTO
{
    /// <summary>Reglas de DataAnnotations de los DTO que usan los formularios del cliente.</summary>
    public class ValidacionFormulariosDtoTests
    {
        private static List<ValidationResult> Validar(object modelo)
        {
            var resultados = new List<ValidationResult>();
            Validator.TryValidateObject(modelo, new ValidationContext(modelo), resultados, validateAllProperties: true);

            return resultados;
        }

        [Fact]
        public void CrearUsuario_Rechaza_email_vacio_o_con_formato_invalido()
        {
            Assert.Single(Validar(new CrearUsuarioRequest { Nombre = "Ana", Apellidos = "Gil", Email = "" }));
            Assert.Single(Validar(new CrearUsuarioRequest { Nombre = "Ana", Apellidos = "Gil", Email = "no-es-un-email" }));
            Assert.Empty(Validar(new CrearUsuarioRequest { Nombre = "Ana", Apellidos = "Gil", Email = "a@b.es" }));
        }

        [Fact]
        public void CrearUsuario_Las_contrasenas_deben_coincidir_y_tener_entre_6_y_100_caracteres()
        {
            var valido = new CrearUsuarioRequest { Nombre = "Ana", Apellidos = "Gil", Email = "a@b.es", Password = "secreto", ConfirmarPassword = "secreto" };
            Assert.Empty(Validar(valido));

            Assert.Single(Validar(new CrearUsuarioRequest { Nombre = "Ana", Apellidos = "Gil", Email = "a@b.es", Password = "secreto", ConfirmarPassword = "otra" }));
            Assert.Single(Validar(new CrearUsuarioRequest { Nombre = "Ana", Apellidos = "Gil", Email = "a@b.es", Password = "abc", ConfirmarPassword = "abc" }));
            Assert.Empty(Validar(new CrearUsuarioRequest { Nombre = "Ana", Apellidos = "Gil", Email = "a@b.es" }));
        }

        [Theory]
        [InlineData("josé@ejemplo.es")]
        [InlineData("nuñez@ejemplo.es")]
        [InlineData("françois@ejemplo.es")]
        public void El_correo_no_admite_acentos_porque_es_el_nombre_de_usuario(string email)
        {
            Assert.Single(Validar(new CrearUsuarioRequest { Nombre = "Ana", Apellidos = "Gil", Email = email }));
            Assert.Single(Validar(new global::IrregularVerbs.DTO.Auth.RegisterInputModel { Email = email, Password = "secreto", ConfirmPassword = "secreto" }));
            Assert.Empty(Validar(new CrearUsuarioRequest { Nombre = "Ana", Apellidos = "Gil", Email = "jose.nunez+prueba@ejemplo.es" }));
        }

        // E01-HU06 R1, R9, CA4
        [Fact]
        public void CrearUsuario_El_nombre_y_los_apellidos_son_obligatorios_y_admiten_como_maximo_200_caracteres()
        {
            Assert.Single(Validar(new CrearUsuarioRequest { Email = "a@b.es", Apellidos = "Gil" }));
            Assert.Single(Validar(new CrearUsuarioRequest { Email = "a@b.es", Nombre = "Ana" }));
            Assert.Single(Validar(new CrearUsuarioRequest { Email = "a@b.es", Nombre = "Ana", Apellidos = new string('a', 201) }));
            Assert.Empty(Validar(new CrearUsuarioRequest { Email = "a@b.es", Nombre = "Ana", Apellidos = new string('a', 200) }));
            Assert.Single(Validar(new CrearUsuarioRequest { Nombre = "Ana", Apellidos = "Gil", Email = new string('a', 196) + "@b.es" }));
        }

        [Fact]
        public void CrearUsuario_El_nombre_admite_como_maximo_200_caracteres()
        {
            Assert.Single(Validar(new CrearUsuarioRequest { Apellidos = "Gil", Email = "a@b.es", Nombre = new string('a', 201) }));
            Assert.Empty(Validar(new CrearUsuarioRequest { Apellidos = "Gil", Email = "a@b.es", Nombre = new string('a', 200) }));
        }

        [Theory]
        [InlineData("es")]
        [InlineData("ca")]
        public void Los_mensajes_de_error_y_las_etiquetas_se_resuelven_en_el_idioma_de_la_cultura(string cultura)
        {
            var anterior = CultureInfo.CurrentUICulture;
            CultureInfo.CurrentUICulture = new CultureInfo(cultura);

            try
            {
                var errores = Validar(new CrearUsuarioRequest { Nombre = "Ana", Apellidos = "Gil", Email = "", Password = "abc", ConfirmarPassword = "otra" });

                Assert.NotEmpty(errores);
                Assert.All(errores, e =>
                {
                    Assert.False(string.IsNullOrWhiteSpace(e.ErrorMessage));
                    Assert.DoesNotContain("ConfirmarPassword", e.ErrorMessage);
                });
            }
            finally
            {
                CultureInfo.CurrentUICulture = anterior;
            }
        }
    }
}
