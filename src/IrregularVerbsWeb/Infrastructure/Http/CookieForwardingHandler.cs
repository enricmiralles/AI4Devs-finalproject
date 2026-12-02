namespace IrregularVerbsWeb.Infrastructure.Http;

// When a page is rendered on the server (static SSR or the server half of "Auto"), the client services'
// (ApiServiceBase) calls to /api/* are genuine outbound HTTP requests the server makes to itself - unlike a
// browser fetch, they don't automatically carry the visitor's Identity.Application auth cookie.
// This handler copies that cookie across so [Authorize(AuthenticationSchemes = "Identity.Application,Bearer")]
// still succeeds. Not needed on the WebAssembly client: browser fetch calls are same-origin and
// already include cookies.
public sealed class CookieForwardingHandler(IHttpContextAccessor httpContextAccessor) : DelegatingHandler
{
    protected override Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
    {
        var cookie = httpContextAccessor.HttpContext?.Request.Headers.Cookie.ToString();
        if (!string.IsNullOrEmpty(cookie))
        {
            request.Headers.TryAddWithoutValidation("Cookie", cookie);
        }

        return base.SendAsync(request, cancellationToken);
    }
}
