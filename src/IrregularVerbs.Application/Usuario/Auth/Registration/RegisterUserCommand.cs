using IrregularVerbs.Application.Behaviours.Authorization;
using System.Text;
using System.Text.Encodings.Web;
using IrregularVerbs.Application.Interfaces;
using IrregularVerbs.Application.Configuration;
using MediatR;
using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.WebUtilities;
using Microsoft.Extensions.Localization;
using Microsoft.Extensions.Options;
using IrregularVerbs.Application.Behaviours.LogPerformance;

namespace IrregularVerbs.Application.Usuario.Auth.Registration
{
    [SinReglasAcceso("Flujo de cuenta anterior a la sesión: lo llaman las páginas de Identity antes de que exista la sesión.")]
    [LogPerformanceExcludeContent]
    public sealed record RegisterUserCommand(string Email, string Password, string? ReturnUrl) : ICommand<RegisterUserResult>;

    public sealed record RegisterUserResult(bool Succeeded, IReadOnlyList<string> Errors, bool RequiresConfirmedAccount);

    public sealed class RegisterUserHandler(
        UserManager<IrregularVerbs.Domain.Usuario.Usuario> userManager,
        IUserStore<IrregularVerbs.Domain.Usuario.Usuario> userStore,
        SignInManager<IrregularVerbs.Domain.Usuario.Usuario> signInManager,
        IEmailSender<IrregularVerbs.Domain.Usuario.Usuario> emailSender,
        NavigationManager navigationManager,
        IOptions<AutenticacionSettings> autenticacionSettings,
        IStringLocalizer<IrregularVerbs.Idioma.Textos> localizer,
        TimeProvider timeProvider)
        : IRequestHandler<RegisterUserCommand, RegisterUserResult>
    {
        public async Task<RegisterUserResult> Handle(RegisterUserCommand request, CancellationToken cancellationToken)
        {
            // Defensa adicional: la página ya no está disponible sin usuarios locales o sin registro abierto.
            if (!autenticacionSettings.Value.PermiteRegistroLocal)
            {
                return new RegisterUserResult(false, [localizer[nameof(IrregularVerbs.Idioma.Recursos.Textos.RegistroNoDisponible)].Value], false);
            }

            // El correo es el nombre de usuario, que no admite acentos ni otros caracteres especiales (también lo comprueba
            // el formulario, pero el command puede llamarse sin él).
            if (!IrregularVerbs.Shared.NombreUsuario.CaracteresValidos(request.Email))
            {
                return new RegisterUserResult(false, [localizer[nameof(IrregularVerbs.Idioma.Recursos.Textos.UsuarioEmailConAcentos)].Value], false);
            }

            IrregularVerbs.Domain.Usuario.Usuario user = new IrregularVerbs.Domain.Usuario.Usuario(request.Email, request.Email, timeProvider.GetLocalNow().DateTime, "", "");
            await userStore.SetUserNameAsync(user, request.Email, cancellationToken);
            var emailStore = (IUserEmailStore<IrregularVerbs.Domain.Usuario.Usuario>)userStore;
            await emailStore.SetEmailAsync(user, request.Email, cancellationToken);

            var result = await userManager.CreateAsync(user, request.Password);
            if (!result.Succeeded)
            {
                return new RegisterUserResult(false, result.Errors.Select(e => e.Description).ToArray(), false);
            }

            // Sin confirmación del email (Autenticacion:ConfirmarEmail:RequiereConfirmarEmail = false) no se envía ningún correo: la cuenta
            // queda con el email sin confirmar e inicia la sesión directamente.
            if (!userManager.Options.SignIn.RequireConfirmedAccount)
            {
                await signInManager.SignInAsync(user, isPersistent: false);
                return new RegisterUserResult(true, [], false);
            }

            var userId = await userManager.GetUserIdAsync(user);
            var code = await userManager.GenerateEmailConfirmationTokenAsync(user);
            code = WebEncoders.Base64UrlEncode(Encoding.UTF8.GetBytes(code));
            var callbackUrl = navigationManager.GetUriWithQueryParameters(
                navigationManager.ToAbsoluteUri("Account/ConfirmEmail").AbsoluteUri,
                // "Continuar" retoma la operación de la que venía (p. ej. /connect/authorize de una aplicación) o, si no hay
                // ninguna, lleva a la página de inicio (ConfirmEmail).
                new Dictionary<string, object?> { ["userId"] = userId, ["code"] = code, ["returnUrl"] = string.IsNullOrWhiteSpace(request.ReturnUrl) ? "/" : request.ReturnUrl });

            await emailSender.SendConfirmationLinkAsync(user, request.Email, HtmlEncoder.Default.Encode(callbackUrl));

            // Después de enviar: si el envío falla no queda como vigente un enlace que nadie ha recibido (E01-HU17 R7).
            await EnlaceConfirmacionVigente.RegistrarAsync(userManager, user, timeProvider.GetUtcNow());

            return new RegisterUserResult(true, [], true);
        }
    }
}
