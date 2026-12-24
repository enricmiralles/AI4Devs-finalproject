using IrregularVerbs.Application.Cursos.IRepositories;
using IrregularVerbs.Domain.Cursos;
using IrregularVerbs.Shared;
using Microsoft.AspNetCore.Identity;
using DbContext = IrregularVerbs.Infrastructure.Persistence.DBContext.DbContext;
using Usuario = IrregularVerbs.Domain.Usuario.Usuario;

namespace IrregularVerbsWeb
{
    /// <summary>
    /// Precarga del curso de pruebas, que hace <see cref="OpenIddctWorker"/> al final de su seed. Sin ningún curso, lo
    /// crea con la cuenta administradora inicial como profesora y alumna. En cada arranque crea y añade los alumnos de la
    /// configuración que no hayan estado nunca en él, sin modificar ni quitar nada de lo que ya existe.
    /// </summary>
    public static class CursoPruebasSeed
    {
        public const string NombreCurso = "Curso de pruebas";

        /// <summary>Todo en una transacción: un fallo no deja nada a medias y el siguiente arranque lo reintenta.</summary>
        public static async Task EjecutarAsync(IServiceProvider services, Usuario administrador, CancellationToken cancellationToken)
        {
            var (alumnos, errores) = AlumnosPruebasConfiguracion.Leer(services.GetRequiredService<IConfiguration>());

            if (errores.Count > 0)
            {
                throw new InvalidOperationException(string.Join("; ", errores));
            }

            var dbContext = services.GetRequiredService<DbContext>();
            var userManager = services.GetRequiredService<UserManager<Usuario>>();
            var cursos = services.GetRequiredService<IRepositoryCurso>();
            var timeProvider = services.GetRequiredService<TimeProvider>();
            DateTime ahora = timeProvider.GetUtcNow().UtcDateTime;

            await using var transaccion = await dbContext.Database.BeginTransactionAsync(cancellationToken);

            Curso? curso;

            if (!await cursos.ExisteAlgunoAsync(cancellationToken))
            {
                string profesor = nameof(Rol.Profesor);

                if (!await userManager.IsInRoleAsync(administrador, profesor))
                {
                    Comprobar(await userManager.AddToRoleAsync(administrador, profesor), "rol profesor de la cuenta administradora");
                }

                curso = new Curso(NombreCurso, administrador.Id, ahora);
                curso.AnadirAlumno(administrador.Id, ahora);
                cursos.Add(curso);
            }
            else
            {
                curso = await cursos.ObtenerParaModificarAsync(administrador.Id, TextoBusqueda.Normalizar(NombreCurso), cancellationToken);
            }

            // Sin el curso (renombrado o con otro profesor) o finalizado, no se hace nada.
            if (curso is null || curso.Finalizado)
            {
                return;
            }

            for (int i = 0; i < alumnos.Count; i++)
            {
                AlumnoPrueba alumno = alumnos[i];
                Usuario? cuenta = await userManager.FindByNameAsync(alumno.Email);

                if (cuenta is null)
                {
                    // Nace con el correo confirmado (las direcciones pueden ser ficticias), sin perfiles y sin cambio de
                    // contraseña pendiente.
                    cuenta = new Usuario(alumno.Email, alumno.Email, timeProvider.GetLocalNow().DateTime, alumno.Nombre, alumno.Apellidos)
                    {
                        EmailConfirmed = true,
                    };

                    Comprobar(await userManager.CreateAsync(cuenta, alumno.Password),
                        $"alumno {i + 1} de '{AlumnosPruebasConfiguracion.Clave}'");
                }

                // Quien ya tiene fila (también de baja) se queda como está, y nadie pasa a tener dos cursos activos.
                if (!curso.Alumnos.Any(a => a.AlumnoId == cuenta.Id)
                    && await cursos.ObtenerActivoDeAlumnoAsync(cuenta.Id, cancellationToken) is null)
                {
                    curso.AnadirAlumno(cuenta.Id, ahora);
                }
            }

            await dbContext.SaveChangesAsync(cancellationToken);
            await transaccion.CommitAsync(cancellationToken);
        }

        private static void Comprobar(IdentityResult resultado, string que)
        {
            if (!resultado.Succeeded)
            {
                throw new InvalidOperationException(
                    // Solo los códigos: varios textos de Identity incluyen el correo de la cuenta.
                    $"Precarga del curso de pruebas, {que}: {string.Join(", ", resultado.Errors.Select(e => e.Code))}");
            }
        }
    }
}
