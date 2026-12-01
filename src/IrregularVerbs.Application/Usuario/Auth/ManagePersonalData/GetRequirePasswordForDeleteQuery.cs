using IrregularVerbs.Application.Behaviours.Authorization;
using System.Security.Claims;
using IrregularVerbs.Application.Interfaces;
using MediatR;
using Microsoft.AspNetCore.Identity;

namespace IrregularVerbs.Application.Usuario.Auth.ManagePersonalData
{
    [SinReglasAcceso("Flujo de cuenta: lo llaman las páginas de Identity, que ya exigen sesión cuando hace falta.")]
    public sealed record GetRequirePasswordForDeleteQuery(ClaimsPrincipal User) : IQuery<bool?>;

    public sealed class GetRequirePasswordForDeleteHandler(UserManager<IrregularVerbs.Domain.Usuario.Usuario> userManager)
        : IRequestHandler<GetRequirePasswordForDeleteQuery, bool?>
    {
        public async Task<bool?> Handle(GetRequirePasswordForDeleteQuery request, CancellationToken cancellationToken)
        {
            var user = await userManager.GetUserAsync(request.User);
            return user is null ? null : await userManager.HasPasswordAsync(user);
        }
    }
}
