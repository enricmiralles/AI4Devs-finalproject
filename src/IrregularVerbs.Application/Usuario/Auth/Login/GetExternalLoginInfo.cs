using IrregularVerbs.Application.Behaviours.Authorization;
using IrregularVerbs.Application.Interfaces;
using MediatR;
using Microsoft.AspNetCore.Identity;
using System;
using System.Collections.Generic;
using System.Text;

namespace IrregularVerbs.Application.Usuario.Auth.Login
{
    /// <param name="CorreoVerificado">Si el proveedor ha verificado <paramref name="Email"/> (ver <see cref="ProveedoresLoginExterno.CorreoVerificado"/>).</param>
    public sealed record ExternalLoginInfoDto(string LoginProvider, string ProviderKey, string? ProviderDisplayName, string? Email, bool CorreoVerificado);

    [SinReglasAcceso("Flujo de cuenta anterior a la sesión: lo llaman las páginas de Identity antes de que exista la sesión.")]
    public sealed record GetExternalLoginInfoQuery : IQuery<ExternalLoginInfoDto?>;

    public sealed class GetExternalLoginInfoHandler(SignInManager<Domain.Usuario.Usuario> signInManager)
        : IRequestHandler<GetExternalLoginInfoQuery, ExternalLoginInfoDto?>
    {
        public async Task<ExternalLoginInfoDto?> Handle(GetExternalLoginInfoQuery request, CancellationToken cancellationToken)
        {
            var info = await signInManager.GetExternalLoginInfoAsync();
            if (info is null)
            {
                return null;
            }

            var email = info.Principal.FindFirst(System.Security.Claims.ClaimTypes.Email)?.Value;
            return new ExternalLoginInfoDto(info.LoginProvider, info.ProviderKey, info.ProviderDisplayName, email,
                ProveedoresLoginExterno.CorreoVerificado(info.LoginProvider, info.Principal));
        }
    }
}
