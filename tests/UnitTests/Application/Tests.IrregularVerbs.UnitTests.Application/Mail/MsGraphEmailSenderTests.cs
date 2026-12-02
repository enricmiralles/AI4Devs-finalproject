using System.Net;
using System.Text;
using System.Text.Json;
using Microsoft.Extensions.Caching.Memory;
using Microsoft.Extensions.Logging.Abstractions;
using Microsoft.Extensions.Options;
using IrregularVerbs.Application.Configuration.Microsoft;
using IrregularVerbs.Infrastructure.Mail;

namespace Tests.IrregularVerbs.UnitTests.Application.Mail
{
    public class MsGraphEmailSenderTests
    {
        private const string UrlToken = "https://login.test/tenant-1/oauth2/v2.0/token";
        private const string UrlEnvio = "https://graph.microsoft.com/v1.0/users/remitente@test.es/sendMail";

        private static (MsGraphEmailSender Sender, ManejadorSimulado Manejador) Crear(
            Func<HttpRequestMessage, string, HttpResponseMessage>? respuesta = null)
        {
            var manejador = new ManejadorSimulado(respuesta ?? RespuestaCorrecta);
            var opciones = Options.Create(new MicrosoftApiOptionsSettings
            {
                MailSender = new MicrosoftMailSenderOptionsSettings
                {
                    Instance = "https://login.test/{0}",
                    TenantID = "tenant-1",
                    ClientId = "cliente-1",
                    ClientSecret = "secreto-1",
                    EmailFrom = "remitente@test.es",
                },
            });

            var sender = new MsGraphEmailSender(
                new HttpClient(manejador),
                new MemoryCache(new MemoryCacheOptions()),
                opciones,
                NullLogger<MsGraphEmailSender>.Instance);

            return (sender, manejador);
        }

        private static HttpResponseMessage RespuestaCorrecta(HttpRequestMessage peticion, string cuerpo)
        {
            if (peticion.RequestUri!.ToString() == UrlToken)
            {
                return Json(HttpStatusCode.OK, """{"access_token":"token-1","token_type":"Bearer","expires_in":3600}""");
            }

            return new HttpResponseMessage(HttpStatusCode.Accepted);
        }

        private static HttpResponseMessage Json(HttpStatusCode estado, string json)
            => new(estado) { Content = new StringContent(json, Encoding.UTF8, "application/json") };

        [Fact]
        public async Task SendEmailAsync_PideElTokenYEnviaElCorreo()
        {
            var (sender, manejador) = Crear();

            await sender.SendEmailAsync("destino@test.es", "Asunto", "<p>Hola</p>");

            Assert.Equal(2, manejador.Peticiones.Count);

            var peticionToken = manejador.Peticiones[0];
            Assert.Equal(HttpMethod.Post, peticionToken.Metodo);
            Assert.Equal(UrlToken, peticionToken.Url);
            var formulario = peticionToken.Cuerpo.Split('&')
                .Select(par => par.Split('=', 2))
                .ToDictionary(par => Uri.UnescapeDataString(par[0]), par => Uri.UnescapeDataString(par[1]));
            Assert.Equal("client_credentials", formulario["grant_type"]);
            Assert.Equal("cliente-1", formulario["client_id"]);
            Assert.Equal("secreto-1", formulario["client_secret"]);
            Assert.Equal("https://graph.microsoft.com/.default", formulario["scope"]);

            var peticionEnvio = manejador.Peticiones[1];
            Assert.Equal(HttpMethod.Post, peticionEnvio.Metodo);
            Assert.Equal(UrlEnvio, peticionEnvio.Url);
            Assert.Equal("Bearer token-1", peticionEnvio.Autorizacion);

            using var cuerpo = JsonDocument.Parse(peticionEnvio.Cuerpo);
            var mensaje = cuerpo.RootElement.GetProperty("message");
            Assert.Equal("Asunto", mensaje.GetProperty("subject").GetString());
            Assert.Equal("HTML", mensaje.GetProperty("body").GetProperty("contentType").GetString());
            Assert.Equal("<p>Hola</p>", mensaje.GetProperty("body").GetProperty("content").GetString());
            Assert.Equal(
                "destino@test.es",
                mensaje.GetProperty("toRecipients")[0].GetProperty("emailAddress").GetProperty("address").GetString());
            Assert.True(cuerpo.RootElement.GetProperty("saveToSentItems").GetBoolean());
        }

