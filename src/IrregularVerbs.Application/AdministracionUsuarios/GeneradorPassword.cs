using System.Security.Cryptography;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Options;

namespace IrregularVerbs.Application.AdministracionUsuarios
{
    /// <summary>
    /// Genera las contraseñas que el Administrador envía por correo (alta y restablecimiento). Son aleatorias (generador
    /// criptográfico) y cumplen siempre las reglas de contraseña de Identity y las de los formularios: al menos
    /// <see cref="LongitudMinima"/> caracteres, con mayúsculas, minúsculas, dígitos y símbolos, sin caracteres que se confundan
    /// al leerlos (0/O, 1/l/I).
    /// </summary>
    public sealed class GeneradorPassword(IOptions<IdentityOptions> identityOptions)
    {
        public const int LongitudMinima = 12;

        private const string Mayusculas = "ABCDEFGHJKLMNPQRSTUVWXYZ";
        private const string Minusculas = "abcdefghijkmnopqrstuvwxyz";
        private const string Digitos = "23456789";
        private const string Simbolos = "!@#$%*?-_+=";

        public string Generar()
        {
            PasswordOptions reglas = identityOptions.Value.Password;
            int longitud = Math.Max(LongitudMinima, reglas.RequiredLength);
            string todos = Mayusculas + Minusculas + Digitos + Simbolos;

            // Uno de cada tipo (aunque las reglas no lo exijan) y el resto de cualquiera; después se baraja.
            var caracteres = new List<char>
            {
                Elegir(Mayusculas),
                Elegir(Minusculas),
                Elegir(Digitos),
                Elegir(Simbolos),
            };

            while (caracteres.Count < longitud || caracteres.Distinct().Count() < reglas.RequiredUniqueChars)
            {
                caracteres.Add(Elegir(todos));
            }

            for (int i = caracteres.Count - 1; i > 0; i--)
            {
                int j = RandomNumberGenerator.GetInt32(i + 1);
                (caracteres[i], caracteres[j]) = (caracteres[j], caracteres[i]);
            }

            return new string(caracteres.ToArray());
        }

        private static char Elegir(string juego) => juego[RandomNumberGenerator.GetInt32(juego.Length)];
    }
}
