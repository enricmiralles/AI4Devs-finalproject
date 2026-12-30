using System.Collections.Generic;
using IrregularVerbs.DTO.Verbos;

namespace IrregularVerbs.DTO.Rondas
{
    /// <summary>Resultado de guardar o borrar una ronda.</summary>
    public class ResultadoRondaDTO
    {
        /// <summary>Falso si no se ha hecho nada porque falta confirmar lo que se pierde.</summary>
        public bool Realizado { get; set; }

        /// <summary>Lo que se pierde; solo si no se ha hecho.</summary>
        public AvisoRondaDTO? Aviso { get; set; }
    }

    /// <summary>Lo que se pierde al guardar o borrar una ronda. Los recuentos son de lo que se va a borrar.</summary>
    public class AvisoRondaDTO
    {
        /// <summary>Verbos desactivados que se quitarán de la ronda.</summary>
        public List<VerboDTO> VerbosQuitados { get; set; } = new();

        public bool QuedaSinVerbos { get; set; }

        public int Practicas { get; set; }

        public int Pruebas { get; set; }

        public int AlumnosConPruebas { get; set; }
    }
}
