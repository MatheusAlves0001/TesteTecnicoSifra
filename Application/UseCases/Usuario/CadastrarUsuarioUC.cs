using BibliotecaApi.Domain.Entities;
using BibliotecaApi.Application.UseCases.Usuario.DTO;
using BibliotecaApi.Infrastructure.Interfaces.UsesCases;
using BibliotecaApi.Infrastructure.Interfaces.Repositorios;

namespace BibliotecaApi.Application.UseCases.Usuario;

public class CadastrarUsuarioUC(IUsuarioRepository usuarioRepository) : ICadastrarUsuarioUC
{
    public async Task<int> Execute(CadastrarUsuarioInputDTO input)
    {
        var usuario = new UsuarioEntity();
        usuario.Cadastrar(input.Nome, input.CPF, input.Email);

        int idNovoUsuario = await usuarioRepository.Cadastrar(usuario);
        return idNovoUsuario;
    }
}