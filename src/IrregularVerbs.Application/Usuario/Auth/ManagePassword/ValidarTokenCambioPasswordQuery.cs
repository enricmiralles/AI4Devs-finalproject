using IrregularVerbs.Application.Behaviours.Authorization;
using IrregularVerbs.Application.Interfaces;
using IrregularVerbs.Application.Usuario.Auth.Registration;
using MediatR;
using Microsoft.AspNetCore.Identity;

namespace IrregularVerbs.Application.Usuario.Auth.ManagePassword
{
    /// <summary>True si el token de la página "Cambia tu contraseña" es válido y la cuenta todavía tiene que cambiarla.</summary>
    [SinReglasAcceso("Flujo de cuenta anterior a la sesión: lo llaman las páginas de Identity antes de que exista la sesión.")]
    public sealed record ValidarTokenCambioPasswordQuery(string? Token) : IQuery<bool>;

    public sealed class ValidarTokenCambioPasswordHandler(
        UserManager<Domain.Usuario.Usuario> userManager,
        SignInManager<Domain.Usuario.Usuario> signInManager,
        TokenCambioPassword tokenCambioPassword)
        : IRequestHandler<ValidarTokenCambioPasswordQuery, bool>
    {
        public async Task<bool> Handle(ValidarTokenCambioPasswordQuery request, CancellationToken cancellationToken)
        {
            string? userId = tokenCambioPassword.Leer(request.Token);
            var user = userId is null ? null : await userManager.FindByIdAsync(userId);

            return user is not null && await CambioPasswordObligatorio.PuedeCambiarAsync(userManager, signInManager, user);
        }
    }
}
