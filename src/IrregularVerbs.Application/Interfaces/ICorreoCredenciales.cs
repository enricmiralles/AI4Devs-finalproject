namespace IrregularVerbs.Application.Interfaces
{
    /// <summary>
    /// Correos con credenciales que envía el Administrador: la contraseña autogenerada de una cuenta nueva o restablecida.
    /// Solo están disponibles con un proveedor de correo real (EmailProvider:Provider); sin él, <see cref="Disponible"/> es
    /// false y la pantalla de usuarios no ofrece esas opciones.
    /// </summary>
    public interface ICorreoCredenciales
    {
        bool Disponible { get; }

        /// <summary>Avisa de que se ha creado la cuenta, con su contraseña inicial y la obligación de cambiarla al entrar.</summary>
        Task EnviarCuentaCreadaAsync(string email, string nombre, string password, CancellationToken cancellationToken);

        /// <summary>Avisa de que el Administrador ha restablecido la contraseña, con la nueva y la obligación de cambiarla al entrar.</summary>
        Task EnviarPasswordRestablecidaAsync(string email, string nombre, string password, CancellationToken cancellationToken);
    }
}
