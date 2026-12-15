using BibliotecaApi.Domain.Entities;

namespace BibliotecaApi.Infrastructure.Interfaces.Repositorios
{
    public interface IEmprestimoRepository
    {
        Task<int> Cadastrar(EmprestimoEntity emprestimo);
        Task<bool> Atualizar(EmprestimoEntity emprestimo);
        Task<EmprestimoEntity?> ObterPorIdAsync(int id);
        Task<bool> UsuarioPossuiPendencias(int idUsuario);
    }
}
