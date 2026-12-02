using System.Net.Http.Headers;
using System.Net.Http.Json;
using Microsoft.Extensions.Caching.Memory;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using IrregularVerbs.Application.Configuration.Microsoft;
using IrregularVerbs.Application.Interfaces;
using IrregularVerbs.DTO.MSGraph;

namespace IrregularVerbs.Infrastructure.Mail
{
    /// <summary>
    /// Envía correo con Microsoft Graph (<c>sendMail</c>) usando el flujo <c>client_credentials</c> de la aplicación registrada en
    /// <c>Microsoft:MailSender</c>. El token se guarda en caché hasta poco antes de que caduque.
    /// </summary>
    public class MsGraphEmailSender : IEmailClient
    {
        private const string TokenCacheKey = "MsGraphAccessToken_MailSend";
        private const string ScopeGraph = "https://graph.microsoft.com/.default";
        private const string ErrorEnvio = "Error al enviar el email desde Microsoft Graph";

        private readonly HttpClient httpClient;
        private readonly IMemoryCache memoryCache;
        private readonly MicrosoftMailSenderOptionsSettings options;
        private readonly ILogger<MsGraphEmailSender> logger;

        public MsGraphEmailSender(
            HttpClient httpClient,
            IMemoryCache memoryCache,
            IOptions<MicrosoftApiOptionsSettings> options,
            ILogger<MsGraphEmailSender> logger)
        {
            this.httpClient = httpClient;
            this.memoryCache = memoryCache;
            this.options = options.Value.MailSender;
            this.logger = logger;
        }

        public async Task SendEmailAsync(string email, string subject, string htmlMessage)
        {
            // Validaciones
            if (string.IsNullOrEmpty(subject))
                return;

            if (string.IsNullOrEmpty(htmlMessage))
                return;

            if (string.IsNullOrEmpty(email))
                return;

            var requestUri = $"https://graph.microsoft.com/v1.0/users/{this.options.EmailFrom}/sendMail";

            var mailPayload = new
            {
                message = new
                {
                    subject = subject,
                    body = new
                    {
                        contentType = "HTML",
                        content = htmlMessage,
                    },
                    toRecipients = new[]
                    {
                        new
                        {
                            emailAddress = new { address = email },
                        },
                    },
                },
                saveToSentItems = true,
            };

            var token = await this.ObtenerTokenAsync();

            using var request = new HttpRequestMessage(HttpMethod.Post, requestUri)
            {
                Content = JsonContent.Create(mailPayload),
            };
            request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", token);

            using var response = await this.httpClient.SendAsync(request);
            if (!response.IsSuccessStatusCode)
            {
                var errorContent = await response.Content.ReadAsStringAsync();
                this.logger.LogError("{Mensaje}. Código: {Codigo}, Detalles: {Detalles}", ErrorEnvio, response.StatusCode, errorContent);
                throw new InvalidOperationException($"{ErrorEnvio}: {errorContent}");
            }
        }

        private async Task<string> ObtenerTokenAsync()
        {
            if (this.memoryCache.TryGetValue(TokenCacheKey, out string? tokenEnCache) && !string.IsNullOrEmpty(tokenEnCache))
            {
                this.logger.LogDebug("Token de acceso de aplicación obtenido desde la caché.");
                return tokenEnCache;
            }

            this.logger.LogInformation("Obteniendo token de acceso de aplicación para Microsoft Graph...");

            var tokenEndpoint = string.Format(this.options.Instance, $"{this.options.TenantID}/oauth2/v2.0/token");

            var postData = new Dictionary<string, string>
            {
                ["client_id"] = this.options.ClientId,
                ["scope"] = ScopeGraph,
                ["client_secret"] = this.options.ClientSecret,
                ["grant_type"] = "client_credentials",
            };

            using var response = await this.httpClient.PostAsync(tokenEndpoint, new FormUrlEncodedContent(postData));
            if (!response.IsSuccessStatusCode)
            {
                this.logger.LogError("Error al obtener token: {Detalles}", await response.Content.ReadAsStringAsync());
                throw new InvalidOperationException("No se pudo obtener el token de acceso.");
            }

            var tokenResponse = await response.Content.ReadFromJsonAsync<TokenResponseDTO>();
            if (tokenResponse == null || string.IsNullOrEmpty(tokenResponse.AccessToken))
            {
                this.logger.LogError("Respuesta inválida al solicitar el token.");
                throw new InvalidOperationException("Respuesta inválida al solicitar el token.");
            }

            int expiresIn = tokenResponse.ExpiresIn > 60 ? tokenResponse.ExpiresIn - 60 : tokenResponse.ExpiresIn;
            this.memoryCache.Set(TokenCacheKey, tokenResponse.AccessToken, new MemoryCacheEntryOptions
            {
                AbsoluteExpirationRelativeToNow = TimeSpan.FromSeconds(expiresIn),
            });
            this.logger.LogDebug("Token almacenado en caché por {Segundos} segundos.", expiresIn);

            return tokenResponse.AccessToken;
        }
    }
}
