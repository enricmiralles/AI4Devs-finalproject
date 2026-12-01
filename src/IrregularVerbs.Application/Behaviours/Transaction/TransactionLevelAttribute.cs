using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IrregularVerbs.Application.Behaviours.Transaction
{


    public enum TransactionLevel
    {
        
        None,
        Default,
        ReadUncommitted, 
        ReadCommitted, 
        RepeatableRead ,
        Serializable ,
        Snapshot 

    }


    /// <summary>
    /// Specifies the class this attribute is applied to requires authorization.
    /// </summary>
    [AttributeUsage(AttributeTargets.Class | AttributeTargets.Method, AllowMultiple = true, Inherited = true)]
    public class TransactionLevelAttribute : Attribute
    {

        public TransactionLevelAttribute() { }

        public TransactionLevel Level { get; set; }



    }
        
}
