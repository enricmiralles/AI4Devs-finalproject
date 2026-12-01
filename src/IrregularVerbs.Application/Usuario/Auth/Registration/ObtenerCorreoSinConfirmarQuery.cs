using IrregularVerbs.Application.Behaviours.Authorization;
using IrregularVerbs.Application.Interfaces;
using MediatR;
using Microsoft.AspNetCore.Identity;

namespace IrregularVerbs.Application.Usuario.Auth.Registration
{
    /// <summary>Email de la cuenta que identifica el token de la página "Confirma tu correo electrónico".</summary>
    [SinReglasAcceso("Flujo de cuenta anterior a la sesión: lo llaman las páginas de Identity antes de que exista la sesión.")]
    public sealed record ObtenerCorreoSinConfirmarQuery(string? Token) : IQuery<CorreoSinConfirmarDto>;

    /// <param name="TokenValido">False si el token no es válido, ha caducado o la cuenta ya no existe.</param>
    /// <param name="YaConfirmado">La cuenta ya ha confirmado su email: puede iniciar sesión.</param>
    public sealed record CorreoSinConfirmarDto(bool TokenValido, string? Email, bool YaConfirmado);

    public sealed class ObtenerCorreoSinConfirmarHandler(
        UserManager<IrregularVerbs.Domain.Usuario.Usuario> userManager,
        TokenCorreoSinConfirmar tokenCorreoSinConfirmar)
        : IRequestHandler<ObtenerCorreoSinConfirmarQuery, CorreoSinConfirmarDto>
    {
        public async Task<CorreoSinConfirmarDto> Handle(ObtenerCorreoSinConfirmarQuery request, CancellationToken cancellationToken)
        {
            string? userId = tokenCorreoSinConfirmar.Leer(request.Token);
            var user = userId is null ? null : await userManager.FindByIdAsync(userId);

            if (user is null)
            {
                return new CorreoSinConfirmarDto(false, null, false);
            }

            return new CorreoSinConfirmarDto(true, await userManager.GetEmailAsync(user), await userManager.IsEmailConfirmedAsync(user));
        }
    }
}
