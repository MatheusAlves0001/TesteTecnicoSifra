using System.Net;

namespace BibliotecaApi.Infrastructure.Exceptions
{
    public class GlobalException : Exception
    {
        public HttpStatusCode Code { get; }
        public GlobalException(HttpStatusCode code, string message) : base(message) => Code = code;
    }
}
