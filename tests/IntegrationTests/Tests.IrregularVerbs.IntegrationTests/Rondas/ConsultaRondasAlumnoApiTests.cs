using System.Net;
using System.Net.Http.Json;
using IrregularVerbs.DTO.Rondas;
using IrregularVerbs.DTO.Verbos;
using IrregularVerbs.Shared;
using Tests.IrregularVerbs.IntegrationTests.Cursos;
using Tests.IrregularVerbs.IntegrationTests.Support;
using Tests.IrregularVerbs.IntegrationTests.Verbos;

namespace Tests.IrregularVerbs.IntegrationTests.Rondas
{
    /// <summary>E04-HU08: el alumno consulta las rondas de su curso y sus verbos.</summary>
    [Collection(IntegrationCollection.Name)]
    [Trait("Category", "Integration")]
    public class ConsultaRondasAlumnoApiTests(IrregularVerbsWebFactory factory)
    {
        private sealed record Escenario(
            int IdCurso, HttpClient Profesor, HttpClient Alumno, int IdAlumno,
            int Pasada, int Activa, int Futura, List<VerboDTO> Verbos);

        private async Task<(int Id, HttpClient Cliente)> CrearPersonaAsync(params string[] roles)
        {
            string email = TestApp.EmailUnico("alumno");
            int id = await factory.CrearCuentaAsync(email, roles: roles);

            return (id, await factory.IniciarSesionAsync(email));
        }

        private async Task<Escenario> PrepararAsync()
        {
            var profesor = await CrearPersonaAsync(nameof(Rol.Profesor));
            var alumno = await CrearPersonaAsync();
            int idCurso = await factory.GuardarCursoAsync(profesor.Id, alumnos: alumno.Id);
            var verbos = (await (await profesor.Cliente.GetAsync("/api/verbos")).LeerAsync<List<VerboDTO>>()).Take(3).ToList();
            // Con margen de días: el resultado no depende de la zona horaria.
            DateOnly hoy = DateOnly.FromDateTime(factory.Reloj.GetUtcNow().UtcDateTime);

            async Task<int> CrearAsync(string nombre, int dias, int? maximo = null)
                => await (await profesor.Cliente.PostAsJsonAsync($"/api/cursos/{idCurso}/rondas", new CrearRondaRequest
                {
                    Nombre = nombre,
                    FechaInicio = hoy.AddDays(dias),
                    FechaFin = hoy.AddDays(dias + 4),
                    MaximoVerbosPrueba = maximo,
                    // En orden inverso: la respuesta los ordena.
                    IdsVerbos = verbos.Select(v => v.Id).Reverse().ToList(),
                })).LeerAsync<int>();

            return new Escenario(
                idCurso, profesor.Cliente, alumno.Cliente, alumno.Id,
                await CrearAsync("Pasada", -20), await CrearAsync("Activa", -2, maximo: 1), await CrearAsync("Futura", 7), verbos);
        }

        private static async Task<List<RondaResumenDTO>> ListarAsync(HttpClient cliente, int idCurso)
            => await (await cliente.GetAsync($"/api/cursos/{idCurso}/rondas")).LeerAsync<List<RondaResumenDTO>>();

        private static async Task<RondaTarjetasDTO> TarjetasAsync(HttpClient cliente, int idRonda)
            => await (await cliente.GetAsync($"/api/rondas/{idRonda}/tarjetas")).LeerAsync<RondaTarjetasDTO>();

        private static async Task<string> CodigoAsync(HttpClient cliente, string ruta)
            => (await (await cliente.GetAsync(ruta)).LeerPeticionInvalidaAsync()).CodigoError;

        private static async Task NoVeNadaAsync(HttpClient cliente, Escenario escenario)
        {
            Assert.Equal("CursoNoEncontrado", await CodigoAsync(cliente, $"/api/cursos/{escenario.IdCurso}/rondas"));

            foreach (int ronda in new[] { escenario.Pasada, escenario.Activa, escenario.Futura })
            {
                Assert.Equal("RondaNoEncontrada", await CodigoAsync(cliente, $"/api/rondas/{ronda}/tarjetas"));
            }
        }

