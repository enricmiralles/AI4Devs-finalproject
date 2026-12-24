using IrregularVerbs.Application.Verbos;
using IrregularVerbs.Domain.Verbos;
using IrregularVerbs.DTO.Verbos;
using IrregularVerbs.Shared;

namespace Tests.IrregularVerbs.UnitTests.Application.Verbos
{
    public class VerboMapeoTests
    {
        private static Verbo Crear(string? imagen = null, params string[] traducciones) => new(
            new FormaVerbo(CampoVerbo.Infinitivo, "be"),
            new FormaVerbo(CampoVerbo.PasadoSimple, "was", "were", CombinacionPalabras.Ambas),
            new FormaVerbo(CampoVerbo.Participio, "been"),
            traducciones.Length > 0 ? traducciones : ["ser", "estar"],
            DateTime.UtcNow,
            imagen);

        private static void Fijar(TraduccionVerbo traduccion, int id, bool esPrincipal)
        {
            typeof(TraduccionVerbo).GetProperty(nameof(TraduccionVerbo.Id))!.SetValue(traduccion, id);
            typeof(TraduccionVerbo).GetProperty(nameof(TraduccionVerbo.EsPrincipal))!.SetValue(traduccion, esPrincipal);
        }

        [Fact]
        public void Mapea_las_formas_y_su_combinacion()
        {
            VerboDTO dto = Crear().ADto();

            Assert.Equal(("be", null, CombinacionPalabras.Una), (dto.Infinitivo.Palabra1, dto.Infinitivo.Palabra2, dto.Infinitivo.Combinacion));
            Assert.Equal(("was", "were", CombinacionPalabras.Ambas), (dto.PasadoSimple.Palabra1, dto.PasadoSimple.Palabra2, dto.PasadoSimple.Combinacion));
            Assert.Equal("been", dto.Participio.Palabra1);
        }

        [Fact]
        public void CA9_con_imagen_da_la_ruta_y_sin_imagen_null()
        {
            Assert.Equal("imagenes/verbos/be.png", Crear("be.png").ADto().Imagen);
            Assert.Null(Crear().ADto().Imagen);
        }

        [Theory]
        [InlineData(false, false, false, "ser")]
        [InlineData(false, true, true, "estar")]
        [InlineData(true, false, false, "ser")]
        public void CA10_CA11_exactamente_una_traduccion_principal(bool primera, bool segunda, bool tercera, string esperada)
        {
            Verbo verbo = Crear(null, "ser", "estar", "ésser");
            List<TraduccionVerbo> traducciones = verbo.Traducciones.ToList();
            Fijar(traducciones[0], 1, primera);
            Fijar(traducciones[1], 2, segunda);
            Fijar(traducciones[2], 3, tercera);

            VerboDTO dto = verbo.ADto();

            Assert.Equal(esperada, Assert.Single(dto.Traducciones, t => t.EsPrincipal).Texto);
            Assert.Equal(3, dto.Traducciones.Count);
        }
    }
}
