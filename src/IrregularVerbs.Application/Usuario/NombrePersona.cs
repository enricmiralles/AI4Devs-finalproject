namespace IrregularVerbs.Application.Usuario
{
    /// <summary>
    /// Cómo se muestra a una persona: su nombre completo o, si está vacío (caso habitual: las cuentas se crean con
    /// <c>Nombre = ""</c>), su email.
    /// </summary>
    public static class NombrePersona
    {
        public static string Mostrar(string? nombre, string? apellidos, string? email)
        {
            string completo = $"{nombre} {apellidos}".Trim();

            return completo.Length > 0 ? completo : (email ?? string.Empty);
        }
    }
}
