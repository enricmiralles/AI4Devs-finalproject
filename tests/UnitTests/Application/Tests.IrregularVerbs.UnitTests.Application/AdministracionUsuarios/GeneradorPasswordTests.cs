using IrregularVerbs.Application.AdministracionUsuarios;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Options;

namespace Tests.IrregularVerbs.UnitTests.Application.AdministracionUsuarios
{
    public class GeneradorPasswordTests
    {
        private static GeneradorPassword Generador(int longitudRequerida = 4, int caracteresDistintos = 1) => new(Options.Create(new IdentityOptions
        {
            Password = { RequiredLength = longitudRequerida, RequiredUniqueChars = caracteresDistintos },
        }));

        [Fact]
        public void Genera_al_menos_la_longitud_minima_con_mayusculas_minusculas_digitos_y_simbolos()
        {
            for (int i = 0; i < 200; i++)
            {
                string password = Generador().Generar();

                Assert.True(password.Length >= GeneradorPassword.LongitudMinima);
                Assert.Contains(password, char.IsUpper);
                Assert.Contains(password, char.IsLower);
                Assert.Contains(password, char.IsDigit);
                Assert.Contains(password, c => !char.IsLetterOrDigit(c));
            }
        }

        [Fact]
        public void Respeta_las_reglas_de_Identity_si_piden_mas()
        {
            string password = Generador(longitudRequerida: 20, caracteresDistintos: 15).Generar();

            Assert.True(password.Length >= 20);
            Assert.True(password.Distinct().Count() >= 15);
        }

        [Fact]
        public void No_usa_caracteres_que_se_confunden_al_leerlos()
        {
            for (int i = 0; i < 200; i++)
            {
                Assert.DoesNotContain(Generador().Generar(), c => "0O1lI".Contains(c));
            }
        }

        [Fact]
        public void Cada_contrasena_es_distinta()
        {
            var generadas = Enumerable.Range(0, 100).Select(_ => Generador().Generar()).ToHashSet();

            Assert.Equal(100, generadas.Count);
        }
    }
}
