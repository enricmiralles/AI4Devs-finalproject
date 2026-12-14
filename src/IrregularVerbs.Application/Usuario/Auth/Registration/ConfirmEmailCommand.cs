using IrregularVerbs.Application.Behaviours.Authorization;
using System.Text;
using IrregularVerbs.Application.Interfaces;
using MediatR;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.WebUtilities;

namespace IrregularVerbs.Application.Usuario.Auth.Registration
{
    [SinReglasAcceso("Flujo de cuenta anterior a la sesión: lo llaman las páginas de Identity antes de que exista la sesión.")]
    public sealed record ConfirmEmailCommand(string UserId, string Code) : ICommand<ConfirmEmailResult>;

    public sealed record ConfirmEmailResult(bool UserFound, bool Succeeded);

    public sealed class ConfirmEmailHandler(UserManager<IrregularVerbs.Domain.Usuario.Usuario> userManager)
        : IRequestHandler<ConfirmEmailCommand, ConfirmEmailResult>
    {
        public async Task<ConfirmEmailResult> Handle(ConfirmEmailCommand request, CancellationToken cancellationToken)
        {
            var user = await userManager.FindByIdAsync(request.UserId);
            if (user is null)
            {
                return new ConfirmEmailResult(false, false);
            }

            var code = Encoding.UTF8.GetString(WebEncoders.Base64UrlDecode(request.Code));
            var result = await userManager.ConfirmEmailAsync(user, code);

            if (result.Succeeded)
            {
                // Un solo uso (E01-HU17 R4, CA8): el sello nuevo deja sin valor este enlace y cualquier otro anterior. No hay
                // sesiones que cerrar, porque una cuenta pendiente no puede entrar. Confirmar no reactiva la cuenta (RN7).
                await userManager.UpdateSecurityStampAsync(user);
                await EnlaceConfirmacionVigente.BorrarAsync(userManager, user);
            }

            return new ConfirmEmailResult(true, result.Succeeded);
        }
    }
}
