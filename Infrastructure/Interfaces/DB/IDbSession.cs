using System.Data;

namespace BibliotecaApi.Infrastructure.Interfaces.DB
{
    public interface IDbSession
    {
        IDbConnection IniciarConexao();
    }
}
