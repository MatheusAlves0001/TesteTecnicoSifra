using System.Text;
using System.Security.Claims;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;

namespace BibliotecaApi.Infrastructure.Data
{
    public class JwtToken
    {
        public static string Generate(string cpf, string name)
        {
            var tokenDescriptor = new SecurityTokenDescriptor
            {
                Subject = new(new[]
                {
                  new Claim("cpf", cpf),
                  new Claim("name", name),
                  new Claim("role", "user")
             }),

                Expires = DateTime.UtcNow.AddHours(8),
                SigningCredentials = new SigningCredentials(new SymmetricSecurityKey(Encoding.UTF8.GetBytes("A2A45DD9-F463-4C5C-97F3-001CFDDF2B57")), // NOTA: Em produção ou em um projeto real, a chave secreta seria armazenada em uma variável de ambiente ou em outro recipiente seguro.
                                                                                     SecurityAlgorithms.HmacSha256Signature)
            };

            var tokenHandler = new JwtSecurityTokenHandler();
            var token = tokenHandler.CreateToken(tokenDescriptor);

            return tokenHandler.WriteToken(token);
        }
    }
}
