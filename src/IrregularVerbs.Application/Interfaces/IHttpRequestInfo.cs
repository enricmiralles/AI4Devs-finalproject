namespace IrregularVerbs.Application.Interfaces
{
    public interface IHttpRequestInfo
    {


        public string GetUrl();

        public Task<string> GetBody();

        public string GetUserName();
    }
}
