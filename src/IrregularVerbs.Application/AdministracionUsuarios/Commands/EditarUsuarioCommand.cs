using System.ComponentModel.DataAnnotations;
using IrregularVerbs.Application.Behaviours.Authorization;
using IrregularVerbs.DTO.Usuarios;
using IrregularVerbs.Shared;
using MediatR;
using Microsoft.AspNetCore.Identity;
using UsuarioDominio = IrregularVerbs.Domain.Usuario.Usuario;
using ValidationException = IrregularVerbs.Shared.Exceptions.ValidationException;

namespace IrregularVerbs.Application.AdministracionUsuarios.Commands
{
    /// <summary>
    /// El Administrador modifica los datos personales de una cuenta: nombre, apellidos y teléfono. El email, la contraseña,
    /// el bloqueo y los roles tienen sus propias operaciones.
    /// </summary>
    [AuthorizeActions(Rol.Administrador)]
    public class EditarUsuarioCommand : IRequest<Unit>
    {
        public EditarUsuarioCommand(int idUsuario, EditarUsuarioRequest datos)
        {
            this.IdUsuario = idUsuario;
            this.Datos = datos;
        }

        public int IdUsuario { get; private set; }

        public EditarUsuarioRequest Datos { get; private set; }
    }

    public class EditarUsuarioCommandHandler : IRequestHandler<EditarUsuarioCommand, Unit>
    {
        private const int LongitudMaximaNombre = 200;
        private const int LongitudMaximaApellidos = 500;

        private readonly UserManager<UsuarioDominio> userManager;

        public EditarUsuarioCommandHandler(UserManager<UsuarioDominio> userManager)
        {
            this.userManager = userManager;
        }

        public async Task<Unit> Handle(EditarUsuarioCommand request, CancellationToken cancellationToken)
        {
            EditarUsuarioRequest datos = request.Datos;
            string nombre = (datos.Nombre ?? string.Empty).Trim();
            string? apellidos = string.IsNullOrWhiteSpace(datos.Apellidos) ? null : datos.Apellidos.Trim();
            string? telefono = string.IsNullOrWhiteSpace(datos.Telefono) ? null : datos.Telefono.Trim();

            // Las mismas reglas que los atributos del DTO: la API se puede llamar sin el formulario.
            if (nombre.Length > LongitudMaximaNombre || apellidos?.Length > LongitudMaximaApellidos)
            {
                throw new ValidationException("UsuarioDatosLongitud", string.Empty, null);
            }

            if (telefono is not null && !new PhoneAttribute().IsValid(telefono))
            {
                throw new ValidationException("UsuarioTelefonoInvalido", string.Empty, null);
            }

            UsuarioDominio cuenta = await CuentaAdministrada.ObtenerAsync(this.userManager, request.IdUsuario);

            cuenta.ActualizarDatos(nombre, apellidos);
            cuenta.PhoneNumber = telefono;

            CuentaAdministrada.Comprobar(await this.userManager.UpdateAsync(cuenta));

            return Unit.Value;
        }
    }
}
