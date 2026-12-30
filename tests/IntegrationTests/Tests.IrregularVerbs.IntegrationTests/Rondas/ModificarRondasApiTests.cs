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
    /// <summary>E04-HU04, E04-HU05 y E04-HU06: <c>PUT</c> y <c>DELETE /api/rondas/{id}</c>.</summary>
    [Collection(IntegrationCollection.Name)]
    [Trait("Category", "Integration")]
    public class ModificarRondasApiTests(IrregularVerbsWebFactory factory)
    {
        private static readonly DateOnly Hoy = new(2026, 12, 28);

        private sealed record Escenario(int Curso, HttpClient Profesor, HttpClient Alumno, VerboDTO[] Verbos);

        private async Task<Escenario> PrepararAsync()
        {
            factory.Reloj.SetUtcNow(new DateTimeOffset(Hoy, new TimeOnly(12, 0), TimeSpan.Zero));
            string email = TestApp.EmailUnico("modificar");
            string emailAlumno = TestApp.EmailUnico("alumno");
            int profesor = await factory.CrearCuentaAsync(email, roles: nameof(Rol.Profesor));
            int alumno = await factory.CrearCuentaAsync(emailAlumno);
            int curso = await factory.GuardarCursoAsync(profesor, null, alumno);
            HttpClient cliente = await factory.IniciarSesionAsync(email);
            var verbos = await (await cliente.GetAsync("/api/verbos")).LeerAsync<List<VerboDTO>>();

            return new Escenario(curso, cliente, await factory.IniciarSesionAsync(emailAlumno), verbos.Take(4).ToArray());
        }

        // Una ronda activa: empezó ayer.
        private static async Task<int> CrearAsync(
            Escenario e, string nombre = "Semana 1", DateOnly? inicio = null, int? maximo = null, int[]? verbos = null)
            => await (await e.Profesor.PostAsJsonAsync($"/api/cursos/{e.Curso}/rondas", new CrearRondaRequest
            {
                Nombre = nombre,
                FechaInicio = inicio ?? Hoy.AddDays(-1),
                FechaFin = (inicio ?? Hoy.AddDays(-1)).AddDays(10),
                MaximoVerbosPrueba = maximo,
                IdsVerbos = verbos?.ToList() ?? [e.Verbos[0].Id, e.Verbos[1].Id],
            })).LeerAsync<int>();

        private static async Task<RondaDetalleDTO> ObtenerAsync(Escenario e, int id)
            => await (await e.Profesor.GetAsync($"/api/rondas/{id}")).LeerAsync<RondaDetalleDTO>();

        private static GuardarRondaRequest Datos(RondaDetalleDTO r) => new()
        {
            Nombre = r.Nombre,
            FechaInicio = r.FechaInicio,
            FechaFin = r.FechaFin,
            MaximoVerbosPrueba = r.MaximoVerbosPrueba,
            IdsVerbos = r.Verbos.Select(v => v.Verbo.Id).ToList(),
        };

        private static Task<HttpResponseMessage> PutAsync(HttpClient cliente, int id, GuardarRondaRequest datos)
            => cliente.PutAsJsonAsync($"/api/rondas/{id}", datos);

        private static async Task<ResultadoRondaDTO> GuardarAsync(Escenario e, int id, Action<GuardarRondaRequest> cambio)
        {
            GuardarRondaRequest datos = Datos(await ObtenerAsync(e, id));
            cambio(datos);

            return await (await PutAsync(e.Profesor, id, datos)).LeerAsync<ResultadoRondaDTO>();
        }

        private static async Task<ResultadoRondaDTO> BorrarAsync(Escenario e, int id, bool confirmado)
            => await (await e.Profesor.DeleteAsync($"/api/rondas/{id}?confirmado={confirmado}")).LeerAsync<ResultadoRondaDTO>();

        private static async Task<string> CodigoAsync(HttpResponseMessage respuesta)
            => (await respuesta.LeerPeticionInvalidaAsync()).CodigoError;

        private static async Task<List<RondaResumenDTO>> ListarAsync(HttpClient cliente, int curso)
            => await (await cliente.GetAsync($"/api/cursos/{curso}/rondas")).LeerAsync<List<RondaResumenDTO>>();

        private async Task DesactivarAsync(bool activo, params VerboDTO[] verbos)
        {
            foreach (VerboDTO verbo in verbos)
            {
                await factory.SqlAsync($"UPDATE \"Verbos\" SET \"Activo\" = {activo} WHERE \"Id\" = {verbo.Id}");
            }
        }

        [Fact]
        public async Task Cambiar_los_datos_no_avisa_ni_borra_actividad()
        {
            Escenario e = await PrepararAsync();
            int id = await CrearAsync(e, "semana 1", maximo: 10);
            factory.ActividadRondas.Fijar(id, 3, 2, 1);

            ResultadoRondaDTO resultado = await GuardarAsync(e, id, d =>
            {
                d.Nombre = "Semana 1";
                d.FechaFin = Hoy.AddDays(30);
                d.MaximoVerbosPrueba = null;
            });

            Assert.True(resultado.Realizado);
            RondaDetalleDTO despues = await ObtenerAsync(e, id);
            Assert.Equal(("Semana 1", Hoy.AddDays(30), (int?)null), (despues.Nombre, despues.FechaFin, despues.MaximoVerbosPrueba));
            Assert.Equal((3, 2), (despues.TotalPracticas, despues.TotalPruebas));

            // Un máximo mayor que la ronda es válido.
            Assert.True((await GuardarAsync(e, id, d => d.MaximoVerbosPrueba = 10)).Realizado);
        }

        [Fact]
        public async Task Los_datos_no_validos_no_guardan_nada()
        {
            Escenario e = await PrepararAsync();
            await CrearAsync(e, "Semana 1");
            int id = await CrearAsync(e, "Semana 2");
            RondaDetalleDTO antes = await ObtenerAsync(e, id);

            async Task<string> Probar(Action<GuardarRondaRequest> cambio)
            {
                GuardarRondaRequest datos = Datos(antes);
                datos.FechaFin = Hoy.AddDays(30);
                cambio(datos);

                return await CodigoAsync(await PutAsync(e.Profesor, id, datos));
            }

            Assert.Equal("RondaNombreRepetido", await Probar(d => d.Nombre = " Sémana 1 "));
            Assert.Equal("RondaNombreNoValido", await Probar(d => d.Nombre = "   "));
            Assert.Equal("RondaNombreNoValido", await Probar(d => d.Nombre = new string('a', 101)));
            Assert.Equal("RondaFechasNoValidas", await Probar(d => d.FechaFin = d.FechaInicio!.Value.AddDays(-1)));
            Assert.Equal("RondaFechasNoValidas", await Probar(d => d.FechaInicio = null));
            Assert.Equal("RondaMaximoNoValido", await Probar(d => d.MaximoVerbosPrueba = 0));
            Assert.Equal("RondaSinVerbos", await Probar(d => d.IdsVerbos = []));

            var decimales = new StringContent(
                """{"nombre":"a","maximoVerbosPrueba":2.5}""", System.Text.Encoding.UTF8, "application/json");
            Assert.Equal("RondaDatosNoValidos", await CodigoAsync(await e.Profesor.PutAsync($"/api/rondas/{id}", decimales)));

            Assert.Equal(antes.FechaFin, (await ObtenerAsync(e, id)).FechaFin);
        }

        [Fact]
        public async Task La_situacion_y_lo_que_ve_el_alumno_siguen_a_las_fechas_nuevas()
        {
            Escenario e = await PrepararAsync();
            int id = await CrearAsync(e);
            factory.ActividadRondas.Fijar(id, 3, 2, 1);

            async Task<SituacionRonda> FechasAsync(DateOnly inicio, DateOnly fin)
            {
                Assert.True((await GuardarAsync(e, id, d => (d.FechaInicio, d.FechaFin) = (inicio, fin))).Realizado);

                return (await ObtenerAsync(e, id)).Situacion;
            }

            Assert.Equal(SituacionRonda.Activa, await FechasAsync(Hoy, Hoy));
            Assert.Equal(SituacionRonda.Pasada, await FechasAsync(Hoy.AddDays(-9), Hoy.AddDays(-1)));
            Assert.Equal(SituacionRonda.Activa, await FechasAsync(Hoy.AddDays(-9), Hoy.AddDays(1)));
            Assert.Equal(SituacionRonda.NoEmpezada, await FechasAsync(Hoy.AddDays(1), Hoy.AddDays(8)));
            Assert.Empty(await ListarAsync(e.Alumno, e.Curso));
            Assert.Equal(2, factory.ActividadRondas.De(id).Pruebas);
        }

        [Fact]
        public async Task Cambiar_el_inicio_cambia_los_verbos_nuevos_de_las_demas()
        {
            Escenario e = await PrepararAsync();
            int primera = await CrearAsync(e, "Semana 1", Hoy.AddDays(-14));
            int segunda = await CrearAsync(e, "Semana 2", Hoy.AddDays(-7));

            await GuardarAsync(e, primera, d => (d.FechaInicio, d.FechaFin) = (Hoy, Hoy.AddDays(6)));

            Assert.All((await ObtenerAsync(e, segunda)).Verbos, v => Assert.True(v.EsNuevo));
        }

        [Fact]
        public async Task Con_pruebas_cambiar_los_verbos_exige_confirmacion_y_conserva_las_practicas()
        {
            Escenario e = await PrepararAsync();
            int id = await CrearAsync(e, inicio: Hoy.AddDays(-30));
            factory.ActividadRondas.Fijar(id, 10, 5, 3);
            int[] nuevos = [e.Verbos[0].Id, e.Verbos[2].Id];

            ResultadoRondaDTO aviso = await GuardarAsync(e, id, d => (d.Nombre, d.IdsVerbos) = ("Otro", nuevos.ToList()));

            Assert.False(aviso.Realizado);
            Assert.Equal((5, 3), (aviso.Aviso!.Pruebas, aviso.Aviso.AlumnosConPruebas));
            RondaDetalleDTO sinCambios = await ObtenerAsync(e, id);
            Assert.Equal("Semana 1", sinCambios.Nombre);
            Assert.Equal([e.Verbos[0].Id, e.Verbos[1].Id], sinCambios.Verbos.Select(v => v.Verbo.Id));
            Assert.Equal(5, sinCambios.TotalPruebas);

            // La prueba enviada mientras se veía el aviso también se borra.
            factory.ActividadRondas.Fijar(id, 10, 6, 3);
            Assert.True((await GuardarAsync(e, id, d => (d.IdsVerbos, d.Confirmado) = (nuevos.ToList(), true))).Realizado);

            RondaDetalleDTO despues = await ObtenerAsync(e, id);
            Assert.Equal(nuevos, despues.Verbos.Select(v => v.Verbo.Id));
            Assert.Equal((10, 0), (despues.TotalPracticas, despues.TotalPruebas));
        }

        [Fact]
        public async Task Sin_pruebas_o_sin_cambio_real_no_hay_aviso()
        {
            Escenario e = await PrepararAsync();
            int id = await CrearAsync(e);

            factory.ActividadRondas.Fijar(id, 10, 0, 0);
            Assert.True((await GuardarAsync(e, id, d => d.IdsVerbos.Add(e.Verbos[2].Id))).Realizado);

            factory.ActividadRondas.Fijar(id, 10, 5, 3);
            Assert.True((await GuardarAsync(e, id, d => d.IdsVerbos.Reverse())).Realizado);
            Assert.Equal(5, factory.ActividadRondas.De(id).Pruebas);
        }

        [Fact]
        public async Task Un_verbo_desactivado_se_puede_conservar_o_quitar_pero_no_anadir()
        {
            Escenario e = await PrepararAsync();
            int id = await CrearAsync(e);
            factory.ActividadRondas.Fijar(id, 1, 1, 1);
            await DesactivarAsync(false, e.Verbos[1], e.Verbos[3]);

            try
            {
                GuardarRondaRequest conOtro = Datos(await ObtenerAsync(e, id));
                conOtro.IdsVerbos.Add(e.Verbos[3].Id);
                conOtro.Confirmado = true;
                Assert.Equal("RondaVerboNoDisponible", await CodigoAsync(await PutAsync(e.Profesor, id, conOtro)));
                Assert.Equal(1, factory.ActividadRondas.De(id).Pruebas);

                Assert.True((await GuardarAsync(e, id, _ => { })).Realizado);

                await GuardarAsync(e, id, d => (d.IdsVerbos, d.Confirmado) = ([e.Verbos[0].Id], true));
                GuardarRondaRequest devuelto = Datos(await ObtenerAsync(e, id));
                devuelto.IdsVerbos.Add(e.Verbos[1].Id);
                Assert.Equal("RondaVerboNoDisponible", await CodigoAsync(await PutAsync(e.Profesor, id, devuelto)));
            }
            finally
            {
                // La base de datos la comparten todos los tests: el catálogo se deja como estaba.
                await DesactivarAsync(true, e.Verbos[1], e.Verbos[3]);
            }
        }

        [Fact]
        public async Task Al_volver_a_no_empezada_avisa_de_los_desactivados_y_solo_borra_si_queda_sin_verbos()
        {
            Escenario e = await PrepararAsync();
            int conserva = await CrearAsync(e, "Conserva");
            int vacia = await CrearAsync(e, "Vacía", verbos: [e.Verbos[1].Id]);
            factory.ActividadRondas.Fijar(conserva, 4, 2, 1);
            factory.ActividadRondas.Fijar(vacia, 4, 2, 1);
            await DesactivarAsync(false, e.Verbos[1]);

            try
            {
                void Retrasar(GuardarRondaRequest d) => (d.Nombre, d.FechaInicio) = (d.Nombre + " bis", Hoy.AddDays(1));

                ResultadoRondaDTO aviso = await GuardarAsync(e, conserva, Retrasar);

                Assert.Equal([e.Verbos[1].Id], aviso.Aviso!.VerbosQuitados.Select(v => v.Id));
                Assert.Equal((false, 0, 0), (aviso.Aviso.QuedaSinVerbos, aviso.Aviso.Practicas, aviso.Aviso.Pruebas));
                Assert.Equal("Conserva", (await ObtenerAsync(e, conserva)).Nombre);

                await GuardarAsync(e, conserva, d => { Retrasar(d); d.Confirmado = true; });
                RondaDetalleDTO despues = await ObtenerAsync(e, conserva);
                Assert.Equal([e.Verbos[0].Id], despues.Verbos.Select(v => v.Verbo.Id));
                Assert.Equal((4, 2), (despues.TotalPracticas, despues.TotalPruebas));

                ResultadoRondaDTO sinVerbos = await GuardarAsync(e, vacia, Retrasar);
                Assert.Equal((true, 4, 2), (sinVerbos.Aviso!.QuedaSinVerbos, sinVerbos.Aviso.Practicas, sinVerbos.Aviso.Pruebas));

                await GuardarAsync(e, vacia, d => { Retrasar(d); d.Confirmado = true; });
                RondaDetalleDTO quedada = await ObtenerAsync(e, vacia);
                Assert.Empty(quedada.Verbos);
                Assert.Equal((SituacionRonda.SinVerbos, 0, 0), (quedada.Situacion, quedada.TotalPracticas, quedada.TotalPruebas));
            }
            finally
            {
                await DesactivarAsync(true, e.Verbos[1]);
            }
        }

        [Fact]
        public async Task Borrar_quita_la_ronda_con_su_actividad_y_libera_el_nombre()
        {
            Escenario e = await PrepararAsync();
            int sinActividad = await CrearAsync(e, "Semana 4", Hoy.AddDays(5));
            int conActividad = await CrearAsync(e, "Semana 1");
            factory.ActividadRondas.Fijar(conActividad, 12, 5, 3);

            Assert.True((await BorrarAsync(e, sinActividad, confirmado: false)).Realizado);
            await CrearAsync(e, "Semana 4");

            ResultadoRondaDTO aviso = await BorrarAsync(e, conActividad, confirmado: false);
            Assert.False(aviso.Realizado);
            Assert.Equal((12, 5), (aviso.Aviso!.Practicas, aviso.Aviso.Pruebas));
            Assert.Equal(2, (await ListarAsync(e.Alumno, e.Curso)).Count);

            Assert.True((await BorrarAsync(e, conActividad, confirmado: true)).Realizado);
            Assert.Equal(0, factory.ActividadRondas.De(conActividad).Pruebas);
            Assert.DoesNotContain(await ListarAsync(e.Profesor, e.Curso), r => r.Id == conActividad);
            Assert.DoesNotContain(await ListarAsync(e.Alumno, e.Curso), r => r.Id == conActividad);
        }

        [Fact]
        public async Task Una_ronda_ajena_o_de_un_curso_finalizado_no_se_cambia_ni_se_borra()
        {
            Escenario e = await PrepararAsync();
            int id = await CrearAsync(e);
            factory.ActividadRondas.Fijar(id, 1, 1, 1);
            GuardarRondaRequest datos = Datos(await ObtenerAsync(e, id));
            datos.IdsVerbos = [e.Verbos[2].Id];
            datos.Confirmado = true;
            Escenario otro = await PrepararAsync();

            async Task RechazaAsync(HttpClient cliente, int ronda, string codigo)
            {
                Assert.Equal(codigo, await CodigoAsync(await PutAsync(cliente, ronda, datos)));
                Assert.Equal(codigo, await CodigoAsync(await cliente.DeleteAsync($"/api/rondas/{ronda}?confirmado=false")));
                Assert.Equal(codigo, await CodigoAsync(await cliente.DeleteAsync($"/api/rondas/{ronda}?confirmado=true")));
            }

            await RechazaAsync(otro.Profesor, id, "RondaNoEncontrada");
            await RechazaAsync(otro.Profesor, int.MaxValue, "RondaNoEncontrada");
            Assert.Equal(HttpStatusCode.Forbidden, (await e.Alumno.DeleteAsync($"/api/rondas/{id}")).StatusCode);
            Assert.Equal(HttpStatusCode.Forbidden, (await PutAsync(e.Alumno, id, datos)).StatusCode);

            await factory.SqlAsync($"UPDATE \"Cursos\" SET \"Finalizado\" = TRUE WHERE \"Id\" = {e.Curso}");
            await RechazaAsync(e.Profesor, id, "CursoFinalizado");

            Assert.Equal(1, factory.ActividadRondas.De(id).Pruebas);
            Assert.Equal(2, (await ObtenerAsync(e, id)).NumeroVerbos);
        }
    }
}
