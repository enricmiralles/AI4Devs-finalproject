using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IrregularVerbs.Domain.Common.Entities
{

    // 




    /// <summary>
    /// Entidad donde no sabemos que nombre tendrá la clave, por lo que se gestionará de forma manual. 
    /// Esta interfaz sirve solo de marcado para diferenciar Entidades, Agregados, Calve Valor...
    /// </summary>
    /// <typeparam name="TKey">Tipo de datos de la clave princpal</typeparam>
    public interface IEntityClaveManual<TKey>
    {
    }
}
