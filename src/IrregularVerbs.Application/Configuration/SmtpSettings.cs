namespace IrregularVerbs.Application.Configuration
{
    /// <summary>
    /// Configuración del envío de correo por SMTP (sección <c>Smtp</c>), que se usa cuando <c>EmailProvider:Provider</c> es
    /// <c>SMTP</c>. <see cref="Usuario"/> y <see cref="Password"/> son valores sensibles: en <c>appsettings.json</c> llevan
    /// <c>&lt;UserSecret&gt;</c> y se definen en User Secrets o en variables de entorno (<c>Smtp__Usuario</c>, <c>Smtp__Password</c>).
    /// </summary>
    public class SmtpSettings
    {
        public const string Seccion = "Smtp";

        /// <summary>Servidor SMTP.</summary>
        public string Host { get; set; } = string.Empty;

        /// <summary>Puerto del servidor (587 con <c>StartTls</c>, 465 con <c>SslOnConnect</c>).</summary>
        public int Port { get; set; } = 587;

        /// <summary>
        /// Cifrado de la conexión: <c>StartTls</c> (por defecto), <c>SslOnConnect</c>, <c>StartTlsWhenAvailable</c>,
        /// <c>Auto</c> o <c>None</c> (sin cifrar; solo para servidores de prueba locales).
        /// </summary>
        public string Seguridad { get; set; } = "StartTls";

        /// <summary>Si el servidor exige usuario y contraseña. Con <c>false</c> se envía sin autenticarse (relay interno).</summary>
        public bool RequiereAutenticacion { get; set; } = true;

        /// <summary>Usuario de la cuenta SMTP (sensible).</summary>
        public string Usuario { get; set; } = string.Empty;

        /// <summary>Contraseña de la cuenta SMTP (sensible).</summary>
        public string Password { get; set; } = string.Empty;

        /// <summary>Dirección del remitente.</summary>
        public string EmailFrom { get; set; } = string.Empty;

        /// <summary>Nombre visible del remitente (opcional).</summary>
        public string? NombreFrom { get; set; }

        /// <summary>Tiempo máximo de cada operación con el servidor, en segundos.</summary>
        public int TimeoutSegundos { get; set; } = 30;
    }
}