        [Fact]
        public async Task SendEmailAsync_DosEnviosSeguidos_PideElTokenUnaSolaVez()
        {
            var (sender, manejador) = Crear();

            await sender.SendEmailAsync("a@test.es", "Uno", "<p>1</p>");
            await sender.SendEmailAsync("b@test.es", "Dos", "<p>2</p>");

            Assert.Single(manejador.Peticiones, p => p.Url == UrlToken);
            Assert.Equal(2, manejador.Peticiones.Count(p => p.Url == UrlEnvio));
        }

        [Fact]
        public async Task SendEmailAsync_GraphResponde400_LanzaInvalidOperationException()
        {
            var (sender, _) = Crear((peticion, cuerpo) => peticion.RequestUri!.ToString() == UrlToken
                ? RespuestaCorrecta(peticion, cuerpo)
                : Json(HttpStatusCode.BadRequest, """{"error":"fallo"}"""));

            var ex = await Assert.ThrowsAsync<InvalidOperationException>(
                () => sender.SendEmailAsync("destino@test.es", "Asunto", "<p>Hola</p>"));

            Assert.Contains("Error al enviar el email desde Microsoft Graph", ex.Message);
            Assert.Contains("fallo", ex.Message);
        }

        [Fact]
        public async Task SendEmailAsync_NoSePuedeObtenerElToken_LanzaInvalidOperationExceptionYNoEnvia()
        {
            var (sender, manejador) = Crear((_, _) => Json(HttpStatusCode.Unauthorized, """{"error":"invalid_client"}"""));

            await Assert.ThrowsAsync<InvalidOperationException>(
                () => sender.SendEmailAsync("destino@test.es", "Asunto", "<p>Hola</p>"));

            Assert.DoesNotContain(manejador.Peticiones, p => p.Url == UrlEnvio);
        }

        [Theory]
        [InlineData("", "Asunto", "<p>Hola</p>")]
        [InlineData("destino@test.es", "", "<p>Hola</p>")]
        [InlineData("destino@test.es", "Asunto", "")]
        public async Task SendEmailAsync_FaltaUnDato_NoLlamaAGraph(string email, string asunto, string mensaje)
        {
            var (sender, manejador) = Crear();

            await sender.SendEmailAsync(email, asunto, mensaje);

            Assert.Empty(manejador.Peticiones);
        }

        private sealed record PeticionRegistrada(HttpMethod Metodo, string Url, string? Autorizacion, string Cuerpo);

        /// <summary><see cref="HttpMessageHandler"/> que no sale a la red: guarda las peticiones y responde con lo que se le indique.</summary>
        private sealed class ManejadorSimulado : HttpMessageHandler
        {
            private readonly Func<HttpRequestMessage, string, HttpResponseMessage> respuesta;

            public ManejadorSimulado(Func<HttpRequestMessage, string, HttpResponseMessage> respuesta)
            {
                this.respuesta = respuesta;
            }

            public List<PeticionRegistrada> Peticiones { get; } = new();

            protected override async Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
            {
                var cuerpo = request.Content is null ? "" : await request.Content.ReadAsStringAsync(cancellationToken);

                this.Peticiones.Add(new PeticionRegistrada(
                    request.Method,
                    request.RequestUri!.ToString(),
                    request.Headers.Authorization?.ToString(),
                    cuerpo));

                return this.respuesta(request, cuerpo);
            }
        }
    }
}
