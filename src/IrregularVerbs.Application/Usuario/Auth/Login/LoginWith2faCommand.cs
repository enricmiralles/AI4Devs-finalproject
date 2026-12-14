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
    public sealed record LoginWith2faCommand(string TwoFactorCode, bool RememberMe, bool RememberMachine)
        : ICommand<TwoFactorSignInResult>;



    public sealed record TwoFactorSignInResult(bool Succeeded, bool IsLockedOut);

    public sealed class LoginWith2faHandler(SignInManager<Domain.Usuario.Usuario> signInManager)
        : IRequestHandler<LoginWith2faCommand, TwoFactorSignInResult>
    {
        public async Task<TwoFactorSignInResult> Handle(LoginWith2faCommand request, CancellationToken cancellationToken)
        {
            var code = request.TwoFactorCode.Replace(" ", string.Empty).Replace("-", string.Empty);
            var result = await signInManager.TwoFactorAuthenticatorSignInAsync(code, request.RememberMe, request.RememberMachine);
            return new TwoFactorSignInResult(result.Succeeded, result.IsLockedOut);
        }
    }
}
