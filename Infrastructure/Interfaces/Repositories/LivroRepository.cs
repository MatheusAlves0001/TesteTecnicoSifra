
using Dapper;
using System.Data;
using BibliotecaApi.Domain.Entities;
using BibliotecaApi.Infrastructure.Interfaces.Repositorios;

namespace BibliotecaApi.Infrastructure.Interfaces.Repositories;

public class LivroRepository(IDbConnection connection) : ILivroRepository
{
    public async Task<int> Cadastrar(LivroEntity livro)
    {
        var sql = "INSERT INTO Livros(titulo, autor, isbn) VALUES(@titulo, @autor,  @isbn) returning id";

        var parameters = new { titulo = livro.Titulo, autor = livro.Autor, isbn = livro.ISBN };

        var result = await connection.QueryFirstAsync<int>(sql, parameters, null);
        return result;
    }

    public async Task MarcarComoIndisponivel(int idLivro)
    {
        const string sql = "UPDATE Livros SET disponivel = FALSE WHERE id = @id";
        await connection.ExecuteAsync(sql, new { id = idLivro });
    }

    public async Task MarcarComoDisponivel(int idLivro)
    {
        const string sql = "UPDATE Livros SET disponivel = TRUE WHERE id = @id";
        await connection.ExecuteAsync(sql, new { id = idLivro });
    }

}
