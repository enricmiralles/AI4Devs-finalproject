using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IrregularVerbs.Application.Behaviours.LogPerformance
{
    /// <summary>
    /// Specifies the class this attribute is applied to requires authorization.
    /// </summary>
    [AttributeUsage(AttributeTargets.Class, AllowMultiple = false, Inherited = true)]
    public class LogPerformanceExcludeAttribute : Attribute
    {
        public LogPerformanceExcludeAttribute() { }
    }
}
