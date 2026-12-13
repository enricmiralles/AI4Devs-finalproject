using IrregularVerbs.Application.Behaviours.Authorization;
using System.Text;
using System.Text.Encodings.Web;
using IrregularVerbs.Application.Configuration;
using IrregularVerbs.Application.Interfaces;
using MediatR;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.WebUtilities;
using Microsoft.Extensions.Options;

namespace IrregularVerbs.Application.Usuario.Auth.PasswordRecovery
{
    [SinReglasAcceso("Flujo de cuenta anterior a la sesión: lo llaman las páginas de Identity antes de que exista la sesión.")]
    public sealed record ForgotPasswordCommand(string Email) : ICommand<ForgotPasswordResult>;

    /// <param name="EnlaceVigente">
    /// La cuenta ya tiene un enlace enviado que sigue vigente: no se ha enviado otro (E01-HU04, R9, RN6). Revela que el correo
    /// tiene cuenta; es una excepción aceptada. En el resto de casos es <c>false</c>, haya o no cuenta.
    /// </param>
    public sealed record ForgotPasswordResult(bool EnlaceVigente);

    public sealed class ForgotPasswordHandler(
        UserManager<IrregularVerbs.Domain.Usuario.Usuario> userManager,
        IEmailSender<IrregularVerbs.Domain.Usuario.Usuario> emailSender,
        IDireccionPublica direccionPublica,
        IOptions<AutenticacionSettings> settings,
        TimeProvider timeProvider)
        : IRequestHandler<ForgotPasswordCommand, ForgotPasswordResult>
    {
        public async Task<ForgotPasswordResult> Handle(ForgotPasswordCommand request, CancellationToken cancellationToken)
        {
            var user = await userManager.FindByEmailAsync(request.Email);
            // Si se exige confirmar el email, solo se envía a cuentas confirmadas; si no se exige, ninguna cuenta nueva lo
            // estaría y nadie podría recuperar su contraseña. En ningún caso se revela si la cuenta existe o está confirmada.
            if (user is null
                || (userManager.Options.SignIn.RequireConfirmedAccount && !await userManager.IsEmailConfirmedAsync(user)))
            {
                return new ForgotPasswordResult(false);
            }

            var duracion = TimeSpan.FromMinutes(settings.Value.RecuperacionPassword.MinutosEnlace);
            var ahora = timeProvider.GetUtcNow();
            if (await EnlaceRecuperacionVigente.EstaVigenteAsync(userManager, user, ahora, duracion))
            {
                return new ForgotPasswordResult(true);
            }

            var code = await userManager.GeneratePasswordResetTokenAsync(user);
            code = WebEncoders.Base64UrlEncode(Encoding.UTF8.GetBytes(code));
            // La dirección pública configurada, no el host de la petición: un tercero podría falsearlo para recibir el token.
            var callbackUrl = $"{direccionPublica.Base}/Account/ResetPassword?code={Uri.EscapeDataString(code)}";

            await emailSender.SendPasswordResetLinkAsync(user, request.Email, HtmlEncoder.Default.Encode(callbackUrl));

            // Después de enviar: si el envío falla no queda como vigente un enlace que nadie ha recibido.
            await EnlaceRecuperacionVigente.RegistrarAsync(userManager, user, ahora);

            return new ForgotPasswordResult(false);
        }
    }
}
