using IrregularVerbs.DTO.Tareas;
using TareaDominio = IrregularVerbs.Domain.Tareas.Tarea;

namespace IrregularVerbs.Application.Tareas
{
    internal static class TareaMapeo
    {
        public static TareaDTO ADto(this TareaDominio tarea) => new()
        {
            Id = tarea.Id,
            Nombre = tarea.Nombre,
            Estado = tarea.Estado,
            IdCliente = tarea.IdCliente,
        };
    }
}
