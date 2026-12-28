using System.Net.Http.Json;
using IrregularVerbs.DTO.Rondas;
using IrregularVerbs.DTO.Verbos;
using IrregularVerbs.Shared;
using Tests.IrregularVerbs.IntegrationTests.Cursos;
using Tests.IrregularVerbs.IntegrationTests.Support;
using Tests.IrregularVerbs.IntegrationTests.Verbos;

namespace Tests.IrregularVerbs.IntegrationTests.Rondas
{
    /// <summary>E04-HU03: lista y detalle de las rondas de un curso.</summary>
    [Collection(IntegrationCollection.Name)]
    [Trait("Category", "Integration")]
    public class ConsultaRondasApiTests(IrregularVerbsWebFactory factory)
    {
        private async Task<(int IdCurso, HttpClient Cliente, List<VerboDTO> Verbos)> PrepararAsync()
        {
            string email = TestApp.EmailUnico("consulta");
            int profesor = await factory.CrearCuentaAsync(email, roles: nameof(Rol.Profesor));
            int idCurso = await factory.GuardarCursoAsync(profesor);
            HttpClient cliente = await factory.IniciarSesionAsync(email);

            return (idCurso, cliente, await (await cliente.GetAsync("/api/verbos")).LeerAsync<List<VerboDTO>>());
        }

        private static async Task<int> CrearAsync(HttpClient cliente, int idCurso, string nombre, DateOnly inicio, params VerboDTO[] verbos)
            => await (await cliente.PostAsJsonAsync($"/api/cursos/{idCurso}/rondas", new CrearRondaRequest
            {
                Nombre = nombre,
                FechaInicio = inicio,
                FechaFin = inicio.AddDays(6),
                IdsVerbos = verbos.Select(v => v.Id).ToList(),
            })).LeerAsync<int>();

        [Fact]
        public async Task Lista_ordenada_y_detalle_con_los_verbos_nuevos()
        {
            var (idCurso, cliente, verbos) = await PrepararAsync();
            var dia = new DateOnly(2026, 12, 1);
            VerboDTO a = verbos[0], b = verbos[1], c = verbos[2];
            int primera = await CrearAsync(cliente, idCurso, "Uno", dia, b, a);
            int segunda = await CrearAsync(cliente, idCurso, "Dos", dia.AddDays(7), c, b, a);

            var lista = await (await cliente.GetAsync($"/api/cursos/{idCurso}/rondas")).LeerAsync<List<RondaResumenDTO>>();
            var detalle = await (await cliente.GetAsync($"/api/rondas/{segunda}")).LeerAsync<RondaDetalleDTO>();

            Assert.Equal([segunda, primera], lista.Select(r => r.Id));
            Assert.Equal(3, lista[0].NumeroVerbos);
            Assert.Null(lista[0].MaximoVerbosPrueba);
            // Orden alfabético del infinitivo, el mismo que el del catálogo.
            Assert.Equal([a.Id, b.Id, c.Id], detalle.Verbos.Select(v => v.Verbo.Id));
            Assert.Equal([false, false, true], detalle.Verbos.Select(v => v.EsNuevo));
            Assert.All(detalle.Verbos, v => Assert.True(v.Activo));
        }

        [Fact]
        public async Task En_un_curso_finalizado_se_ven_como_pasadas_o_no_abiertas()
        {
            var (idCurso, cliente, verbos) = await PrepararAsync();
            await CrearAsync(cliente, idCurso, "Antigua", new DateOnly(2000, 1, 1), verbos[0]);
            await CrearAsync(cliente, idCurso, "Futura", new DateOnly(2999, 1, 1), verbos[0]);
            await factory.SqlAsync($"UPDATE \"Cursos\" SET \"Finalizado\" = TRUE WHERE \"Id\" = {idCurso}");

            var lista = await (await cliente.GetAsync($"/api/cursos/{idCurso}/rondas")).LeerAsync<List<RondaResumenDTO>>();

            Assert.Equal([SituacionRonda.NoAbierta, SituacionRonda.Pasada], lista.Select(r => r.Situacion));
        }

        [Fact]
        public async Task Las_rondas_de_otro_profesor_no_se_encuentran()
        {
            var (idCurso, cliente, verbos) = await PrepararAsync();
            int id = await CrearAsync(cliente, idCurso, "Uno", new DateOnly(2026, 12, 1), verbos[0]);
            var otro = await PrepararAsync();

            var lista = await (await otro.Cliente.GetAsync($"/api/cursos/{idCurso}/rondas")).LeerPeticionInvalidaAsync();
            var detalle = await (await otro.Cliente.GetAsync($"/api/rondas/{id}")).LeerPeticionInvalidaAsync();

            Assert.Equal("CursoNoEncontrado", lista.CodigoError);
            Assert.Equal("RondaNoEncontrada", detalle.CodigoError);
        }
    }
}
