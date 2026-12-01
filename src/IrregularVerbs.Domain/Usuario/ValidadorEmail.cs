using System.ComponentModel.DataAnnotations;

namespace IrregularVerbs.Domain.Usuario
{
    /// <summary>
    /// Validez de un email: no vacío, de hasta <see cref="LongitudMaxima"/> caracteres (igual que <c>NormalizedEmail</c> de
    /// Identity) y con formato de email.
    /// </summary>
    public static class ValidadorEmail
    {
        public const int LongitudMaxima = 256;

        public static bool EsValido(string? email)
        {
            string recortado = (email ?? string.Empty).Trim();

            return recortado.Length > 0
                && recortado.Length <= LongitudMaxima
                && new EmailAddressAttribute().IsValid(recortado);
        }
    }
}
