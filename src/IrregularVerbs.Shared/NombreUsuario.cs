using System.Linq;

namespace IrregularVerbs.Shared
{
    /// <summary>
    /// Restricción del nombre de usuario, que en la plataforma es el correo electrónico: solo letras sin acentos, dígitos y
    /// <c>- . _ @ +</c> (los caracteres que admite ASP.NET Core Identity por defecto). Un correo con acentos, ñ, ç u otros
    /// caracteres no puede ser nombre de usuario, así que el registro y el alta lo rechazan antes de llegar a Identity. La
    /// usan la configuración de Identity (<c>AllowedUserNameCharacters</c>), los DTO de registro y alta y sus commands.
    /// </summary>
    public static class NombreUsuario
    {
        public const string CaracteresAdmitidos = "abcdefghijklmnopqrstuvwxyzABCDEFGHIJKLMNOPQRSTUVWXYZ0123456789-._@+";

        /// <summary>Expresión regular equivalente a <see cref="CaracteresAdmitidos"/>, para <c>[RegularExpression]</c>.</summary>
        public const string Patron = @"^[a-zA-Z0-9\-._@+]*$";

        /// <summary>True si todos los caracteres de <paramref name="valor"/> están admitidos (un valor vacío lo está).</summary>
        public static bool CaracteresValidos(string valor) => (valor ?? string.Empty).All(c => CaracteresAdmitidos.IndexOf(c) >= 0);
    }
}
