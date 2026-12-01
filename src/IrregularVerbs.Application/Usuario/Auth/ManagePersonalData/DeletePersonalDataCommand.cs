using IrregularVerbs.Application.Behaviours.Authorization;
using System.Security.Claims;
using IrregularVerbs.Application.Interfaces;
using MediatR;
using Microsoft.AspNetCore.Identity;

namespace IrregularVerbs.Application.Usuario.Auth.ManagePersonalData
{
    [SinReglasAcceso("Flujo de cuenta: lo llaman las páginas de Identity, que ya exigen sesión cuando hace falta.")]
    public sealed record DeletePersonalDataCommand(ClaimsPrincipal User, string Password) : ICommand<DeletePersonalDataResult>;

    public sealed record DeletePersonalDataResult(bool UserFound, bool PasswordValid, bool Succeeded);

    public sealed class DeletePersonalDataHandler(UserManager<IrregularVerbs.Domain.Usuario.Usuario> userManager, SignInManager<IrregularVerbs.Domain.Usuario.Usuario> signInManager)
        : IRequestHandler<DeletePersonalDataCommand, DeletePersonalDataResult>
    {
        public async Task<DeletePersonalDataResult> Handle(DeletePersonalDataCommand request, CancellationToken cancellationToken)
        {
            var user = await userManager.GetUserAsync(request.User);
            if (user is null)
            {
                return new DeletePersonalDataResult(false, false, false);
            }

            if (await userManager.HasPasswordAsync(user) && !await userManager.CheckPasswordAsync(user, request.Password))
            {
                return new DeletePersonalDataResult(true, false, false);
            }

            // Otros agregados pueden rechazar el borrado al guardar (UsuarioEliminadoEvent).
            user.PrepararBorrado();
            var result = await userManager.DeleteAsync(user);
            if (!result.Succeeded)
            {
                return new DeletePersonalDataResult(true, true, false);
            }

            await signInManager.SignOutAsync();
            return new DeletePersonalDataResult(true, true, true);
        }
    }
}
