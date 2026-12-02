using IrregularVerbs.Application.Behaviours.Authorization;
using IrregularVerbs.Application.Interfaces;
using MediatR;
using Microsoft.AspNetCore.Identity;
using System;
using System.Collections.Generic;
using System.Text;

namespace IrregularVerbs.Application.Usuario.Auth.Login
{
    [SinReglasAcceso("Flujo de cuenta anterior a la sesión: lo llaman las páginas de Identity antes de que exista la sesión.")]
    public sealed record GetTwoFactorAuthenticationUserQuery : IQuery<bool>;

    public sealed class GetTwoFactorAuthenticationUserHandler(SignInManager<Domain.Usuario.Usuario> signInManager)
        : IRequestHandler<GetTwoFactorAuthenticationUserQuery, bool>
    {
        public async Task<bool> Handle(GetTwoFactorAuthenticationUserQuery request, CancellationToken cancellationToken)
            => await signInManager.GetTwoFactorAuthenticationUserAsync() is not null;
    }

    

    
}
