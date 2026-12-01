using Microsoft.AspNetCore.Authorization;
using IrregularVerbs.Shared;

namespace IrregularVerbsWeb.Client.Autorizacion
{
    /// <summary>
    /// Único sitio donde se definen las políticas de autorización: lo usan los <c>Program.cs</c> del host (servidor y
    /// prerender) y del cliente (WebAssembly), así que una política se comporta igual en los dos.
    /// </summary>
    public static class PoliticasPlataforma
    {
        public static AuthorizationOptions AddPoliticasPlataforma(this AuthorizationOptions options)
        {
            // Una política por cada rol del catálogo, con el nombre del rol.
            foreach (Rol rol in Enum.GetValues<Rol>())
            {
                string nombre = rol.ToString();

                options.AddPolicy(nombre, policy => policy.RequireRole(nombre));
            }

            // ---- Políticas de claims del proyecto (nombres en IrregularVerbs.Shared.Politicas) ----
            // RequireClaim(tipo) exige el claim con cualquier valor; RequireClaim(tipo, valores) con alguno de esos
            // valores; un OR o una combinación se expresa con RequireAssertion.
            //
            // options.AddPolicy(Politicas.TieneDepartamento, p => p.RequireClaim("departamento"));

            return options;
        }
    }
}
