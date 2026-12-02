namespace IrregularVerbs.Application.Behaviours.Authorization
{
    /// <summary>
    /// El request no exige ningún rol ni política: basta con una sesión, sea de una persona o de una aplicación (token
    /// de <c>client_credentials</c>). Sin sesión se responde 401. Si el request lee la cuenta actual, se usa
    /// <see cref="RequiereUsuarioAttribute"/>.
    /// </summary>
    [AttributeUsage(AttributeTargets.Class, AllowMultiple = false, Inherited = true)]
    public class RequiereSesionAttribute : Attribute
    {
    }
}
