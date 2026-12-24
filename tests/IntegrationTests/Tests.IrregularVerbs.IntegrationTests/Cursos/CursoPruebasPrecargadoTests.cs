using IrregularVerbs.Application.Cursos.IRepositories;
using IrregularVerbs.Domain.Cursos;
using IrregularVerbs.DTO.Usuarios;
using IrregularVerbs.Shared;
using IrregularVerbsWeb;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Npgsql;
using Tests.IrregularVerbs.IntegrationTests.Support;
using DbContext = IrregularVerbs.Infrastructure.Persistence.DBContext.DbContext;
using UsuarioDominio = IrregularVerbs.Domain.Usuario.Usuario;

namespace Tests.IrregularVerbs.IntegrationTests.Cursos
{
    /// <summary>
    /// Precarga del curso de pruebas (E03-HU14). Cada test usa una base de datos propia, recién creada, y arranca la app
    /// sobre ella tantas veces como necesita.
    /// </summary>
    [Collection(IntegrationCollection.Name)]
    [Trait("Category", "Integration")]
    public sealed class CursoPruebasPrecargadoTests(IrregularVerbsWebFactory factory) : IAsyncLifetime
    {
        private const string Admin = IrregularVerbsWebFactory.EmailAdministradorInicial;
        private const string Uno = IrregularVerbsWebFactory.EmailAlumnoPruebas1;
        private const string Dos = IrregularVerbsWebFactory.EmailAlumnoPruebas2;
        private const string Tres = "alumno3.pruebas@example.com";
        private const string Password = IrregularVerbsWebFactory.PasswordAlumnoPruebas;

        private string _baseDatos = string.Empty;

        private string CadenaConexion => new NpgsqlConnectionStringBuilder(factory.ConnectionString) { Database = _baseDatos }.ConnectionString;

        public ValueTask InitializeAsync()
        {
            _baseDatos = $"irregularverbsweb_curso_{Guid.NewGuid():N}";

            return ValueTask.CompletedTask;
        }

        public async ValueTask DisposeAsync()
        {
            var postgres = new NpgsqlConnectionStringBuilder(factory.ConnectionString) { Database = "postgres", Pooling = false };

            await using var conexion = new NpgsqlConnection(postgres.ConnectionString);
            await conexion.OpenAsync();
            await using var comando = conexion.CreateCommand();
            comando.CommandText = $"DROP DATABASE IF EXISTS \"{_baseDatos}\" WITH (FORCE)";
            await comando.ExecuteNonQueryAsync();
        }

        private static string Lista(params (string Email, string Password, string Nombre)[] alumnos)
            => "[" + string.Join(",", alumnos.Select(a => $$"""{"Email":"{{a.Email}}","Password":"{{a.Password}}","Nombre":"{{a.Nombre}}"}""")) + "]";

        private static readonly string ListaInicial = IrregularVerbsWebFactory.AlumnosPruebas;

        /// <summary>Arranca (o reinicia) la app sobre la base de datos del test.</summary>
        private WebApplicationFactory<Program> Arrancar(string? lista = null)
        {
            var app = factory.WithWebHostBuilder(b =>
            {
                b.UseSetting("ConnectionStrings:DefaultConnection", CadenaConexion);
                b.UseSetting("ConnectionStrings:LogConnection", CadenaConexion);
                b.UseSetting(AlumnosPruebasConfiguracion.Clave, lista ?? ListaInicial);
            });

            _ = app.Services;

            return app;
        }

        private static async Task<T> ConAsync<T>(WebApplicationFactory<Program> app, Func<IServiceProvider, Task<T>> accion)
        {
            using var scope = app.Services.CreateScope();

            return await accion(scope.ServiceProvider);
        }

        private static Task<UsuarioDominio?> CuentaAsync(WebApplicationFactory<Program> app, string email)
            => ConAsync(app, s => s.GetRequiredService<UserManager<UsuarioDominio>>().FindByNameAsync(email));

