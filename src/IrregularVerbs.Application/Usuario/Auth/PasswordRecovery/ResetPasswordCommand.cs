using IrregularVerbs.Application.Behaviours.Authorization;
using IrregularVerbs.Application.Interfaces;
using MediatR;
using Microsoft.AspNetCore.Identity;

namespace IrregularVerbs.Application.Usuario.Auth.PasswordRecovery
{
    [SinReglasAcceso("Flujo de cuenta anterior a la sesión: lo llaman las páginas de Identity antes de que exista la sesión.")]
    public sealed record ResetPasswordCommand(string Email, string Code, string Password) : ICommand<ResetPasswordResult>;

    public sealed record ResetPasswordResult(bool UserFound, bool Succeeded, IReadOnlyList<string> Errors);

    public sealed class ResetPasswordHandler(UserManager<IrregularVerbs.Domain.Usuario.Usuario> userManager)
        : IRequestHandler<ResetPasswordCommand, ResetPasswordResult>
    {
        public async Task<ResetPasswordResult> Handle(ResetPasswordCommand request, CancellationToken cancellationToken)
        {
            var user = await userManager.FindByEmailAsync(request.Email);
            if (user is null)
            {
                // Don't reveal that the user does not exist.
                return new ResetPasswordResult(false, false, []);
            }

            var result = await userManager.ResetPasswordAsync(user, request.Code, request.Password);
            return new ResetPasswordResult(true, result.Succeeded, result.Errors.Select(e => e.Description).ToArray());
        }
    }
}
