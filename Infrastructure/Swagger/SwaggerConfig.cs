using Microsoft.OpenApi.Models;

namespace BibliotecaApi.Infrastructure.Swagger
{
    public static class SwaggerConfig
    {
        public static void AddSwagger(this IServiceCollection services)
        {
            services.AddSwaggerGen(c =>
            {
                c.SwaggerDoc("v1", new OpenApiInfo
                {
                    Title = "Biblioteca API",
                    Version = "v1"
                });
            });
        }
    }
}
