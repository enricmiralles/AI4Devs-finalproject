
namespace IrregularVerbs.Application.Configuration.Microsoft
{
    public class MicrosoftApiOptionsSettings : IMicrosoftApiOptionsSettings
    {
        

        public MicrosoftMailSenderOptionsSettings MailSender { get; set; } = new();
    }
}