using BibliotecaApi.Application.Api.Responses;

namespace BibliotecaApi.Infrastructure.Exceptions
{
    public class GlobalExceptionHandler(RequestDelegate next)
    {
        private readonly RequestDelegate _next = next;
        public async Task InvokeAsync(HttpContext context)
        {
            try
            {
                await _next(context);
            }
            catch (GlobalException exception)
            {
                context.Response.StatusCode = (int)exception.Code;

                if (exception is not GlobalException)
                    await context.Response.WriteAsJsonAsync(new GlobalResponse(false, "Ocorreu um erro interno não tratado.", null));

                await context.Response.WriteAsJsonAsync(new GlobalResponse(false, exception.Message, null));
            }
            catch (Exception exception)
            {
                context.Response.StatusCode = 500;
                await context.Response.WriteAsJsonAsync(new GlobalResponse(false, "Ocorreu um erro interno não tratado.", null));
            }
        }
    }
}