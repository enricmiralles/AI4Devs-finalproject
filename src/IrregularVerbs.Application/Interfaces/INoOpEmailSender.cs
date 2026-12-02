namespace IrregularVerbs.Application.Interfaces
{
    // Marca del IEmailSender que no envía nada (sin proveedor de correo real). Program.cs la usa para no arrancar si se
    // exige confirmar el email sin poder enviar el enlace.
    public interface INoOpEmailSender
    {
    }
}
