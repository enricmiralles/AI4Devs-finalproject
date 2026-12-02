using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;

namespace IrregularVerbs.Application.Interfaces
{
    public interface IEmailClient
    {
        public Task SendEmailAsync(string email, string subject, string htmlMessage);
    }
}
