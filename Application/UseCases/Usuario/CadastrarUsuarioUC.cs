using System.Net;
using BibliotecaApi.Domain.Entities;
using BibliotecaApi.Infrastructure.Exceptions;
using BibliotecaApi.Application.UseCases.Usuario.DTO;
using BibliotecaApi.Infrastructure.Interfaces.UsesCases;
using BibliotecaApi.Infrastructure.Interfaces.Repositorios;

namespace BibliotecaApi.Application.UseCases.Usuario;

public class CadastrarUsuarioUC(IUsuarioRepository usuarioRepository) : ICadastrarUsuarioUC
{
    public async Task<int> Execute(CadastrarUsuarioInputDTO input)
    {
        if (await usuarioRepository.Existe(input.CPF))
            throw new GlobalException(HttpStatusCode.BadRequest, "Usuário com este CPF já está cadastrado.");

        var usuario = new UsuarioEntity();
        usuario.Cadastrar(input.Nome, input.CPF, input.Email, input.Senha);

        int idNovoUsuario = await usuarioRepository.Cadastrar(usuario);
        return idNovoUsuario;
    }
}