using Dapper;
using System.Data;
using BibliotecaApi.Domain.Entities;
using BibliotecaApi.Infrastructure.Interfaces.Repositorios;

namespace BibliotecaApi.Infrastructure.Interfaces.Repositories;

public class UsuarioRepository(IDbConnection connection) : IUsuarioRepository
{
    public async Task<int> Cadastrar(UsuarioEntity usuario)
    {
        const string sql = "INSERT INTO Usuarios (nome, cpf, email) VALUES (@nome, @cpf, @email) RETURNING id";

        var parameters = new
        {
            nome = usuario.Nome,
            cpf = usuario.CPF,
            email = usuario.Email
        };

        var result = await connection.QueryFirstAsync<int>(sql, parameters);
        return result;
    }
}
