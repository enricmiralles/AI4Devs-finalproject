namespace IrregularVerbs.Application.Behaviours.Authorization
{
    /// <summary>
    /// El request no exige ningún rol ni política, pero la sesión debe identificar a una persona con cuenta (cookie o
    /// token de un flujo con persona). Sin sesión se responde 401 y con la de una aplicación (token de
    /// <c>client_credentials</c>), 403. Es la marca de cualquier request que lea la cuenta actual
    /// (<c>ICurrentUser.GetUserId</c>) o sus datos.
    /// </summary>
    [AttributeUsage(AttributeTargets.Class, AllowMultiple = false, Inherited = true)]
    public class RequiereUsuarioAttribute : Attribute
    {
    }
}
