using IrregularVerbs.Application.Behaviours.Authorization;
using IrregularVerbs.Application.Behaviours.Transaction;
using IrregularVerbs.Application.Interfaces;
using IrregularVerbs.Shared;
using IrregularVerbs.Shared.Exceptions;
using MediatR;
using Microsoft.AspNetCore.Identity;
using UsuarioDominio = IrregularVerbs.Domain.Usuario.Usuario;

namespace IrregularVerbs.Application.AdministracionUsuarios.Commands
{
    /// <summary>
    /// Desactiva una cuenta (E01-HU13): deja de poder entrar y conserva todos sus datos. No renueva el sello de seguridad:
    /// <c>SignInManagerPlataforma</c> rechaza la cuenta inactiva, así que sus refresh tokens dejan de valer al instante y su
    /// cookie en la siguiente revalidación (1 minuto). El Administrador no puede desactivarse a sí mismo, pero sí a otro
    /// administrador, siempre que quede otra cuenta administradora activa (E01-HU13 RN5). Es idempotente. Se ejecuta serializable,
    /// como <c>ActualizarRolesUsuarioCommand</c>, para que una desactivación y una retirada del perfil simultáneas no dejen la
    /// plataforma sin administrador.
    /// </summary>
    [AuthorizeActions(Rol.Administrador)]
    [TransactionLevel(Level = TransactionLevel.Serializable)]
    public class DesactivarUsuarioCommand : IRequest<Unit>
    {
        public DesactivarUsuarioCommand(int idUsuario)
        {
            this.IdUsuario = idUsuario;
        }

        public int IdUsuario { get; private set; }
    }

    public class DesactivarUsuarioCommandHandler : IRequestHandler<DesactivarUsuarioCommand, Unit>
    {
        private readonly UserManager<UsuarioDominio> userManager;
        private readonly ICurrentUser currentUser;

        public DesactivarUsuarioCommandHandler(UserManager<UsuarioDominio> userManager, ICurrentUser currentUser)
        {
            this.userManager = userManager;
            this.currentUser = currentUser;
        }

        public async Task<Unit> Handle(DesactivarUsuarioCommand request, CancellationToken cancellationToken)
        {
            UsuarioDominio cuenta = await CuentaAdministrada.ObtenerAsync(this.userManager, request.IdUsuario);

            if (cuenta.Id == await this.currentUser.GetUserId(cancellationToken))
            {
                throw new ValidationException("UsuarioNoPuedeDesactivarseASiMismo", string.Empty, null);
            }

            // E01-HU13 RN5: una cuenta administradora activa solo se desactiva si queda otra; una inactiva o que no es administradora
            // no cambia el conjunto de administradores activos.
            if (cuenta.Activa && await this.userManager.IsInRoleAsync(cuenta, nameof(Rol.Administrador)))
            {
                await CuentaAdministrada.ComprobarQuedaAdministradorActivoAsync(this.userManager, cuenta);
            }

            cuenta.Desactivar();
            CuentaAdministrada.Comprobar(await this.userManager.UpdateAsync(cuenta));

            return Unit.Value;
        }
    }
}
