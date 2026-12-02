using System.Text;

namespace IrregularVerbsWeb.InfrastructureWeb
{
    public class HttpRequestInfo : IrregularVerbs.Application.Interfaces.IHttpRequestInfo
    {
        private IHttpContextAccessor Context;

        public HttpRequestInfo(IHttpContextAccessor context)
        {
            Context = context;
        }

        public async Task<string> GetBody()
        {
            string bodyStr = "";
            try
            {
                HttpContext context = Context?.HttpContext;
                if (context != null)
                {
                    HttpRequest req = context?.Request;

                    if (req != null)
                    {
                        if (!req.Body.CanSeek)
                        {
                            // We only do this if the stream isn't *already* seekable,
                            // as EnableBuffering will create a new stream instance
                            // each time it's called
                            req.EnableBuffering();
                        }

                        req.Body.Position = 0;

                        var reader = new StreamReader(req.Body, Encoding.UTF8);

                        bodyStr = await reader.ReadToEndAsync().ConfigureAwait(false);

                        req.Body.Position = 0;

                        ////using (var mem = new MemoryStream())
                        ////using (var reader = new StreamReader(mem))
                        ////{
                        ////    await req.Body.CopyToAsync(mem);

                        ////    mem.Seek(0, SeekOrigin.Begin);

                        ////    bodyStr = await reader.ReadToEndAsync();
                        ////}
                    }
                }
            }
            catch { }

            return bodyStr;
        }

        public string GetUrl()
        {
            HttpContext context = Context?.HttpContext;
            if (context != null)
            {
                HttpRequest req = context.Request;

                if (req != null)
                {
                    return req.Scheme + "://" + req.Host + req.Path + req.QueryString;
                }
                else
                {
                    return "";
                }
            }
            else
            {
                return "";
            }
        }

        public string GetUserName()
        {
            HttpContext context = Context?.HttpContext;
            if (context != null)
            {
                return context.User?.Identity?.Name;
            }
            else
            {
                return null;
            }
        }
    }
}
