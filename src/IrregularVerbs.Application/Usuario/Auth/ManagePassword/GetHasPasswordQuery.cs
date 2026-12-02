using IrregularVerbs.Application.Behaviours.Authorization;
using System.Security.Claims;
using IrregularVerbs.Application.Interfaces;
using MediatR;
using Microsoft.AspNetCore.Identity;

namespace IrregularVerbs.Application.Usuario.Auth.ManagePassword
{
    [SinReglasAcceso("Flujo de cuenta: lo llaman las páginas de Identity, que ya exigen sesión cuando hace falta.")]
    public sealed record GetHasPasswordQuery(ClaimsPrincipal User) : IQuery<bool?>;

    public sealed class GetHasPasswordHandler(UserManager<IrregularVerbs.Domain.Usuario.Usuario> userManager)
        : IRequestHandler<GetHasPasswordQuery, bool?>
    {
        public async Task<bool?> Handle(GetHasPasswordQuery request, CancellationToken cancellationToken)
        {
            var user = await userManager.GetUserAsync(request.User);
            return user is null ? null : await userManager.HasPasswordAsync(user);
        }
    }
}
