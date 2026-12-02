using System.Globalization;
using System.Resources;
using IrregularVerbs.Shared;
using RecursosApp = IrregularVerbs.Idioma.Textos;

namespace Tests.IrregularVerbs.UnitTests.Application.Idioma
{
    /// <summary>
    /// Vigila que el recurso de textos de la plataforma tenga las mismas claves en español (por defecto) y en catalán, y
    /// ningún valor vacío, para que una clave sin traducir no pase inadvertida.
    /// </summary>
    public class RecursoTextosTests
    {
        private static Dictionary<string, string> Cargar(CultureInfo cultura)
        {
            var manager = new ResourceManager("IrregularVerbs.Idioma.Recursos.Textos", typeof(RecursosApp).Assembly);

            // tryParents = false: solo las claves de ese fichero, sin que el catalán herede las del español.
            ResourceSet? set = manager.GetResourceSet(cultura, createIfNotExists: true, tryParents: false);

            Assert.NotNull(set);

            return set!.Cast<System.Collections.DictionaryEntry>()
                .ToDictionary(e => (string)e.Key, e => e.Value as string ?? string.Empty);
        }

        [Fact]
        public void Los_dos_ficheros_tienen_las_mismas_claves()
        {
            var es = Cargar(CultureInfo.InvariantCulture);
            var ca = Cargar(new CultureInfo("ca"));

            Assert.Empty(es.Keys.Except(ca.Keys));
            Assert.Empty(ca.Keys.Except(es.Keys));
        }

        [Fact]
        public void Ninguna_clave_tiene_el_valor_vacio()
        {
            foreach (var cultura in new[] { CultureInfo.InvariantCulture, new CultureInfo("ca") })
            {
                var vacias = Cargar(cultura).Where(e => string.IsNullOrWhiteSpace(e.Value)).Select(e => e.Key).ToList();

                Assert.True(vacias.Count == 0, $"Claves vacías en '{cultura.Name}': {string.Join(", ", vacias)}");
            }
        }

        [Theory]
        [InlineData("SQL_Error_Timeout")]
        [InlineData("ErrorSinPermiso")]
        [InlineData("ErrorInesperado")]
        [InlineData("UsuarioNoEncontrado")]
        [InlineData("UsuarioEmailEnUso")]
        [InlineData("RolDesconocido")]
        [InlineData("RolAdministradorPropio")]
        public void Existen_las_claves_que_devuelve_la_API_o_usa_el_cliente(string clave)
        {
            Assert.True(Cargar(CultureInfo.InvariantCulture).ContainsKey(clave));
            Assert.True(Cargar(new CultureInfo("ca")).ContainsKey(clave));
        }

        [Theory]
        [MemberData(nameof(RolesDelCatalogo))]
        public void Todo_rol_del_catalogo_tiene_texto_en_los_dos_idiomas(string rol)
        {
            string clave = "Rol" + rol;

            foreach (var cultura in new[] { CultureInfo.InvariantCulture, new CultureInfo("ca") })
            {
                bool tieneTexto = Cargar(cultura).TryGetValue(clave, out string? valor) && !string.IsNullOrWhiteSpace(valor);

                Assert.True(tieneTexto, $"Falta el texto '{clave}' del rol '{rol}' en el idioma '{(cultura.Name.Length == 0 ? "es" : cultura.Name)}'.");
            }
        }

        public static TheoryData<string> RolesDelCatalogo()
        {
            var datos = new TheoryData<string>();

            foreach (string rol in RolesPlataforma.Todos)
            {
                datos.Add(rol);
            }

            return datos;
        }
    }
}
