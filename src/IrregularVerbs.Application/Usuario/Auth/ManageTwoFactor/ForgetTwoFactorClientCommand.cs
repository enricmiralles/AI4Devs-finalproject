using IrregularVerbs.Application.Behaviours.Authorization;
using IrregularVerbs.Application.Interfaces;
using MediatR;
using Microsoft.AspNetCore.Identity;

namespace IrregularVerbs.Application.Usuario.Auth.ManageTwoFactor
{
    [SinReglasAcceso("Flujo de cuenta: lo llaman las páginas de Identity, que ya exigen sesión cuando hace falta.")]
    public sealed record ForgetTwoFactorClientCommand : ICommand;

    public sealed class ForgetTwoFactorClientHandler(SignInManager<IrregularVerbs.Domain.Usuario.Usuario> signInManager)
        : IRequestHandler<ForgetTwoFactorClientCommand>
    {
        public async Task Handle(ForgetTwoFactorClientCommand request, CancellationToken cancellationToken)
            => await signInManager.ForgetTwoFactorClientAsync();
    }
}
