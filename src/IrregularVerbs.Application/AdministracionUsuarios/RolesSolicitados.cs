using IrregularVerbs.Shared;
using IrregularVerbs.Shared.Exceptions;

namespace IrregularVerbs.Application.AdministracionUsuarios
{
    /// <summary>Normaliza los roles pedidos al crear o actualizar una cuenta.</summary>
    internal static class RolesSolicitados
    {
        /// <summary>
        /// Lleva cada rol a su nombre canónico (sin distinguir mayúsculas) y quita los duplicados; uno desconocido
        /// lanza <c>RolDesconocido</c>.
        /// </summary>
        public static List<string> Normalizar(IEnumerable<string>? roles)
        {
            var resultado = new List<string>();

            foreach (string rol in roles ?? [])
            {
                string? conocido = RolesPlataforma.Todos.FirstOrDefault(r => string.Equals(r, rol?.Trim(), StringComparison.OrdinalIgnoreCase));

                if (conocido == null)
                {
                    throw new ValidationException("RolDesconocido", string.Empty, null);
                }

                if (!resultado.Contains(conocido))
                {
                    resultado.Add(conocido);
                }
            }

            return resultado;
        }
    }
}
