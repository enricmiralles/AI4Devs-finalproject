using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static IrregularVerbs.Application.Configuration.Microsoft.IMicrosoftApiOptionsSettings;
namespace IrregularVerbs.Application.Configuration.Microsoft
{
    public interface IMicrosoftApiOptionsSettings
    {
  

        public MicrosoftMailSenderOptionsSettings MailSender { get; set; }
    }

    

    public sealed class MicrosoftMailSenderOptionsSettings
    {
        public string Instance { get; set; }

        public string TenantID { get; set; }

        public string ClientId { get; set; }

        public string ClientSecret { get; set; }

        public string EmailFrom { get; set; }
    }

   
}

