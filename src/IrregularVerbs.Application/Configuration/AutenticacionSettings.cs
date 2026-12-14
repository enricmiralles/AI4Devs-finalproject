namespace IrregularVerbs.Application.Configuration
{
    /// <summary>
    /// Sección <c>Autenticacion</c> de la configuración. Solo la usa la autenticación (épica E1): el resto de la
    /// aplicación trabaja con las cuentas sin preocuparse de si su email está confirmado.
    /// </summary>
    public class AutenticacionSettings
    {
        public const string Seccion = "Autenticacion";

        /// <summary>
        /// Confirmación del correo de las cuentas (E01-HU17): si se exige y cuánto dura el enlace de confirmación.
        /// </summary>
        public ConfirmarEmailSettings ConfirmarEmail { get; set; } = new();

        /// <summary>
        /// Si es false, no hay usuarios locales (usuario y contraseña): solo se entra con proveedores externos. Desaparecen
        /// el formulario de usuario y contraseña, el registro local, la recuperación de contraseña y la verificación en dos
        /// pasos. Exige al menos un proveedor externo configurado: si no lo hay, la aplicación no arranca.
        /// </summary>
        public bool LocalUsers { get; set; } = true;

        /// <summary>
        /// Si es false, nadie puede darse de alta por sí mismo (ni con usuario y contraseña ni con un proveedor externo): las
        /// cuentas las crea el Administrador. Las páginas y los commands de registro responden con error.
        /// </summary>
        public bool UserRegistration { get; set; } = false;

        /// <summary>Exigir la confirmación del email solo tiene efecto con usuarios locales.</summary>
        public bool ExigeConfirmarEmail => this.LocalUsers && this.ConfirmarEmail.RequiereConfirmarEmail;

        /// <summary>Registro con usuario y contraseña: requiere usuarios locales y registro abierto.</summary>
        public bool PermiteRegistroLocal => this.LocalUsers && this.UserRegistration;

        public BloqueoSettings Bloqueo { get; set; } = new();

        public RecuperacionPasswordSettings RecuperacionPassword { get; set; } = new();
    }

    /// <summary>Confirmación del correo (<c>Autenticacion:ConfirmarEmail</c>, E01-HU17).</summary>
    public class ConfirmarEmailSettings
    {
        /// <summary>
        /// Si es true, una cuenta cuyo correo no está confirmado no puede iniciar sesión hasta confirmarlo con el enlace que
        /// recibe por correo. Exige un proveedor de correo real: si no lo hay, la aplicación no arranca. Si es false, el
        /// registro no envía ningún correo e inicia la sesión directamente.
        /// </summary>
        public bool RequiereConfirmarEmail { get; set; } = true;

        /// <summary>
        /// Minutos que vale el enlace de confirmación enviado por correo (E01-HU17 R4) y que hay que esperar para pedir otro
        /// (R3). Debe ser mayor que cero.
        /// </summary>
        public int MinutosEnlace { get; set; } = 30;
    }

    /// <summary>Enlace para recuperar la contraseña olvidada (E01-HU04).</summary>
    public class RecuperacionPasswordSettings
    {
        /// <summary>Minutos que vale el enlace enviado por correo (R5). Debe ser mayor que cero.</summary>
        public int MinutosEnlace { get; set; } = 30;
    }

    /// <summary>Bloqueo temporal de la cuenta por intentos fallidos de contraseña o de código de verificación.</summary>
    public class BloqueoSettings
    {
        /// <summary>Intentos fallidos seguidos que bloquean la cuenta.</summary>
        public int IntentosMaximos { get; set; } = 5;

        /// <summary>Minutos que la cuenta permanece bloqueada.</summary>
        public int MinutosBloqueo { get; set; } = 15;
    }
}
