using Dapper;
using System.Data;
using BibliotecaApi.Domain.Entities;
using BibliotecaApi.Infrastructure.Interfaces.Repositorios;

namespace BibliotecaApi.Infrastructure.Repositorios;

public class EmprestimoRepository(IDbConnection connection) : IEmprestimoRepository
{
    public async Task<int> Cadastrar(EmprestimoEntity emprestimo)
    {
        const string sql = @"
            INSERT INTO Emprestimos (id_usuario, id_livro, data_emprestimo, data_prevista_devolucao, valor)
            VALUES (@id_usuario, @id_livro, @data_emprestimo, @data_prevista_devolucao, @valor)
            RETURNING id;
        ";

        var parameters = new
        {
            id_usuario = emprestimo.IdUsuario,
            id_livro = emprestimo.IdLivro,
            data_emprestimo = emprestimo.DataEmprestimo,
            data_prevista_devolucao = emprestimo.DataPrevistaDevolucao,
            valor = emprestimo.Valor
        };

        var result = await connection.QueryFirstAsync<int>(sql, parameters);
        return result;
    }

    public async Task<bool> Atualizar(EmprestimoEntity emprestimo)
    {
        const string sql = @"
            UPDATE Emprestimos
            SET id_usuario = @id_usuario,
                id_livro = @id_livro,
                data_emprestimo = @data_emprestimo,
                data_prevista_devolucao = @data_prevista_devolucao,
                data_devolucao = @data_devolucao,
                valor = @valor,
                multa = @multa,
                total = @total
            WHERE id = @id;
        ";
        var parameters = new
        {
            id = emprestimo.Id,
            id_usuario = emprestimo.IdUsuario,
            id_livro = emprestimo.IdLivro,
            data_emprestimo = emprestimo.DataEmprestimo,
            data_prevista_devolucao = emprestimo.DataPrevistaDevolucao,
            data_devolucao = emprestimo.DataDevolucao,
            valor = emprestimo.Valor,
            multa = emprestimo.Multa,
            total = emprestimo.Total
        };
        var rowsAffected = await connection.ExecuteAsync(sql, parameters);
        return rowsAffected > 0;
    }

    public async Task<EmprestimoEntity?> ObterPorIdAsync(int id)
    {
        var sql = @"SELECT 
                            id, 
                            id_usuario idUsuario, 
                            id_livro idLivro, 
                            data_emprestimo dataEmpretimo, 
                            data_prevista_devolucao dataPrevistaDevolucao, 
                            data_devolucao dataDevolucao,
                            valor
                    FROM 
                        Emprestimos 
                    WHERE 
                        id = @id";
        return await connection.QueryFirstOrDefaultAsync<EmprestimoEntity>(sql, new { id });
    }

    public async Task<bool> UsuarioPossuiPendencias(int idUsuario)
    {
        var sql = @"SELECT 
                         COUNT(*) 
                    FROM 
                        Emprestimos 
                    WHERE 
                        id_usuario = @idUsuario AND 
                        DATE(data_prevista_devolucao) < @dataAtual AND
                        data_devolucao IS NULL";
        var count = await connection.ExecuteScalarAsync<int>(sql, new { idUsuario, dataAtual = $"{DateTime.Now:yyyy-MM-dd}" });
        return count > 0;
    }
}
