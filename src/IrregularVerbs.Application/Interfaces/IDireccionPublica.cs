namespace IrregularVerbs.Application.Interfaces
{
    /// <summary>
    /// Dirección pública de la aplicación (la que usa el navegador), con la que se construyen los enlaces de los correos. No es la
    /// del host de la petición, que un tercero puede falsear. La implementa el host con <c>Server:BaseURL</c>.
    /// </summary>
    public interface IDireccionPublica
    {
        /// <summary>Dirección base absoluta, sin barra final (p. ej. <c>https://localhost:7087</c>).</summary>
        string Base { get; }
    }
}
