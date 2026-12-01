namespace IrregularVerbsWeb.Infrastructure;

/// <summary>
/// Identificadores de esquema de Swagger: el nombre completo del tipo y, en los genéricos, sus argumentos legibles
/// (<c>RespuestaApi&lt;MiCuentaDTO&gt;</c> → <c>IrregularVerbs.DTO.Respuestas.RespuestaApiOfMiCuentaDTO</c>).
/// </summary>
/// <remarks>
/// <c>Type.FullName</c> devuelve <c>null</c> en un genérico con argumentos abiertos (Swashbuckle lo rechaza como clave) y, en los
/// cerrados, un texto con el nombre del ensamblado de cada argumento.
/// </remarks>
public static class IdsEsquemaSwagger
{
    public static string De(Type tipo)
    {
        string nombre = (tipo.FullName ?? tipo.Name).Replace('+', '.');

        if (!tipo.IsGenericType)
        {
            return nombre;
        }

        string sinAridad = (tipo.Namespace is null ? tipo.Name : $"{tipo.Namespace}.{tipo.Name}").Split('`')[0];
        IEnumerable<string> argumentos = tipo.GetGenericArguments().Select(De).Select(n => n.Split('.')[^1]);

        return $"{sinAridad}Of{string.Join("And", argumentos)}";
    }
}