        private static Task<IList<string>> RolesAsync(WebApplicationFactory<Program> app, string email)
            => ConAsync(app, async s =>
            {
                var userManager = s.GetRequiredService<UserManager<UsuarioDominio>>();

                return await userManager.GetRolesAsync((await userManager.FindByNameAsync(email))!);
            });

        private static Task<List<Curso>> CursosAsync(WebApplicationFactory<Program> app)
            => ConAsync(app, s => s.GetRequiredService<DbContext>().Cursos.AsNoTracking().Include(c => c.Alumnos).ToListAsync());

        private static async Task<List<string>> AlumnosAsync(WebApplicationFactory<Program> app)
        {
            var cursos = await CursosAsync(app);
            var ids = cursos.Single(c => c.Nombre == CursoPruebasSeed.NombreCurso).Alumnos.Select(a => a.AlumnoId).ToList();

            return await ConAsync(app, s => s.GetRequiredService<DbContext>().Usuarios
                .Where(u => ids.Contains(u.Id)).Select(u => u.UserName!).OrderBy(u => u).ToListAsync());
        }

        /// <summary>Lo que un reinicio no debe cambiar: cuentas, perfiles, cursos y alumnos.</summary>
        private static Task<List<string>> HuellaAsync(WebApplicationFactory<Program> app)
            => ConAsync(app, async s =>
            {
                var db = s.GetRequiredService<DbContext>();
                var huella = new List<string>();

                huella.AddRange((await db.Usuarios.AsNoTracking().OrderBy(u => u.Id).ToListAsync())
                    .Select(u => $"{u.Id} {u.UserName} {u.Nombre} {u.PasswordHash} {u.SecurityStamp} {u.ConcurrencyStamp}"));
                huella.AddRange((await db.UserRoles.AsNoTracking().OrderBy(r => r.UserId).ThenBy(r => r.RoleId).ToListAsync())
                    .Select(r => $"rol {r.UserId} {r.RoleId}"));
                huella.AddRange((await db.Cursos.AsNoTracking().Include(c => c.Alumnos).OrderBy(c => c.Id).ToListAsync())
                    .SelectMany(c => c.Alumnos.OrderBy(a => a.Id)
                        .Select(a => $"curso {c.Id} {c.Nombre} {c.Finalizado} {a.AlumnoId} {a.FechaAlta:O} {a.FechaBaja:O}")));

                return huella;
            });

        private static Task<int> SqlAsync(WebApplicationFactory<Program> app, FormattableString sql)
            => ConAsync(app, s => s.GetRequiredService<DbContext>().Database.ExecuteSqlAsync(sql));

        private static async Task<bool> EntraAsync(WebApplicationFactory<Program> app, string email, string password = Password)
        {
            using var cliente = app.CrearCliente();

            return await cliente.IntentarIniciarSesionAsync(email, password);
        }

        [Fact]
        public async Task CA1_una_instalacion_nueva_tiene_el_curso_de_pruebas_con_la_cuenta_inicial_y_los_de_la_lista()
        {
            using var app = Arrancar();

            Curso curso = Assert.Single(await CursosAsync(app));
            UsuarioDominio admin = (await CuentaAsync(app, Admin))!;

            Assert.Equal(("Curso de pruebas", false, admin.Id), (curso.Nombre, curso.Finalizado, curso.ProfesorId));
            Assert.Equal([Admin, Uno, Dos], await AlumnosAsync(app));
            Assert.Equal([nameof(Rol.Administrador), nameof(Rol.Profesor)], (await RolesAsync(app, Admin)).Order());
        }

        [Fact]
        public async Task CA2_los_alumnos_entran_sin_perfiles_y_su_curso_activo_es_el_de_pruebas()
        {
            using var app = Arrancar();
            int idCurso = Assert.Single(await CursosAsync(app)).Id;

            foreach (string email in new[] { Uno, Dos })
            {
                UsuarioDominio cuenta = (await CuentaAsync(app, email))!;

                Assert.True(cuenta.Activa);
                Assert.True(cuenta.EmailConfirmed);
                Assert.False(cuenta.DebeCambiarPassword);
                Assert.Empty(await RolesAsync(app, email));
                Assert.True(await EntraAsync(app, email), $"{email} no puede entrar");
            }

            foreach (string email in new[] { Admin, Uno, Dos })
            {
                int id = (await CuentaAsync(app, email))!.Id;
                Curso? activo = await ConAsync(app, s => s.GetRequiredService<IRepositoryCurso>().ObtenerActivoDeAlumnoAsync(id, CancellationToken.None));

                Assert.Equal(idCurso, activo?.Id);
            }
        }

