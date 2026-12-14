using IrregularVerbs.Application.Behaviours.Authorization;
using IrregularVerbs.Application.Interfaces;
using MediatR;
using Microsoft.AspNetCore.Identity;
using System;
using System.Collections.Generic;
using System.Text;
using IrregularVerbs.Application.Behaviours.LogPerformance;

namespace IrregularVerbs.Application.Usuario.Auth.Login
{
    [SinReglasAcceso("Flujo de cuenta anterior a la sesión: lo llaman las páginas de Identity antes de que exista la sesión.")]
    [LogPerformanceExcludeContent]
    public sealed record LoginWithRecoveryCodeCommand(string RecoveryCode) : ICommand<TwoFactorSignInResult>;

    public sealed class LoginWithRecoveryCodeHandler(SignInManager<Domain.Usuario.Usuario> signInManager)
        : IRequestHandler<LoginWithRecoveryCodeCommand, TwoFactorSignInResult>
    {
        public async Task<TwoFactorSignInResult> Handle(LoginWithRecoveryCodeCommand request, CancellationToken cancellationToken)
        {
            var code = request.RecoveryCode.Replace(" ", string.Empty);
            var result = await signInManager.TwoFactorRecoveryCodeSignInAsync(code);
            return new TwoFactorSignInResult(result.Succeeded, result.IsLockedOut);
        }
    }
}
