using System.Text.Json;

namespace Tests.IrregularVerbs.E2E
{
    /// <summary>Alumno del curso de pruebas de la app en marcha, de la variable <c>Autenticacion__AlumnosPruebas</c>.</summary>
    internal sealed record AlumnoDePruebas(string Email, string Password)
    {
        private const string Variable = "Autenticacion__AlumnosPruebas";

        public static AlumnoDePruebas Primero
        {
            get
            {
                FicheroEnvTests.Cargar();

                string json = Environment.GetEnvironmentVariable(Variable) ?? throw new InvalidOperationException(
                    $"Falta la variable {Variable} en el entorno o en {FicheroEnvTests.NombreFichero}.");

                return JsonSerializer.Deserialize<List<AlumnoDePruebas>>(json)![0];
            }
        }
    }
}