        [Fact]
        public async Task RN1_las_cuentas_de_los_alumnos_aparecen_en_la_administracion()
        {
            using var app = Arrancar();
            using var admin = app.CrearCliente();
            Assert.True(await admin.IntentarIniciarSesionAsync(Admin, IrregularVerbsWebFactory.PasswordAdministradorInicial));

            var listado = await (await admin.GetAsync("/api/usuarios")).LeerAsync<AdministracionUsuariosDTO>();

            Assert.Equal([Admin, Uno, Dos], listado.Usuarios.Select(u => u.Email).Order());
        }

        [Fact]
        public async Task R7_un_reinicio_no_cambia_nada_aunque_cambie_o_se_quite_un_alumno_de_la_lista()
        {
            using var app = Arrancar();
            var antes = await HuellaAsync(app);

            foreach (string lista in new[] { ListaInicial, Lista((Uno, "Otra-Password1", "Otro nombre")) })
            {
                using var reinicio = Arrancar(lista);

                Assert.Equal(antes, await HuellaAsync(reinicio));
                Assert.True(await EntraAsync(reinicio, Uno));
                Assert.True(await EntraAsync(reinicio, Dos));
            }
        }

        [Fact]
        public async Task CA4_un_alumno_nuevo_en_la_lista_se_anade_y_los_demas_siguen_igual()
        {
            using var app = Arrancar();
            var antes = await HuellaAsync(app);

            using var reinicio = Arrancar(Lista((Uno, Password, "Alumno 1"), (Dos, Password, "Alumno 2"), (Tres, Password, "Alumno 3")));

            Assert.Equal([Admin, Uno, Dos, Tres], await AlumnosAsync(reinicio));
            Assert.Empty(antes.Except(await HuellaAsync(reinicio)));
            Assert.True(await EntraAsync(reinicio, Tres));
        }

        [Fact]
        public async Task Un_alumno_dado_de_baja_no_vuelve_al_curso()
        {
            using var app = Arrancar();
            int id = (await CuentaAsync(app, Uno))!.Id;
            await SqlAsync(app, $"UPDATE \"CursoAlumnos\" SET \"FechaBaja\" = now() WHERE \"AlumnoId\" = {id}");
            var antes = await HuellaAsync(app);

            using var reinicio = Arrancar();

            Assert.Equal(antes, await HuellaAsync(reinicio));
        }

        [Fact]
        public async Task RN3_no_devuelve_el_perfil_de_profesor_retirado()
        {
            using var app = Arrancar();
            await ConAsync(app, async s =>
            {
                var userManager = s.GetRequiredService<UserManager<UsuarioDominio>>();

                return await userManager.RemoveFromRoleAsync((await userManager.FindByNameAsync(Admin))!, nameof(Rol.Profesor));
            });

            using var reinicio = Arrancar();

            Assert.Equal([nameof(Rol.Administrador)], await RolesAsync(reinicio, Admin));
            Assert.Equal((await CuentaAsync(reinicio, Admin))!.Id, Assert.Single(await CursosAsync(reinicio)).ProfesorId);
        }

