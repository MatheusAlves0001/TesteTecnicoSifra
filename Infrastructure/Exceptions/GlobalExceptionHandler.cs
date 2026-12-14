using BibliotecaApi.Application.Api.Responses;

namespace BibliotecaApi.Infrastructure.Exceptions
{
    public class GlobalExceptionHandler(RequestDelegate next)
    {
        private readonly RequestDelegate _next = next;
        public async Task InvokeAsync(HttpContext context, GlobalException exception)
        {
            context.Response.StatusCode = (int)exception.Code;

            if (exception is not GlobalException)
                await context.Response.WriteAsJsonAsync(new GlobalResponse(false, "Ocorreu um erro interno não tratado.", null));

            await context.Response.WriteAsJsonAsync(new GlobalResponse(false, exception.Message, null));
        }
    }
}