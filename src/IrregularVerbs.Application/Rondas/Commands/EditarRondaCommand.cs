using IrregularVerbs.Application.Behaviours.Authorization;
using IrregularVerbs.Application.Cursos.IRepositories;
using IrregularVerbs.Application.Interfaces;
using IrregularVerbs.Application.Rondas.IRepositories;
using IrregularVerbs.Application.Verbos;
using IrregularVerbs.Application.Verbos.IRepositories;
using IrregularVerbs.Domain.Rondas;
using IrregularVerbs.Domain.Verbos;
using IrregularVerbs.DTO.Rondas;
using IrregularVerbs.Shared;
using IrregularVerbs.Shared.Exceptions;
using MediatR;

namespace IrregularVerbs.Application.Rondas.Commands
{
    /// <summary>
    /// El profesor cambia los datos y los verbos de una ronda suya, todo o nada. Si se pierde algo y no está confirmado, no
    /// guarda y devuelve el aviso.
    /// </summary>
    [AuthorizeActions(Rol.Profesor)]
    public record EditarRondaCommand(int IdRonda, GuardarRondaRequest? Datos) : IRequest<ResultadoRondaDTO>;

    public class EditarRondaCommandHandler(
        IRepositoryCurso repositorioCurso,
        IRepositoryVerbo repositorioVerbo,
        IRepositoryRonda repositorioRonda,
        IEnumerable<IProveedorActividadRonda> proveedoresActividad,
        ICurrentUser currentUser,
        IFechaPlataforma fecha) : IRequestHandler<EditarRondaCommand, ResultadoRondaDTO>
    {
        public async Task<ResultadoRondaDTO> Handle(EditarRondaCommand request, CancellationToken cancellationToken)
        {
            int idUsuario = await currentUser.GetUserId(cancellationToken);
            Ronda ronda = await RondaModificable.ObtenerAsync(
                repositorioRonda, repositorioCurso, request.IdRonda, idUsuario, cancellationToken);

            // Sin datos: el cuerpo de la petición no se ha podido leer (p. ej. un máximo con decimales).
            GuardarRondaRequest datos = request.Datos ?? throw Error("RondaDatosNoValidos");

            List<int> guardados = ronda.Verbos.Select(v => v.VerboId).ToList();
            List<int> pedidos = (datos.IdsVerbos ?? []).Distinct().ToList();
            List<Verbo> verbos = await repositorioVerbo.ListarPorIdsAsync(guardados.Union(pedidos).ToList(), cancellationToken);
            HashSet<int> activos = verbos.Where(v => v.Activo).Select(v => v.Id).ToHashSet();

            // Un verbo desactivado solo puede seguir en la ronda, no añadirse.
            if (pedidos.Except(guardados).Any(id => !activos.Contains(id)))
            {
                throw Error("RondaVerboNoDisponible");
            }

            CambiosRonda cambios = ronda.Editar(
                datos.Nombre,
                datos.FechaInicio,
                datos.FechaFin,
                datos.MaximoVerbosPrueba,
                pedidos,
                fecha.Hoy(),
                verbos.Where(v => !v.Activo).Select(v => v.Id).ToHashSet());

            if (await repositorioRonda.ExisteOtraConNombreAsync(
                ronda.CursoId, ronda.Id, ronda.NombreNormalizado, cancellationToken))
            {
                throw Error("RondaNombreRepetido");
            }

            if (!datos.Confirmado)
            {
                AvisoRondaDTO? aviso = await AvisoAsync(ronda.Id, cambios, verbos, cancellationToken);

                if (aviso is not null)
                {
                    repositorioRonda.DescartarCambios();

                    return new ResultadoRondaDTO { Aviso = aviso };
                }
            }

            await repositorioRonda.GuardarCambiosAsync(cancellationToken);

            return new ResultadoRondaDTO { Realizado = true };
        }

        /// <summary>Lo que se perdería al guardar, o null si no hace falta confirmar nada.</summary>
        private async Task<AvisoRondaDTO?> AvisoAsync(
            int idRonda, CambiosRonda cambios, List<Verbo> verbos, CancellationToken cancellationToken)
        {
            if (!cambios.ListaCambiada && cambios.VerbosRetirados.Count == 0)
            {
                return null;
            }

            ActividadRonda actividad = await proveedoresActividad.SumarAsync(idRonda, cancellationToken);
            bool borraPruebas = cambios.QuedaSinVerbos || (cambios.ListaCambiada && actividad.Pruebas > 0);

            if (cambios.VerbosRetirados.Count == 0 && !borraPruebas)
            {
                return null;
            }

            return new AvisoRondaDTO
            {
                VerbosQuitados = verbos.Where(v => cambios.VerbosRetirados.Contains(v.Id)).Select(v => v.ADto()).ToList(),
                QuedaSinVerbos = cambios.QuedaSinVerbos,
                Practicas = cambios.QuedaSinVerbos ? actividad.Practicas : 0,
                Pruebas = borraPruebas ? actividad.Pruebas : 0,
                AlumnosConPruebas = borraPruebas ? actividad.AlumnosConPruebas : 0,
            };
        }

        private static ValidationException Error(string codigo) => new(codigo, string.Empty, null);
    }
}
