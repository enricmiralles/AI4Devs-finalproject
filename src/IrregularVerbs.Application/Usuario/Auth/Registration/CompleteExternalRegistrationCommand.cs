using IrregularVerbs.Application.Behaviours.Authorization;
using System.Security.Claims;
using IrregularVerbs.Application.Interfaces;
using IrregularVerbs.Application.Configuration;
using MediatR;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Localization;
using Microsoft.Extensions.Options;

namespace IrregularVerbs.Application.Usuario.Auth.Registration
{
    /// <summary>
    /// Completa el alta tras identificarse con un proveedor externo (Microsoft o Google). El email es siempre el que entrega
    /// el proveedor (la persona no puede cambiarlo) y se da por confirmado: no se envía ningún correo de confirmación y la
    /// sesión se inicia directamente. Por eso se exige que el proveedor lo haya verificado
    /// (<see cref="Login.ProveedoresLoginExterno.CorreoVerificado"/>).
    /// </summary>
    [SinReglasAcceso("Flujo de cuenta anterior a la sesión: lo llaman las páginas de Identity antes de que exista la sesión.")]
    public sealed record CompleteExternalRegistrationCommand : ICommand<RegisterUserResult>;

    public sealed class CompleteExternalRegistrationHandler(
        UserManager<IrregularVerbs.Domain.Usuario.Usuario> userManager,
        IUserStore<IrregularVerbs.Domain.Usuario.Usuario> userStore,
        SignInManager<IrregularVerbs.Domain.Usuario.Usuario> signInManager,
        IOptions<AutenticacionSettings> autenticacionSettings,
        IStringLocalizer<IrregularVerbs.Idioma.Textos> localizer,
        TimeProvider timeProvider)
        : IRequestHandler<CompleteExternalRegistrationCommand, RegisterUserResult>
    {
        public async Task<RegisterUserResult> Handle(CompleteExternalRegistrationCommand request, CancellationToken cancellationToken)
        {
            // Sin registro abierto (Autenticacion:UserRegistration = false) las cuentas solo las crea el Administrador.
            if (!autenticacionSettings.Value.UserRegistration)
            {
                return new RegisterUserResult(false, [localizer[nameof(IrregularVerbs.Idioma.Recursos.Textos.RegistroNoDisponible)].Value], false);
            }

            var info = await signInManager.GetExternalLoginInfoAsync();
            if (info is null)
            {
                return new RegisterUserResult(false, [localizer[nameof(IrregularVerbs.Idioma.Recursos.Textos.LoginExternoInfoNoDisponible)].Value], false);
            }

            string? email = info.Principal.FindFirst(ClaimTypes.Email)?.Value;
            if (string.IsNullOrWhiteSpace(email))
            {
                return new RegisterUserResult(false, [localizer[nameof(IrregularVerbs.Idioma.Recursos.Textos.LoginExternoSinCorreo)].Value], false);
            }

            if (!Login.ProveedoresLoginExterno.CorreoVerificado(info.LoginProvider, info.Principal))
            {
                return new RegisterUserResult(false, [localizer[nameof(IrregularVerbs.Idioma.Recursos.Textos.LoginExternoCorreoSinVerificar)].Value], false);
            }

            // El correo del proveedor será el nombre de usuario, que no admite acentos ni otros caracteres especiales.
            if (!IrregularVerbs.Shared.NombreUsuario.CaracteresValidos(email))
            {
                return new RegisterUserResult(false, [localizer[nameof(IrregularVerbs.Idioma.Recursos.Textos.UsuarioEmailConAcentos)].Value], false);
            }

            IrregularVerbs.Domain.Usuario.Usuario user = new IrregularVerbs.Domain.Usuario.Usuario(email, email, timeProvider.GetLocalNow().DateTime, "", "", "")
            {
                EmailConfirmed = true,
            };
            await userStore.SetUserNameAsync(user, email, cancellationToken);
            var emailStore = (IUserEmailStore<IrregularVerbs.Domain.Usuario.Usuario>)userStore;
            await emailStore.SetEmailAsync(user, email, cancellationToken);

            var createResult = await userManager.CreateAsync(user);
            if (!createResult.Succeeded)
            {
                return new RegisterUserResult(false, createResult.Errors.Select(e => e.Description).ToArray(), false);
            }

            var addLoginResult = await userManager.AddLoginAsync(user, info);
            if (!addLoginResult.Succeeded)
            {
                return new RegisterUserResult(false, addLoginResult.Errors.Select(e => e.Description).ToArray(), false);
            }

            await signInManager.SignInAsync(user, isPersistent: false, info.LoginProvider);

            return new RegisterUserResult(true, [], false);
        }
    }
}
