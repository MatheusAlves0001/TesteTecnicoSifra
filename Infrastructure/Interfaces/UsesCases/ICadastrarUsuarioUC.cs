using BibliotecaApi.Application.UseCases.Usuario.DTO;

namespace BibliotecaApi.Infrastructure.Interfaces.UsesCases
{
    public interface ICadastrarUsuarioUC
    {
        Task<int> Execute(CadastrarUsuarioInputDTO input);
    }
}
