using IrregularVerbs.DTO.Cursos;
using IrregularVerbs.DTO.Respuestas;

namespace IrregularVerbsWeb.Client.Services;

/// <summary>Llamadas a <c>CursosController</c> (<c>/api/cursos</c>). Los cursos de la persona con sesión.</summary>
public interface ICursosService
{
    Task<RespuestaApi<MisCursosDTO>> ListarMiosAsync();

    Task<RespuestaApi<CursoDetalleDTO>> ObtenerAsync(int idCurso);
}
