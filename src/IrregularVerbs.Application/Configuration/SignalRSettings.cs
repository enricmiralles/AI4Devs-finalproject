using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IrregularVerbs.Application.Configuration
{
    /// <summary>
    /// Configuración de SignalR (sección <c>SignalR</c>). Se mantiene para proyectos que requieran comunicación en tiempo real (SignalR); inicialmente no se usa.
    /// </summary>
    public class SignalRSettings
    {
        public bool Enabled { get; set; }
    }
}
