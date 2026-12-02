using MailKit;
using MailKit.Net.Smtp;
using MailKit.Security;
using Microsoft.Extensions.Logging.Abstractions;
using Microsoft.Extensions.Options;
using MimeKit;
using IrregularVerbs.Application.Configuration;
using IrregularVerbs.Infrastructure.Mail;

namespace Tests.IrregularVerbs.UnitTests.Application.Mail
{
    public class SmtpEmailSenderTests
    {
        private static (SmtpEmailSender Sender, ISmtpClient Cliente) Crear(Action<SmtpSettings>? configurar = null)
        {
            var settings = new SmtpSettings
            {
                Host = "smtp.test.es",
                Port = 587,
                Seguridad = "StartTls",
                RequiereAutenticacion = true,
                Usuario = "usuario-1",
                Password = "secreto-1",
                EmailFrom = "remitente@test.es",
                NombreFrom = "IrregularVerbs",
            };
            configurar?.Invoke(settings);

            var cliente = Substitute.For<ISmtpClient>();
            var sender = new SmtpEmailSenderDePrueba(cliente, Options.Create(settings));
            return (sender, cliente);
        }

        [Fact]
        public async Task SendEmailAsync_ConectaSeAutenticaYEnviaElCorreo()
        {
            var (sender, cliente) = Crear();
            MimeMessage? enviado = null;
            _ = cliente.SendAsync(Arg.Do<ISendRequest>(r => enviado = r.Message), Arg.Any<CancellationToken>());

            await sender.SendEmailAsync("destino@test.es", "Asunto", "<p>Hola</p>");

            await cliente.Received(1).ConnectAsync("smtp.test.es", 587, SecureSocketOptions.StartTls, Arg.Any<CancellationToken>());
            await cliente.Received(1).AuthenticateAsync("usuario-1", "secreto-1", Arg.Any<CancellationToken>());
            await cliente.Received(1).DisconnectAsync(true, Arg.Any<CancellationToken>());

            Assert.NotNull(enviado);
            var remitente = Assert.IsType<MailboxAddress>(Assert.Single(enviado!.From));
            Assert.Equal("remitente@test.es", remitente.Address);
            Assert.Equal("IrregularVerbs", remitente.Name);
            Assert.Equal("destino@test.es", Assert.IsType<MailboxAddress>(Assert.Single(enviado.To)).Address);
            Assert.Equal("Asunto", enviado.Subject);
            Assert.Equal("<p>Hola</p>", enviado.HtmlBody);
        }

        [Fact]
        public async Task SendEmailAsync_SinAutenticacion_NoSeAutentica()
        {
            var (sender, cliente) = Crear(s => s.RequiereAutenticacion = false);

            await sender.SendEmailAsync("destino@test.es", "Asunto", "<p>Hola</p>");

            await cliente.DidNotReceiveWithAnyArgs().AuthenticateAsync(default(string)!, default(string)!, TestContext.Current.CancellationToken);
            await cliente.ReceivedWithAnyArgs(1).SendAsync(default(ISendRequest)!, TestContext.Current.CancellationToken);
        }

        [Fact]
        public async Task SendEmailAsync_UsaLaSeguridadConfigurada()
        {
            var (sender, cliente) = Crear(s => { s.Port = 465; s.Seguridad = "sslonconnect"; });

            await sender.SendEmailAsync("destino@test.es", "Asunto", "<p>Hola</p>");

            await cliente.Received(1).ConnectAsync("smtp.test.es", 465, SecureSocketOptions.SslOnConnect, Arg.Any<CancellationToken>());
        }

        [Theory]
        [InlineData("", "Asunto", "<p>Hola</p>")]
        [InlineData("destino@test.es", "", "<p>Hola</p>")]
        [InlineData("destino@test.es", "Asunto", "")]
        public async Task SendEmailAsync_SinDatos_NoConecta(string email, string asunto, string cuerpo)
        {
            var (sender, cliente) = Crear();

            await sender.SendEmailAsync(email, asunto, cuerpo);

            Assert.Empty(cliente.ReceivedCalls());
        }

        [Fact]
        public async Task SendEmailAsync_ErrorDelServidor_PropagaLaExcepcion()
        {
            var (sender, cliente) = Crear();
            cliente.AuthenticateAsync(Arg.Any<string>(), Arg.Any<string>(), Arg.Any<CancellationToken>())
                .Returns(Task.FromException(new AuthenticationException("credenciales")));

            await Assert.ThrowsAsync<AuthenticationException>(() => sender.SendEmailAsync("destino@test.es", "Asunto", "<p>Hola</p>"));
            await cliente.DidNotReceiveWithAnyArgs().SendAsync(default(ISendRequest)!, TestContext.Current.CancellationToken);
        }

        [Theory]
        [InlineData("StartTls", SecureSocketOptions.StartTls)]
        [InlineData("none", SecureSocketOptions.None)]
        [InlineData(null, SecureSocketOptions.StartTls)]
        public void OpcionSeguridad_ValorValido_DevuelveLaOpcion(string? valor, SecureSocketOptions esperada)
        {
            Assert.Equal(esperada, SmtpEmailSender.OpcionSeguridad(valor));
        }

        [Theory]
        [InlineData("Tls13")]
        [InlineData("99")]
        public void OpcionSeguridad_ValorNoValido_Lanza(string valor)
        {
            Assert.Throws<InvalidOperationException>(() => SmtpEmailSender.OpcionSeguridad(valor));
        }

        private sealed class SmtpEmailSenderDePrueba(ISmtpClient cliente, IOptions<SmtpSettings> options)
            : SmtpEmailSender(options, NullLogger<SmtpEmailSender>.Instance)
        {
            protected override ISmtpClient CrearCliente() => cliente;
        }
    }
}
