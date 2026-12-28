namespace IrregularVerbs.Application.Configuration
{
    /// <summary>Sección <c>Plataforma</c>.</summary>
    public class PlataformaSettings
    {
        public const string Seccion = "Plataforma";

        /// <summary>Zona horaria (identificador IANA) con la que se decide qué día es «hoy».</summary>
        public string ZonaHoraria { get; set; } = "Europe/Madrid";
    }
}
