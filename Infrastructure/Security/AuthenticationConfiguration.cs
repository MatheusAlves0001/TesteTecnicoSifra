using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc.Authorization;
using Microsoft.IdentityModel.Tokens;
using System.Text;

namespace BibliotecaApi.Infrastructure.Security
{
    public static class AuthenticationConfiguration
    {
        private static void AddAuthenticationConfiguration(this IServiceCollection services)
        {
            services.AddAuthentication(options =>
            {
                options.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
                options.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
            })
             .AddJwtBearer(options =>
             {
                 options.SaveToken = true;
                 options.RequireHttpsMetadata = true;
                 options.TokenValidationParameters = new TokenValidationParameters
                 {
                     ValidateIssuer = false,
                     ValidateAudience = false,
                     ValidateIssuerSigningKey = true,
                     IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes("my_secret_key_123")) // NOTA: Em produção ou em um projeto real, a chave secreta seria armazenada em uma variável de ambiente ou em outro recipiente seguro.
                 };
             });
        }
        private static void AddAuthorizationConfiguration(this IServiceCollection services)
        {
            services.AddAuthorizationBuilder()
                    .AddPolicy("user", policy => policy.RequireRole("user"));
        }

        private static void AddControllerSecurityConfiguration(this IServiceCollection services)
        {
            services.AddControllers(options =>
            {
                var policy = new AuthorizationPolicyBuilder()
                                 .RequireAuthenticatedUser()
                                 .Build();

                options.Filters.Add(new AuthorizeFilter(policy));
            });
        }

        public static void AddSecurityConfiguration(this IServiceCollection services)
        {
            services.AddAuthenticationConfiguration();
            services.AddAuthorizationConfiguration();
            services.AddControllerSecurityConfiguration();
        }
    }
}
