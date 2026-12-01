using System.Xml.Linq;

namespace Tests.IrregularVerbs.UnitTests.Application.Arquitectura
{
    /// <summary>
    /// Vigila la inversión de dependencias de la arquitectura: cada proyecto de <c>src</c> solo puede referenciar los
    /// proyectos que declara la tabla "Referencias entre proyectos" de AGENTS.md. Una <c>ProjectReference</c> nueva que
    /// no esté en <see cref="Permitidas"/> hace fallar el test e indica proyecto y referencia.
    /// </summary>
    public class ReferenciasProyectosTests
    {
        /// <summary>Referencias directas permitidas de cada proyecto (misma tabla que AGENTS.md).</summary>
        private static readonly Dictionary<string, string[]> Permitidas = new()
        {
            ["IrregularVerbs.Shared"] = [],
            ["IrregularVerbs.Idioma"] = [],
            ["IrregularVerbs.Domain"] = ["IrregularVerbs.Shared"],
            ["IrregularVerbs.DTO"] = ["IrregularVerbs.Idioma", "IrregularVerbs.Shared"],
            ["IrregularVerbs.Application"] = ["IrregularVerbs.Domain", "IrregularVerbs.DTO"],
            ["IrregularVerbs.Infrastructure"] = ["IrregularVerbs.Application"],
            ["IrregularVerbsWeb.Client"] = ["IrregularVerbs.DTO", "IrregularVerbs.Idioma"],
            ["IrregularVerbsWeb"] = ["IrregularVerbs.Infrastructure", "IrregularVerbsWeb.Client"],
        };

        private static string RaizRepositorio()
        {
            var directorio = new DirectoryInfo(AppContext.BaseDirectory);

            while (directorio is not null && !directorio.GetFiles("*.slnx").Any())
                directorio = directorio.Parent;

            Assert.True(directorio is not null, "No se encuentra la raíz del repositorio (fichero .slnx).");

            return directorio!.FullName;
        }

        /// <summary>Proyecto → nombres de los proyectos que referencia directamente.</summary>
        private static Dictionary<string, List<string>> LeerReferencias()
        {
            var src = Path.Combine(RaizRepositorio(), "src");

            return Directory.GetFiles(src, "*.csproj", SearchOption.AllDirectories)
                .Where(ruta => !ruta.Split(Path.DirectorySeparatorChar).Contains("obj"))
                .ToDictionary(
                    ruta => Path.GetFileNameWithoutExtension(ruta),
                    ruta => XDocument.Load(ruta)
                        .Descendants("ProjectReference")
                        .Select(e => (string)e.Attribute("Include")!)
                        // Las rutas de los .csproj llevan '\' aunque se lean en Linux.
                        .Select(incluido => Path.GetFileNameWithoutExtension(incluido.Replace('\\', '/')))
                        .ToList());
        }

        [Fact]
        public void Todos_los_proyectos_de_src_estan_en_la_tabla_de_dependencias()
        {
            var sinDeclarar = LeerReferencias().Keys.Except(Permitidas.Keys).ToList();
            var inexistentes = Permitidas.Keys.Except(LeerReferencias().Keys).ToList();

            Assert.True(sinDeclarar.Count == 0,
                $"Proyectos de src sin declarar en la tabla de dependencias (AGENTS.md y este test): {string.Join(", ", sinDeclarar)}");
            Assert.True(inexistentes.Count == 0,
                $"Proyectos de la tabla que ya no existen en src: {string.Join(", ", inexistentes)}");
        }

        [Fact]
        public void Ningun_proyecto_referencia_a_otro_que_no_tenga_permitido()
        {
            var prohibidas = LeerReferencias()
                .Where(p => Permitidas.ContainsKey(p.Key))
                .SelectMany(p => p.Value
                    .Where(referencia => !Permitidas[p.Key].Contains(referencia))
                    .Select(referencia => $"{p.Key} -> {referencia}"))
                .ToList();

            Assert.True(prohibidas.Count == 0,
                "Referencias entre proyectos que rompen la inversión de dependencias (ver \"Referencias entre proyectos\" en AGENTS.md): "
                + string.Join("; ", prohibidas));
        }
    }
}
