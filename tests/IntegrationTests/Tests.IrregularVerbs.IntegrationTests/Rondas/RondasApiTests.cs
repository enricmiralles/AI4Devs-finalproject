using System.Net;
using System.Net.Http.Json;
using System.Text;
using IrregularVerbs.Application.Rondas.IRepositories;
using IrregularVerbs.Domain.Rondas;
using IrregularVerbs.DTO.Cursos;
using IrregularVerbs.DTO.Rondas;
using IrregularVerbs.DTO.Verbos;
using IrregularVerbs.Shared;
using IrregularVerbs.Shared.Exceptions;
using Microsoft.Extensions.DependencyInjection;
using Tests.IrregularVerbs.IntegrationTests.Cursos;
using Tests.IrregularVerbs.IntegrationTests.Support;
using Tests.IrregularVerbs.IntegrationTests.Verbos;

namespace Tests.IrregularVerbs.IntegrationTests.Rondas
{
    /// <summary>E04-HU01: <c>GET /api/verbos</c> y <c>POST /api/cursos/{id}/rondas</c>.</summary>
    [Collection(IntegrationCollection.Name)]
    [Trait("Category", "Integration")]
    public class RondasApiTests(IrregularVerbsWebFactory factory)
    {
        private async Task<(int IdCurso, HttpClient Cliente, int[] Verbos)> PrepararAsync()
        {
            string email = TestApp.EmailUnico("rondas");
            int profesor = await factory.CrearCuentaAsync(email, roles: nameof(Rol.Profesor));
            int idCurso = await factory.GuardarCursoAsync(profesor);
            HttpClient cliente = await factory.IniciarSesionAsync(email);
            var verbos = await (await cliente.GetAsync("/api/verbos")).LeerAsync<List<VerboDTO>>();

            return (idCurso, cliente, verbos.Take(3).Select(v => v.Id).ToArray());
        }

        private static CrearRondaRequest Datos(int[] verbos, string nombre = "Semana 1", int? maximo = null) => new()
        {
            Nombre = nombre,
            FechaInicio = new DateOnly(2026, 12, 28),
            FechaFin = new DateOnly(2027, 1, 3),
            MaximoVerbosPrueba = maximo,
            IdsVerbos = verbos.ToList(),
        };

        private static Task<HttpResponseMessage> CrearAsync(HttpClient cliente, int idCurso, CrearRondaRequest datos)
            => cliente.PostAsJsonAsync($"/api/cursos/{idCurso}/rondas", datos);

        private static async Task<string> CodigoAsync(HttpResponseMessage respuesta)
            => (await respuesta.LeerPeticionInvalidaAsync()).CodigoError;

        [Fact]
        public async Task Crea_la_ronda_y_cuenta_en_mis_cursos()
        {
            var (idCurso, cliente, verbos) = await PrepararAsync();

            int id = await (await CrearAsync(cliente, idCurso, Datos(verbos, maximo: 10))).LeerAsync<int>();

            Assert.True(id > 0);
            var cursos = await (await cliente.GetAsync("/api/cursos/mios")).LeerAsync<MisCursosDTO>();
            Assert.Equal(1, Assert.Single(cursos.Cursos).NumeroRondas);
        }

        [Fact]
        public async Task El_nombre_no_se_repite_en_el_curso_sin_mayusculas_ni_acentos_pero_si_en_otro()
        {
            var (idCurso, cliente, verbos) = await PrepararAsync();
            await (await CrearAsync(cliente, idCurso, Datos(verbos, "Semana última"))).LeerAsync<int>();

            Assert.Equal("RondaNombreRepetido", await CodigoAsync(await CrearAsync(cliente, idCurso, Datos(verbos, " SEMANA ULTIMA "))));

            var otro = await PrepararAsync();
            await (await CrearAsync(otro.Cliente, otro.IdCurso, Datos(verbos, "Semana última"))).LeerAsync<int>();
        }

        [Fact]
        public async Task El_indice_unico_tambien_responde_nombre_repetido()
        {
            var (idCurso, _, verbos) = await PrepararAsync();

            async Task GuardarAsync()
            {
                using var scope = factory.Services.CreateScope();
                var repositorio = scope.ServiceProvider.GetRequiredService<IRepositoryRonda>();
                var dia = new DateOnly(2026, 12, 28);
                await repositorio.GuardarNuevaAsync(new Ronda(idCurso, "Semana 1", dia, dia, null, verbos), CancellationToken.None);
            }

            await GuardarAsync();

            // Como dos peticiones a la vez: las dos han pasado la comprobación previa del nombre.
            Assert.Equal("RondaNombreRepetido", (await Assert.ThrowsAsync<ValidationException>(GuardarAsync)).Codigo);
        }

        [Fact]
        public async Task Rechaza_los_datos_no_validos_sin_error_500()
        {
            var (idCurso, cliente, verbos) = await PrepararAsync();

            Assert.Equal("RondaSinVerbos", await CodigoAsync(await CrearAsync(cliente, idCurso, Datos([]))));
            Assert.Equal("RondaVerboNoDisponible", await CodigoAsync(await CrearAsync(cliente, idCurso, Datos([int.MaxValue]))));
            Assert.Equal("RondaMaximoNoValido", await CodigoAsync(await CrearAsync(cliente, idCurso, Datos(verbos, maximo: 0))));

            var decimales = new StringContent("""{"nombre":"a","maximoVerbosPrueba":2.5}""", Encoding.UTF8, "application/json");
            Assert.Equal("RondaDatosNoValidos", await CodigoAsync(await cliente.PostAsync($"/api/cursos/{idCurso}/rondas", decimales)));
        }

        [Fact]
        public async Task En_un_curso_finalizado_o_ajeno_no_se_crea()
        {
            var (idCurso, cliente, verbos) = await PrepararAsync();
            var otro = await PrepararAsync();

            // El curso ajeno responde igual que uno que no existe, y la ronda no queda creada.
            Assert.Equal("CursoNoEncontrado", await CodigoAsync(await CrearAsync(otro.Cliente, idCurso, Datos(verbos))));
            Assert.Equal("CursoNoEncontrado", await CodigoAsync(await CrearAsync(otro.Cliente, int.MaxValue, Datos(verbos))));
            Assert.Empty(await (await cliente.GetAsync($"/api/cursos/{idCurso}/rondas")).LeerAsync<List<RondaResumenDTO>>());

            await factory.SqlAsync($"UPDATE \"Cursos\" SET \"Finalizado\" = TRUE WHERE \"Id\" = {idCurso}");

            Assert.Equal("CursoFinalizado", await CodigoAsync(await CrearAsync(cliente, idCurso, Datos(verbos))));
        }

        [Fact]
        public async Task Sin_sesion_401_y_sin_el_perfil_de_profesor_403()
        {
            using var anonimo = factory.CrearCliente();
            string email = TestApp.EmailUnico("alumno");
            await factory.CrearCuentaAsync(email);
            var alumno = await factory.IniciarSesionAsync(email);

            Assert.Equal(HttpStatusCode.Unauthorized, (await anonimo.GetAsync("/api/verbos")).StatusCode);
            Assert.Equal(HttpStatusCode.Forbidden, (await alumno.GetAsync("/api/verbos")).StatusCode);
            Assert.Equal(HttpStatusCode.Forbidden, (await CrearAsync(alumno, 1, Datos([1]))).StatusCode);
        }
    }
}
