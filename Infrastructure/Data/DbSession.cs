using SQLitePCL;
using System.Data;
using Microsoft.Data.Sqlite;
using BibliotecaApi.Infrastructure.Interfaces.DB;

namespace BibliotecaApi.Infrastructure.Data;

public sealed class DbSession(IConfiguration configuration) : IDbSession, IDisposable
{
    private Guid _id;
    public IDbTransaction _transaction = default!;
    private IDbConnection _connection = default!;
    private readonly IConfiguration _configuration = configuration;

    public IDbConnection IniciarConexao()
    {
        Batteries.Init();
        _id = Guid.NewGuid();

        _connection = new SqliteConnection(_configuration.GetConnectionString("Database"));
        _connection.Open();

        return _connection;
    }

    public void Dispose() => _connection?.Dispose();
}
