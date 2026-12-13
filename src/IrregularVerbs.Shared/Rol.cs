using System;
using System.Collections.Generic;

namespace IrregularVerbs.Shared
{
    /// <summary>
    /// Catálogo de roles de la plataforma, declarado en un único sitio. El nombre del rol de Identity es el nombre del
    /// valor (<c>rol.ToString()</c> / <c>nameof(Rol.X)</c>) y cada valor tiene su política de autorización, que se genera
    /// sola (<c>AddPoliticasPlataforma</c>).
    /// <para>
    /// Para añadir un rol: un valor nuevo aquí y las claves <c>Rol&lt;Nombre&gt;</c> en <c>Textos.resx</c>,
    /// <c>Textos.ca.resx</c> y <c>Textos.Designer.cs</c>. El seed de roles, la gestión de roles y el listado de usuarios
    /// lo recogen de <see cref="RolesPlataforma.Todos"/>. <see cref="Administrador"/> es obligatorio: dependen de él el
    /// administrador inicial y la regla de no retirarse el propio rol.
    /// </para>
    /// </summary>
    public enum Rol
    {
        Administrador,
        Profesor,
    }

    /// <summary>Nombres de los roles del catálogo <see cref="Rol"/>.</summary>
    public static class RolesPlataforma
    {
        /// <summary>Nombres de todos los roles, en orden de declaración.</summary>
        public static readonly IReadOnlyList<string> Todos = Array.AsReadOnly(Enum.GetNames(typeof(Rol)));
    }
}