        [Fact]
        public async Task Una_instalacion_sin_cursos_anade_la_cuenta_que_ya_existe_sin_modificarla()
        {
            using var app = Arrancar();
            await ConAsync(app, async s =>
            {
                var userManager = s.GetRequiredService<UserManager<UsuarioDominio>>();
                var cuenta = new UsuarioDominio(Tres, Tres, DateTime.UtcNow, "Ya existía", null) { EmailConfirmed = true };
                await userManager.CreateAsync(cuenta, "La-Suya-Propia1");

                return await userManager.AddToRoleAsync(cuenta, nameof(Rol.Profesor));
            });
            await SqlAsync(app, $"DELETE FROM \"CursoAlumnos\"");
            await SqlAsync(app, $"DELETE FROM \"Cursos\"");
            var antes = await HuellaAsync(app);

            using var reinicio = Arrancar(Lista((Uno, Password, "Alumno 1"), (Dos, Password, "Alumno 2"), (Tres, Password, "Otro nombre")));

            Assert.Equal([Admin, Uno, Dos, Tres], await AlumnosAsync(reinicio));
            Assert.Empty(antes.Except(await HuellaAsync(reinicio)));
            Assert.True(await EntraAsync(reinicio, Tres, "La-Suya-Propia1"));
        }

        [Theory]
        [InlineData(false)]
        [InlineData(true)]
        public async Task Con_cursos_pero_sin_el_de_pruebas_activo_no_hace_nada(bool finalizado)
        {
            using var app = Arrancar();
            await SqlAsync(app, finalizado
                ? (FormattableString)$"UPDATE \"Cursos\" SET \"Finalizado\" = TRUE"
                : $"UPDATE \"Cursos\" SET \"Nombre\" = 'Otro', \"NombreNormalizado\" = 'otro'");
            var antes = await HuellaAsync(app);

            using var reinicio = Arrancar(Lista((Tres, Password, "Alumno 3")));

            Assert.Equal(antes, await HuellaAsync(reinicio));
            Assert.Null(await CuentaAsync(reinicio, Tres));
        }

        [Fact]
        public async Task RN2_no_anade_a_quien_ya_esta_en_otro_curso_activo()
        {
            using var app = Arrancar();
            await ConAsync(app, async s =>
            {
                var userManager = s.GetRequiredService<UserManager<UsuarioDominio>>();
                var profesor = new UsuarioDominio("otro.profesor@example.com", "otro.profesor@example.com", DateTime.UtcNow, "Otro", null);
                var alumno = new UsuarioDominio(Tres, Tres, DateTime.UtcNow, "Alumno 3", null) { EmailConfirmed = true };
                await userManager.CreateAsync(profesor, Password);
                await userManager.CreateAsync(alumno, Password);

                var curso = new Curso("Otro curso", profesor.Id, CursosDePrueba.Fecha);
                curso.AnadirAlumno(alumno.Id, CursosDePrueba.Fecha);
                var db = s.GetRequiredService<DbContext>();
                db.Cursos.Add(curso);

                return await db.SaveChangesAsync();
            });

            using var reinicio = Arrancar(Lista((Tres, Password, "Alumno 3")));

            Assert.Equal([Admin, Uno, Dos], await AlumnosAsync(reinicio));
        }

        [Fact]
        public async Task Con_una_contrasena_que_no_cumple_la_politica_no_arranca_y_no_queda_nada_a_medias()
        {
            var error = Assert.ThrowsAny<Exception>(() => Arrancar(Lista((Uno, Password, "Alumno 1"), (Dos, "corta", "Alumno 2"))));

            string mensaje = error.GetBaseException().Message;
            Assert.Contains("alumno 2", mensaje);
            Assert.Contains("PasswordTooShort", mensaje);
            Assert.DoesNotContain("corta", mensaje);
            Assert.DoesNotContain(Dos, mensaje);

            await using var conexion = new NpgsqlConnection(new NpgsqlConnectionStringBuilder(CadenaConexion) { Pooling = false }.ConnectionString);
            await conexion.OpenAsync();
            await using var comando = conexion.CreateCommand();
            comando.CommandText = """
                SELECT (SELECT count(*) FROM "Cursos"),
                       (SELECT count(*) FROM "Usuarios"),
                       (SELECT count(*) FROM "AspNetUserRoles")
                """;
            await using var lector = await comando.ExecuteReaderAsync();
            await lector.ReadAsync();

            // Solo la cuenta administradora, que se crea antes, con su único perfil.
            Assert.Equal((0L, 1L, 1L), (lector.GetInt64(0), lector.GetInt64(1), lector.GetInt64(2)));
        }
    }
}
