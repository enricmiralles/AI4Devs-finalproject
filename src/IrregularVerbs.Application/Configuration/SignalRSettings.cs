using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IrregularVerbs.Application.Configuration
{
    /// <summary>
    /// Configuración de SignalR (sección <c>SignalR</c>). Lo usa la sincronización de la caché de los clientes WebAssembly (ADR-T-0002)
    /// y se conserva para otras comunicaciones en tiempo real. Desactivado, solo se avisa a los circuitos de Server.
    /// </summary>
    public class SignalRSettings
    {
        public bool Enabled { get; set; }
    }
}
