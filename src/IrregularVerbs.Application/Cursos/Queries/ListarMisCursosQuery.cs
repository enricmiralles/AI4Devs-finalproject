using IrregularVerbs.Application.Behaviours.Authorization;
using IrregularVerbs.Application.Behaviours.Transaction;
using IrregularVerbs.Application.Cursos.IRepositories;
using IrregularVerbs.Application.Interfaces;
using IrregularVerbs.Application.Rondas.IRepositories;
using IrregularVerbs.Domain.Cursos;
using IrregularVerbs.DTO.Cursos;
using IrregularVerbs.Shared;
using MediatR;

namespace IrregularVerbs.Application.Cursos.Queries
{
    /// <summary>
    /// Los cursos de la persona: los que da como profesora, si tiene ese perfil, y su curso activo como alumna. Sin rol: el
    /// filtro es por la persona.
    /// </summary>
    [RequiereUsuario]
    [TransactionLevel(Level = TransactionLevel.None)]
    public class ListarMisCursosQuery : IRequest<MisCursosDTO>
    {
    }

    public class ListarMisCursosQueryHandler(
        IRepositoryCurso repositorio, IRepositoryRonda repositorioRonda, ICurrentUser currentUser)
        : IRequestHandler<ListarMisCursosQuery, MisCursosDTO>
    {
        public async Task<MisCursosDTO> Handle(ListarMisCursosQuery request, CancellationToken cancellationToken)
        {
            int idUsuario = await currentUser.GetUserId(cancellationToken);
            bool esProfesor = await currentUser.CumplePoliticaAsync(nameof(Rol.Profesor));
            bool esAdministrador = await currentUser.CumplePoliticaAsync(nameof(Rol.Administrador));

            var cursos = new List<CursoResumenDTO>();

            if (esProfesor)
            {
                List<Curso> propios = await repositorio.ListarPorProfesorAsync(idUsuario, cancellationToken);
                Dictionary<int, int> rondas = await repositorioRonda.ContarPorCursoAsync(
                    propios.Select(c => c.Id).ToList(), cancellationToken);

                foreach (Curso curso in propios)
                {
                    cursos.Add(new CursoResumenDTO
                    {
                        Id = curso.Id,
                        Nombre = curso.Nombre,
                        Finalizado = curso.Finalizado,
                        EsProfesor = true,
                        NumeroAlumnos = curso.Alumnos.Count(a => a.FechaBaja is null),
                        NumeroRondas = rondas.GetValueOrDefault(curso.Id),
                    });
                }
            }

            Curso? comoAlumno = await repositorio.ObtenerActivoDeAlumnoAsync(idUsuario, cancellationToken);

            // El curso del que es profesora y alumna sale una sola vez, como profesora.
            if (comoAlumno is not null && cursos.All(c => c.Id != comoAlumno.Id))
            {
                cursos.Add(new CursoResumenDTO { Id = comoAlumno.Id, Nombre = comoAlumno.Nombre });
            }

            // Solo quien es únicamente alumno salta a su curso: el profesor y el administrador ven siempre la lista.
            bool salta = !esProfesor && !esAdministrador && cursos.Count == 1;

            return new MisCursosDTO { Cursos = cursos, EntrarEnCursoId = salta ? cursos[0].Id : null };
        }
    }
}
