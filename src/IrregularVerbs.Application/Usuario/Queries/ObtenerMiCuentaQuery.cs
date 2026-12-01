using IrregularVerbs.Application.Behaviours.Authorization;
using IrregularVerbs.Application.Behaviours.Transaction;
using IrregularVerbs.Application.Interfaces;
using IrregularVerbs.DTO.Usuarios;
using IrregularVerbs.Shared.Exceptions;
using MediatR;
using Microsoft.AspNetCore.Identity;
using UsuarioDominio = IrregularVerbs.Domain.Usuario.Usuario;

namespace IrregularVerbs.Application.Usuario.Queries
{
    /// <summary>
    /// Datos básicos de la cuenta con sesión iniciada (email, nombre y roles). Abierta a cualquier persona con sesión, sin rol;
    /// una aplicación (token de <c>client_credentials</c>) no tiene cuenta (<c>[RequiereUsuario]</c>).
    /// </summary>
    [RequiereUsuario]
    [TransactionLevel(Level = TransactionLevel.None)]
    public class ObtenerMiCuentaQuery : IRequest<MiCuentaDTO>
    {
    }

    public class ObtenerMiCuentaQueryHandler : IRequestHandler<ObtenerMiCuentaQuery, MiCuentaDTO>
    {
        private readonly UserManager<UsuarioDominio> userManager;
        private readonly ICurrentUser currentUser;

        public ObtenerMiCuentaQueryHandler(UserManager<UsuarioDominio> userManager, ICurrentUser currentUser)
        {
            this.userManager = userManager;
            this.currentUser = currentUser;
        }

        public async Task<MiCuentaDTO> Handle(ObtenerMiCuentaQuery request, CancellationToken cancellationToken)
        {
            int idUsuario = await this.currentUser.GetUserId(cancellationToken);

            UsuarioDominio cuenta = await this.userManager.FindByIdAsync(idUsuario.ToString())
                ?? throw new ValidationException("UsuarioNoEncontrado", string.Empty, null);

            IList<string> roles = await this.userManager.GetRolesAsync(cuenta);

            return new MiCuentaDTO
            {
                Email = cuenta.Email ?? string.Empty,
                Nombre = NombrePersona.Mostrar(cuenta.Nombre, cuenta.Apellidos, cuenta.Email),
                Roles = roles.OrderBy(r => r, StringComparer.Ordinal).ToList(),
            };
        }
    }
}
