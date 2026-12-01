using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IrregularVerbs.Shared.Exceptions
{
    /// <summary>
    /// Excepcion usada para mandar respuestas de validación incorrecto, o de incumplimiento de alguna regla de negocio.
    /// </summary>
    public class ValidationException : Exception
    {

        /// <summary>
        /// Este código debe coresponderse con la entrada de traducccion de recursos que se notificará.
        /// </summary>
        public string Codigo { get; set; }

        /// <summary>
        /// Mensaje alternativo que se notificará al usuario. Preferiblemente dejar este en blanco y en su lugar mandar un código que puede ser multidioma.
        /// </summary>
        public string Mensaje { get; set; }

        public ValidationException(string codigo, string Mensaje, Exception ex) : base(Mensaje, ex)
        {
            this.Codigo = codigo ?? string.Empty;
            this.Mensaje = Mensaje ?? string.Empty;

        }


    }
}
