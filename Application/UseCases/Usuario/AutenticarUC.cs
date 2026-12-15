using System.Net;
using BibliotecaApi.Infrastructure.Data;
using BibliotecaApi.Infrastructure.Exceptions;
using BibliotecaApi.Application.UseCases.Usuario.DTO;
using BibliotecaApi.Infrastructure.Interfaces.UsesCases;
using BibliotecaApi.Infrastructure.Interfaces.Repositorios;

namespace BibliotecaApi.Application.UseCases.Usuario
{
    public class AutenticarUC(IUsuarioRepository usuarioRepository) : IAutenticarUC
    {
        public async Task<string> Execute(AutenticarDTO input)
        {
            if(!await usuarioRepository.BuscarUsuarioCpfSenha(input.CPF, input.Senha))
                throw new GlobalException(HttpStatusCode.Continue,"Usuário ou senha inválidos.");

            return JwtToken.Generate(input.CPF, input.Senha);
        }
    }
}
