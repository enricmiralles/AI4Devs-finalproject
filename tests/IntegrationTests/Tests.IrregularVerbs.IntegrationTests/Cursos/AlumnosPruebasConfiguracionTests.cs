using IrregularVerbsWeb;
using Microsoft.AspNetCore.Hosting;
using Microsoft.Extensions.Configuration;

namespace Tests.IrregularVerbs.IntegrationTests.Cursos
{
    /// <summary>Lectura de <c>Autenticacion:AlumnosPruebas</c> (sin base de datos: corre con los unit tests).</summary>
    public class AlumnosPruebasConfiguracionTests
    {
        private const string Secreto = "Secreto-Que-No-Sale1";

        private static (IReadOnlyList<AlumnoPrueba> Alumnos, IReadOnlyList<string> Errores) Leer(string? json)
            => AlumnosPruebasConfiguracion.Leer(new ConfigurationBuilder()
                .AddInMemoryCollection(new Dictionary<string, string?>
                {
                    ["Autenticacion:UsuarioAdmin"] = "admin@example.com",
                    [AlumnosPruebasConfiguracion.Clave] = json,
                })
                .Build());

        private static string Alumno(string email = "uno@example.com", string password = Secreto, string nombre = "Uno")
            => $$"""{"Email":"{{email}}","Password":"{{password}}","Nombre":"{{nombre}}"}""";

        [Fact]
        public void Lee_varios_alumnos_con_y_sin_apellidos()
        {
            var (alumnos, errores) = Leer(
                $$"""[{"Email":" Uno@Example.com ","Password":"{{Secreto}}","Nombre":" Uno ","Apellidos":"de pruebas"},{{Alumno("dos@example.com", nombre: "Dos")}}]""");

            Assert.Empty(errores);
            Assert.Equal(
                [new AlumnoPrueba("uno@example.com", Secreto, "Uno", "de pruebas"), new AlumnoPrueba("dos@example.com", Secreto, "Dos", null)],
                alumnos);
        }

        public static TheoryData<string?, string> ListasNoValidas() => new()
        {
            { null, "falta la clave" },
            { "", "falta la clave" },
            { $"[{Alumno()}", "no es una lista JSON válida" },
            { Alumno(), "no es una lista JSON válida" },
            { "[]", "no tiene ningún alumno" },
            { "[null]", "alumno 1: falta 'Email'" },
            { $"[{Alumno()},{Alumno("dos@example.com", password: "")}]", "alumno 2: falta 'Password'" },
            { $"[{Alumno(email: "")}]", "alumno 1: falta 'Email'" },
            { $"[{Alumno(nombre: " ")}]", "alumno 1: falta 'Nombre'" },
            { $"[{Alumno("sin-arroba")}]", "alumno 1: 'Email' no es un correo válido" },
            { $"[{Alumno("núria@example.com")}]", "alumno 1: 'Email' no es un correo válido" },
            { $"[{Alumno("o'neill@example.com")}]", "alumno 1: 'Email' no es un correo válido" },
            { $"[{Alumno(nombre: new string('a', 201))}]", "'Nombre' pasa de 200 caracteres" },
            { $"[{Alumno()},{Alumno("UNO@example.com ")}]", "alumno 2: el usuario está repetido" },
            { $"[{Alumno(" Admin@Example.COM ")}]", "el usuario es el de la cuenta administradora" },
        };

        [Theory]
        [MemberData(nameof(ListasNoValidas))]
        public void Rechaza_una_lista_no_valida_sin_mostrar_ninguna_contrasena(string? json, string error)
        {
            var (alumnos, errores) = Leer(json);

            Assert.Empty(alumnos);
            Assert.Contains(errores, e => e.Contains(error));
            Assert.DoesNotContain(errores, e => e.Contains(Secreto) || e.Contains("@example.com") || e.Contains("sin-arroba"));
        }
    }

    [Collection(IntegrationCollection.Name)]
    [Trait("Category", "Integration")]
    public class ArranqueSinAlumnosPruebasTests(IrregularVerbsWebFactory factory)
    {
        [Fact]
        public void R6_con_una_lista_no_valida_la_app_no_arranca()
        {
            using var app = factory.WithWebHostBuilder(b => b.UseSetting(AlumnosPruebasConfiguracion.Clave, "[]"));

            var error = Assert.ThrowsAny<Exception>(() => app.CreateClient());

            Assert.Contains("no tiene ningún alumno", error.GetBaseException().Message);
        }
    }
}
