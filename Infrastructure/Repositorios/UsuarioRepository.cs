using Dapper;
using System.Data;
using BibliotecaApi.Domain.Entities;
using BibliotecaApi.Infrastructure.Interfaces.Repositorios;

namespace BibliotecaApi.Infrastructure.Repositorios;

public class UsuarioRepository(IDbConnection connection) : IUsuarioRepository
{
    public async Task<int> Cadastrar(UsuarioEntity usuario)
    {
        const string sql = "INSERT INTO Usuarios (nome, cpf, email, senha) VALUES (@nome, @cpf, @email, @senha) RETURNING id";

        var parameters = new
        {
            nome = usuario.Nome,
            cpf = usuario.CPF,
            email = usuario.Email,
            senha = usuario.Senha
        };

        var result = await connection.QueryFirstAsync<int>(sql, parameters);
        return result;
    }

    public async Task<bool> Existe(string cpf)
    {
        const string sql = "SELECT 1 FROM Usuarios WHERE cpf = @cpf";
        return await connection.QueryFirstOrDefaultAsync<int>(sql, new { cpf }) > 0;
    }

    public async Task<bool> BuscarUsuarioCpfSenha(string cpf, string senha)
    {
        const string sql = "SELECT 1 FROM Usuarios WHERE cpf = @cpf AND senha = @senha";
        return await connection.QueryFirstOrDefaultAsync<int>(sql, new { cpf, senha }) > 0;
    }
}
