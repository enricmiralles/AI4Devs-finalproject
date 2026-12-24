using IrregularVerbs.Domain.Verbos;
using IrregularVerbs.Shared;
using IrregularVerbs.Shared.Exceptions;

namespace Tests.IrregularVerbs.UnitTests.Domain.Verbos
{
    public class VerboTests
    {
        private static Verbo Crear(params string[] traducciones) => new(
            new FormaVerbo(CampoVerbo.Infinitivo, "take"),
            new FormaVerbo(CampoVerbo.PasadoSimple, "took"),
            new FormaVerbo(CampoVerbo.Participio, "taken"),
            traducciones,
            new DateTime(2026, 12, 24, 0, 0, 0, DateTimeKind.Utc));

        // La marca y el id los pone la base de datos o una corrección por SQL: se simulan por reflexión.
        private static void Fijar(TraduccionVerbo traduccion, int id, bool esPrincipal)
        {
            typeof(TraduccionVerbo).GetProperty(nameof(TraduccionVerbo.Id))!.SetValue(traduccion, id);
            typeof(TraduccionVerbo).GetProperty(nameof(TraduccionVerbo.EsPrincipal))!.SetValue(traduccion, esPrincipal);
        }

        [Fact]
        public void Nace_activo_y_con_sus_tres_formas()
        {
            Verbo verbo = Crear("coger");

            Assert.True(verbo.Activo);
            Assert.Equal(("take", "took", "taken"), (verbo.Infinitivo.Palabra1, verbo.PasadoSimple.Palabra1, verbo.Participio.Palabra1));
        }

        [Fact]
        public void La_primera_traduccion_es_la_unica_principal()
        {
            Verbo verbo = Crear("coger", "agafar", "prendre");

            Assert.Equal("coger", Assert.Single(verbo.Traducciones, t => t.EsPrincipal).Texto);
            Assert.Equal("coger", verbo.TraduccionPrincipal!.Texto);
        }

        [Fact]
        public void CA10_sin_ninguna_marcada_es_la_de_menor_id()
        {
            Verbo verbo = Crear("agafar", "coger");
            List<TraduccionVerbo> traducciones = verbo.Traducciones.ToList();
            Fijar(traducciones[0], 2, false);
            Fijar(traducciones[1], 1, false);

            Assert.Equal("coger", verbo.TraduccionPrincipal!.Texto);
        }

        [Fact]
        public void CA11_con_varias_marcadas_es_la_de_menor_id_de_ellas()
        {
            Verbo verbo = Crear("coger", "agafar", "prendre");
            List<TraduccionVerbo> traducciones = verbo.Traducciones.ToList();
            Fijar(traducciones[0], 1, false);
            Fijar(traducciones[1], 2, true);
            Fijar(traducciones[2], 3, true);

            Assert.Equal("agafar", verbo.TraduccionPrincipal!.Texto);
        }

        [Fact]
        public void Necesita_al_menos_una_traduccion()
        {
            Assert.Equal("VerboTraduccionObligatoria", Assert.Throws<ValidationException>(() => Crear()).Codigo);
        }

        [Theory]
        [InlineData("nadar", "Nadar")]
        [InlineData("nadar", "  nadar ")]
        public void Rechaza_traducciones_repetidas(string primera, string segunda)
        {
            Assert.Equal("VerboTraduccionRepetida", Assert.Throws<ValidationException>(() => Crear(primera, segunda)).Codigo);
        }

        [Theory]
        [InlineData("adonar-se")]
        [InlineData("posar-se d'acord")]
        [InlineData("col·locar")]
        [InlineData("reír")]
        public void Admite_los_signos_de_las_traducciones(string traduccion)
        {
            Assert.Equal(traduccion, Crear(traduccion).TraduccionPrincipal!.Texto);
        }

        [Theory]
        [InlineData("")]
        [InlineData("-")]
        [InlineData("nadar, nedar")]
        [InlineData("nadar2")]
        [InlineData("¿nadar?")]
        public void Rechaza_una_traduccion_no_valida(string traduccion)
        {
            Assert.Equal("VerboTraduccionNoValida", Assert.Throws<ValidationException>(() => Crear(traduccion)).Codigo);
        }

        [Fact]
        public void La_traduccion_admite_hasta_100_caracteres()
        {
            _ = Crear(new string('a', 100));

            Assert.Throws<ValidationException>(() => Crear(new string('a', 101)));
        }

        [Fact]
        public void Cada_forma_va_en_su_sitio()
        {
            var infinitivo = new FormaVerbo(CampoVerbo.Infinitivo, "take");

            Assert.Throws<ValidationException>(() => new Verbo(infinitivo, infinitivo, infinitivo, ["coger"], DateTime.UtcNow));
        }
    }
}
