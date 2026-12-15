using BibliotecaApi.Application.UseCases.Usuario.DTO;

namespace BibliotecaApi.Infrastructure.Interfaces.UsesCases
{
    public interface IAutenticarUC
    {
        Task<string> Execute(AutenticarDTO input);
    }
}
