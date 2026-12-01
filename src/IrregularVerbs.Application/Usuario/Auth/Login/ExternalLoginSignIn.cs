using IrregularVerbs.Application.Behaviours.Authorization;
using System.Security.Claims;
using IrregularVerbs.Application.Interfaces;
using IrregularVerbs.Application.Usuario.Auth.Registration;
using MediatR;
using Microsoft.AspNetCore.Identity;

namespace IrregularVerbs.Application.Usuario.Auth.Login
{
    [SinReglasAcceso("Flujo de cuenta anterior a la sesión: lo llaman las páginas de Identity antes de que exista la sesión.")]
    public sealed record ExternalLoginSignInCommand(string LoginProvider, string ProviderKey) : ICommand<ExternalLoginSignInResult>;

    /// <param name="TokenCorreoSinConfirmar">
    /// Si la identidad externa está vinculada a una cuenta que todavía no ha confirmado su email, token para la página
    /// "Confirma tu correo electrónico".
    /// </param>
    /// <param name="CorreoNoVerificado">
    /// Existe una cuenta con el email del proveedor, pero el proveedor no lo ha verificado: no se vincula.
    /// </param>
    public sealed record ExternalLoginSignInResult(bool Succeeded, bool IsLockedOut, string? TokenCorreoSinConfirmar = null, bool CorreoNoVerificado = false);

    public sealed class ExternalLoginSignInHandler(
        SignInManager<Domain.Usuario.Usuario> signInManager,
        UserManager<Domain.Usuario.Usuario> userManager,
        TokenCorreoSinConfirmar tokenCorreoSinConfirmar)
        : IRequestHandler<ExternalLoginSignInCommand, ExternalLoginSignInResult>
    {
        public async Task<ExternalLoginSignInResult> Handle(ExternalLoginSignInCommand request, CancellationToken cancellationToken)
        {
            var result = await signInManager.ExternalLoginSignInAsync(
                request.LoginProvider, request.ProviderKey, isPersistent: false, bypassTwoFactor: true);

            if (result.IsNotAllowed)
            {
                // La identidad externa ya demuestra que es la titular: se le puede ofrecer reenviar el enlace de confirmación.
                var user = await userManager.FindByLoginAsync(request.LoginProvider, request.ProviderKey);
                if (user is not null && !await userManager.IsEmailConfirmedAsync(user))
                {
                    return new ExternalLoginSignInResult(false, false, tokenCorreoSinConfirmar.Emitir(await userManager.GetUserIdAsync(user)));
                }
            }

            if (!result.Succeeded && !result.IsLockedOut && !result.IsNotAllowed)
            {
                return await VincularPorEmailAsync(request);
            }

            return new ExternalLoginSignInResult(result.Succeeded, result.IsLockedOut);
        }

        /// <summary>
        /// La identidad externa no está vinculada a ninguna cuenta. Si ya existe una cuenta con el email que entrega el
        /// proveedor (p. ej. el administrador inicial o una cuenta dada de alta por el Administrador), se le vincula, se da
        /// su email por confirmado (lo acredita el proveedor) y se inicia la sesión, solo si el proveedor ha verificado el
        /// email (<see cref="ProveedoresLoginExterno.CorreoVerificado"/>): si no, cualquiera que registrara en el proveedor
        /// el email de otra persona entraría en su cuenta. Si no existe, no se hace nada: la página ofrecerá el alta si el
        /// registro está abierto.
        /// </summary>
        private async Task<ExternalLoginSignInResult> VincularPorEmailAsync(ExternalLoginSignInCommand request)
        {
            var info = await signInManager.GetExternalLoginInfoAsync();
            string? email = info?.Principal.FindFirst(ClaimTypes.Email)?.Value;
            var user = string.IsNullOrWhiteSpace(email) ? null : await userManager.FindByEmailAsync(email);

            if (info is null || user is null)
            {
                return new ExternalLoginSignInResult(false, false);
            }

            if (!ProveedoresLoginExterno.CorreoVerificado(info.LoginProvider, info.Principal))
            {
                return new ExternalLoginSignInResult(false, false, CorreoNoVerificado: true);
            }

            if (!(await userManager.AddLoginAsync(user, info)).Succeeded)
            {
                return new ExternalLoginSignInResult(false, false);
            }

            if (!await userManager.IsEmailConfirmedAsync(user))
            {
                await userManager.ConfirmEmailAsync(user, await userManager.GenerateEmailConfirmationTokenAsync(user));
            }

            var result = await signInManager.ExternalLoginSignInAsync(
                request.LoginProvider, request.ProviderKey, isPersistent: false, bypassTwoFactor: true);

            return new ExternalLoginSignInResult(result.Succeeded, result.IsLockedOut);
        }
    }
}
