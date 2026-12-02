using IrregularVerbs.Shared;

namespace IrregularVerbs.Application.Behaviours.Authorization
{
    /// <summary>
    /// Exige una política de autorización para ejecutar el request: el atajo <c>[AuthorizeActions(Rol.X)]</c> usa la
    /// política del rol y <c>[AuthorizeActions(Politicas.X)]</c> una política con nombre (ver <c>Politicas</c> en
    /// <c>IrregularVerbs.Shared</c>). Varios atributos sobre el mismo request se combinan con AND; un OR se expresa dentro de
    /// la política.
    /// </summary>
    [AttributeUsage(AttributeTargets.Class, AllowMultiple = true, Inherited = true)]
    public class AuthorizeActionsAttribute : Attribute
    {
        public AuthorizeActionsAttribute(Rol rol)
        {
            this.Politica = rol.ToString();
        }

        public AuthorizeActionsAttribute(string politica)
        {
            if (string.IsNullOrWhiteSpace(politica))
            {
                throw new ArgumentException("La política es obligatoria.", nameof(politica));
            }

            this.Politica = politica;
        }

        /// <summary>Nombre de la política que debe cumplir quien ejecuta el request.</summary>
        public string Politica { get; }
    }
}
