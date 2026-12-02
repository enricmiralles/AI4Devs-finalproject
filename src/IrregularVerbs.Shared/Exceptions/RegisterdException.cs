using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IrregularVerbs.Shared.Exceptions
{
    public class RegisterdException : Exception
    {

        /// <summary>
        /// Se usa para guardar el identificador del error que se ha registrado, 
        /// y es lo único que se informará al usuario para poder teer trazabilidad
        /// </summary>
        public string Id { get; set; }


        public RegisterdException(string id, Exception ex) : base("", ex)
        {
            this.Id = id;
        }


    }
}
