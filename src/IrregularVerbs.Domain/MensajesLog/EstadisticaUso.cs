using IrregularVerbs.Domain.Common.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IrregularVerbs.Domain.MensajesLog
{
    public class EstadisticaUso : IAggregateRoot<long>
    {

        public DateTime Fecha { get; private set; }

        public string Path { get; private set; }

        public string? Usuario { get; private set; }

        public long Id { get; private set; }


        public EstadisticaUso(DateTime fecha, string path, string? usuario)
        {
            Fecha = fecha;
            Path = path;
            Usuario = usuario;
        }

        public EstadisticaUso()
        {
            
        }

    }
}
