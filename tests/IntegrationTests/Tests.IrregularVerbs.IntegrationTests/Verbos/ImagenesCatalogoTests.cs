using System.Buffers.Binary;
using IrregularVerbs.Application.Verbos;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using DbContext = IrregularVerbs.Infrastructure.Persistence.DBContext.DbContext;

namespace Tests.IrregularVerbs.IntegrationTests.Verbos
{
    /// <summary>
    /// Las imágenes del catálogo llegan con la versión: cada una indicada en la tabla existe y cumple los límites, y no sobra
    /// ninguna. Los demás tests no guardan verbos con imagen.
    /// </summary>
    [Collection(IntegrationCollection.Name)]
    [Trait("Category", "Integration")]
    public class ImagenesCatalogoTests(IrregularVerbsWebFactory factory)
    {
        private const int LadoMaximo = 800;
        private const int BytesMaximos = 200 * 1024;

        private static string Carpeta()
        {
            var carpeta = new DirectoryInfo(AppContext.BaseDirectory);
            while (!File.Exists(Path.Combine(carpeta!.FullName, "IrregularVerbs.slnx")))
            {
                carpeta = carpeta.Parent;
            }

            return Path.Combine(carpeta.FullName, "src", "IrregularVerbsWeb", "wwwroot", VerboMapeo.CarpetaImagenes);
        }

        [Fact]
        public async Task Las_imagenes_de_la_tabla_y_los_ficheros_coinciden_y_cumplen_los_limites()
        {
            using var scope = factory.Services.CreateScope();
            var db = scope.ServiceProvider.GetRequiredService<DbContext>();
            List<string> enLaTabla = await db.Verbos.Where(v => v.Imagen != null).Select(v => v.Imagen!).ToListAsync();

            List<string> ficheros = Directory.GetFiles(Carpeta())
                .Select(f => Path.GetFileName(f))
                .Where(f => f != ".gitkeep")
                .ToList();

            Assert.Equal(enLaTabla.Order(StringComparer.Ordinal), ficheros.Order(StringComparer.Ordinal));

            foreach (string fichero in ficheros)
            {
                byte[] imagen = await File.ReadAllBytesAsync(Path.Combine(Carpeta(), fichero));

                // Firma PNG y, en la cabecera IHDR, anchura y altura.
                Assert.True(imagen.AsSpan().StartsWith((ReadOnlySpan<byte>)[0x89, 0x50, 0x4E, 0x47, 0x0D, 0x0A, 0x1A, 0x0A]), $"{fichero} no es PNG");
                Assert.True(imagen.Length <= BytesMaximos, $"{fichero} supera los 200 KB");
                int lado = Math.Max(BinaryPrimitives.ReadInt32BigEndian(imagen.AsSpan(16)), BinaryPrimitives.ReadInt32BigEndian(imagen.AsSpan(20)));
                Assert.True(lado <= LadoMaximo, $"{fichero} supera los {LadoMaximo} px");
            }
        }
    }
}
