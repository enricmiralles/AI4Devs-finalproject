using IrregularVerbs.Application.Behaviours.Authorization;
using System.Security.Claims;
using IrregularVerbs.Application.Interfaces;
using MediatR;
using Microsoft.AspNetCore.Identity;

namespace IrregularVerbs.Application.Usuario.Auth.ManageEmail
{
    [SinReglasAcceso("Flujo de cuenta: lo llaman las páginas de Identity, que ya exigen sesión cuando hace falta.")]
    public sealed record GetUserEmailQuery(ClaimsPrincipal User) : IQuery<UserEmailDto?>;

    public sealed record UserEmailDto(string? Email, bool IsEmailConfirmed);

    public sealed class GetUserEmailHandler(UserManager<Domain.Usuario.Usuario> userManager)
        : IRequestHandler<GetUserEmailQuery, UserEmailDto?>
    {
        public async Task<UserEmailDto?> Handle(GetUserEmailQuery request, CancellationToken cancellationToken)
        {
            var user = await userManager.GetUserAsync(request.User);
            if (user is null)
            {
                return null;
            }

            var email = await userManager.GetEmailAsync(user);
            var confirmed = await userManager.IsEmailConfirmedAsync(user);
            return new UserEmailDto(email, confirmed);
        }
    }
}
