using System;
using System.Collections.Generic;
using System.Text;

namespace IrregularVerbs.DTO.MensajeLog
{
    public class MensajeLogDTO
    {


        public IrregularVerbs.Shared.TipoAviso Tipo { get; set; }
        public string Mensaje { get; set; }

        public string Identificador { get; set; }

        public string Usuario { get; set; }

        public MensajeLogDTO()
        {

        }

        public MensajeLogDTO(IrregularVerbs.Shared.TipoAviso tipo, string mensaje)
        {

            Usuario = "";
            Tipo = tipo;
            Mensaje = mensaje;

        }

        public MensajeLogDTO(IrregularVerbs.Shared.TipoAviso tipo, string mensaje, string identificador, string usuario)
        {

            Usuario = usuario;
            Tipo = tipo;
            Mensaje = mensaje;
            this.Identificador = identificador;

        }

    }
}
