using BibliotecaApi.Infrastructure.Exceptions;
using System.Net;

namespace BibliotecaApi.Domain.Entities;

public class UsuarioEntity
{
    public int Id { get; set; }
    public string Nome { get; private set; }
    public string CPF { get; private set; }
    public string Email { get; private set; }
    public bool PossuiPendencias { get; private set; } = false;
    public string Senha { get; private set; }

    public void Cadastrar(string nome, string cpf, string email, string senha)
    {
        if (string.IsNullOrWhiteSpace(nome))
            throw new GlobalException(HttpStatusCode.BadRequest, "O nome do usuário é obrigatório.");

        if (string.IsNullOrWhiteSpace(cpf))
            throw new GlobalException(HttpStatusCode.BadRequest, "O CPF é obrigatório.");

        if (cpf.Length != 11)
            throw new GlobalException(HttpStatusCode.BadRequest, "CPF deve conter 11 dígitos.");

        if (string.IsNullOrWhiteSpace(senha))
            throw new GlobalException(HttpStatusCode.BadRequest, "A senha é obrigatória.");

        Nome = nome.Trim();
        Email = email?.Trim()!;
        CPF = cpf.Trim();
        Senha = senha;
    }
}
