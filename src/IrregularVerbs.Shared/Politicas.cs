namespace IrregularVerbs.Shared
{
    /// <summary>
    /// Nombres de las políticas de autorización basadas en claims que define cada proyecto. Las constantes se usan en
    /// <c>[AuthorizeActions(Politicas.X)]</c> (servidor), <c>[Authorize(Policy = Politicas.X)]</c> y
    /// <c>&lt;AuthorizeView Policy="..."&gt;</c> (cliente). La definición de cada política está en
    /// <c>IrregularVerbsWeb.Client.Autorizacion.PoliticasPlataforma</c>.
    /// <para>
    /// La política de un rol no se declara aquí: se llama como el rol (<c>nameof(Rol.X)</c>) y se genera sola. Un nombre
    /// de esta clase no puede coincidir con el de un rol (lo comprueba un test de integración).
    /// </para>
    /// </summary>
    public static class Politicas
    {
        // Ejemplo (política que exige que la persona tenga el claim "departamento", con cualquier valor):
        //
        //   public const string TieneDepartamento = nameof(TieneDepartamento);
        //
        // y su definición en PoliticasPlataforma.AddPoliticasPlataforma:
        //
        //   options.AddPolicy(Politicas.TieneDepartamento, p => p.RequireClaim("departamento"));
    }
}