        [Fact]
        public async Task Ve_las_empezadas_sin_resultados_y_abre_sus_verbos()
        {
            var e = await PrepararAsync();

            var lista = await ListarAsync(e.Alumno, e.IdCurso);
            var activa = await TarjetasAsync(e.Alumno, e.Activa);
            var pasada = await TarjetasAsync(e.Alumno, e.Pasada);

            Assert.Equal([e.Activa, e.Pasada], lista.Select(r => r.Id));
            Assert.Equal([SituacionRonda.Activa, SituacionRonda.Pasada], lista.Select(r => r.Situacion));
            Assert.All(lista, r => Assert.Null(r.NumeroPracticas ?? r.NumeroPruebas ?? r.NotaMaxima));
            Assert.Equal(e.Verbos.Select(v => v.Id), activa.Verbos.Select(v => v.Id));
            Assert.Equal((1, 3), (activa.MaximoVerbosPrueba!.Value, activa.Verbos.Count));
            Assert.Equal(e.IdCurso, activa.CursoId);
            Assert.Equal(SituacionRonda.Pasada, pasada.Situacion);
        }

        [Fact]
        public async Task El_profesor_sigue_viendo_todas_y_abre_la_no_empezada()
        {
            var e = await PrepararAsync();

            Assert.Equal(3, (await ListarAsync(e.Profesor, e.IdCurso)).Count);
            Assert.Equal(SituacionRonda.NoEmpezada, (await TarjetasAsync(e.Profesor, e.Futura)).Situacion);
        }

        [Fact]
        public async Task No_abre_una_ronda_no_empezada_sin_verbos_o_inexistente()
        {
            var e = await PrepararAsync();
            await factory.SqlAsync($"DELETE FROM \"RondaVerbos\" WHERE \"RondaId\" = {e.Pasada}");

            foreach (int ronda in new[] { e.Futura, e.Pasada, int.MaxValue })
            {
                Assert.Equal("RondaNoEncontrada", await CodigoAsync(e.Alumno, $"/api/rondas/{ronda}/tarjetas"));
            }

            Assert.Equal([e.Activa], (await ListarAsync(e.Alumno, e.IdCurso)).Select(r => r.Id));
        }

        [Fact]
        public async Task Quien_no_es_del_curso_no_ve_nada()
        {
            var e = await PrepararAsync();
            var otro = await PrepararAsync();
            var sinCurso = await CrearPersonaAsync();
            var otroProfesor = await CrearPersonaAsync(nameof(Rol.Profesor));

            await NoVeNadaAsync(otro.Alumno, e);
            await NoVeNadaAsync(otro.Profesor, e);
            await NoVeNadaAsync(sinCurso.Cliente, e);
            await NoVeNadaAsync(otroProfesor.Cliente, e);
            using var anonimo = factory.CrearCliente();
            Assert.Equal(HttpStatusCode.Unauthorized, (await anonimo.GetAsync($"/api/rondas/{e.Activa}/tarjetas")).StatusCode);
        }

        [Fact]
        public async Task Dado_de_baja_o_con_el_curso_finalizado_no_ve_nada()
        {
            var baja = await PrepararAsync();
            await factory.SqlAsync($"UPDATE \"CursoAlumnos\" SET \"FechaBaja\" = now() WHERE \"AlumnoId\" = {baja.IdAlumno}");
            var finalizado = await PrepararAsync();
            await factory.SqlAsync($"UPDATE \"Cursos\" SET \"Finalizado\" = TRUE WHERE \"Id\" = {finalizado.IdCurso}");

            await NoVeNadaAsync(baja.Alumno, baja);
            await NoVeNadaAsync(finalizado.Alumno, finalizado);
        }
    }
}
