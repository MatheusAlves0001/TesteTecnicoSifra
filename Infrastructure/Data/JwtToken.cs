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
             }),

                Expires = DateTime.UtcNow.AddHours(8),
                SigningCredentials = new SigningCredentials(new SymmetricSecurityKey(Encoding.UTF8.GetBytes("my_secret_key_123")), // NOTA: Em produção ou em um projeto real, a chave secreta seria armazenada em uma variável de ambiente ou em outro recipiente seguro.
                                                                                     SecurityAlgorithms.HmacSha256Signature)
            };

            var tokenHandler = new JwtSecurityTokenHandler();
            var token = tokenHandler.CreateToken(tokenDescriptor);

            return tokenHandler.WriteToken(token);
        }
    }
}
