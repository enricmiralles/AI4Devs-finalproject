using IrregularVerbs.Application.Interfaces;
using IrregularVerbs.Domain.Cursos;
using IrregularVerbs.Shared;

namespace IrregularVerbs.Application.Cursos
{
    /// <summary>Con qué papel puede ver la persona un curso. Quien no tiene ninguno no debe saber que existe.</summary>
    public enum PapelEnCurso
    {
        Ninguno,

        /// <summary>Su profesora, con el perfil de profesor.</summary>
        Profesor,

        /// <summary>Alumna de un curso sin finalizar y sin baja.</summary>
        Alumno,
    }

    public static class AccesoCurso
    {
        /// <summary>El papel de la persona en el curso; si es profesora y alumna, manda el de profesora.</summary>
        public static async Task<PapelEnCurso> PapelAsync(this Curso? curso, int idUsuario, ICurrentUser currentUser)
        {
            if (curso is null)
            {
                return PapelEnCurso.Ninguno;
            }

            if (curso.ProfesorId == idUsuario && await currentUser.CumplePoliticaAsync(nameof(Rol.Profesor)))
            {
                return PapelEnCurso.Profesor;
            }

            return !curso.Finalizado && curso.Alumnos.Any(a => a.AlumnoId == idUsuario && a.FechaBaja is null)
                ? PapelEnCurso.Alumno
                : PapelEnCurso.Ninguno;
        }
    }
}
