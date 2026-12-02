using IrregularVerbs.Application.Interfaces;
using System;
using System.Collections.Generic;
using System.Text;

namespace IrregularVerbs.Infrastructure.Mail
{
    public class NoEmailSender : IEmailClient
    {
        public Task SendEmailAsync(string email, string subject, string htmlMessage)
        {
            return Task.CompletedTask;
        }
    }
}
