using IrregularVerbs.Application.Behaviours.Authorization;
using System.Security.Claims;
using IrregularVerbs.Application.Interfaces;
using MediatR;
using Microsoft.AspNetCore.Identity;

namespace IrregularVerbs.Application.Usuario.Auth.ManagePersonalData
{
    [SinReglasAcceso("Flujo de cuenta: lo llaman las páginas de Identity, que ya exigen sesión cuando hace falta.")]
    public sealed record UpdateProfileCommand(ClaimsPrincipal User, string? PhoneNumber) : ICommand<UpdateProfileResult>;

    public sealed record UpdateProfileResult(bool UserFound, bool Succeeded);

    public sealed class UpdateProfileHandler(UserManager<IrregularVerbs.Domain.Usuario.Usuario> userManager, SignInManager<IrregularVerbs.Domain.Usuario.Usuario> signInManager)
        : IRequestHandler<UpdateProfileCommand, UpdateProfileResult>
    {
        public async Task<UpdateProfileResult> Handle(UpdateProfileCommand request, CancellationToken cancellationToken)
        {
            var user = await userManager.GetUserAsync(request.User);
            if (user is null)
            {
                return new UpdateProfileResult(false, false);
            }

            var currentPhoneNumber = await userManager.GetPhoneNumberAsync(user);
            if (request.PhoneNumber != currentPhoneNumber)
            {
                var setPhoneResult = await userManager.SetPhoneNumberAsync(user, request.PhoneNumber);
                if (!setPhoneResult.Succeeded)
                {
                    return new UpdateProfileResult(true, false);
                }
            }

            await signInManager.RefreshSignInAsync(user);
            return new UpdateProfileResult(true, true);
        }
    }
}
