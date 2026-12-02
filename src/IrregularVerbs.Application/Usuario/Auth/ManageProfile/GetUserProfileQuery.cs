using IrregularVerbs.Application.Behaviours.Authorization;
using System.Security.Claims;
using IrregularVerbs.Application.Interfaces;
using MediatR;
using Microsoft.AspNetCore.Identity;

namespace IrregularVerbs.Application.Usuario.Auth.ManagePersonalData
{
    [SinReglasAcceso("Flujo de cuenta: lo llaman las páginas de Identity, que ya exigen sesión cuando hace falta.")]
    public sealed record GetUserProfileQuery(ClaimsPrincipal User) : IQuery<UserProfileDto?>;

    public sealed record UserProfileDto(string? UserName, string? PhoneNumber);

    public sealed class GetUserProfileHandler(UserManager<IrregularVerbs.Domain.Usuario.Usuario> userManager)
        : IRequestHandler<GetUserProfileQuery, UserProfileDto?>
    {
        public async Task<UserProfileDto?> Handle(GetUserProfileQuery request, CancellationToken cancellationToken)
        {
            var user = await userManager.GetUserAsync(request.User);
            if (user is null)
            {
                return null;
            }

            var userName = await userManager.GetUserNameAsync(user);
            var phoneNumber = await userManager.GetPhoneNumberAsync(user);
            return new UserProfileDto(userName, phoneNumber);
        }
    }
}
