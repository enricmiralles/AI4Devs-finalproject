using System.Text;
using IrregularVerbs.Application.Interfaces;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.WebUtilities;
using UsuarioDominio = IrregularVerbs.Domain.Usuario.Usuario;

namespace IrregularVerbs.Application.Usuario
{
    /// <summary>
    /// Enlace del correo de confirmación de una cuenta que crea el Administrador. Se construye con la dirección pública
    /// (<see cref="IDireccionPublica"/>, ADR-T-0006), no con el host de la petición. «Continuar» lleva a la página de inicio.
    /// </summary>
    internal static class EnlaceConfirmacionCorreo
    {
        public static async Task<string> ConstruirAsync(UserManager<UsuarioDominio> userManager, IDireccionPublica direccionPublica, UsuarioDominio cuenta)
        {
            string codigo = await userManager.GenerateEmailConfirmationTokenAsync(cuenta);
            codigo = WebEncoders.Base64UrlEncode(Encoding.UTF8.GetBytes(codigo));

            return QueryHelpers.AddQueryString($"{direccionPublica.Base.TrimEnd('/')}/Account/ConfirmEmail", new Dictionary<string, string?>
            {
                ["userId"] = cuenta.Id.ToString(),
                ["code"] = codigo,
                ["returnUrl"] = "/",
            });
        }
    }
}
