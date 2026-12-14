using BibliotecaApi.Domain.Entities;
using BibliotecaApi.Infrastructure.Interfaces.UsesCases;
using BibliotecaApi.Infrastructure.Interfaces.Repositorios;
using BibliotecaApi.Application.UseCases.Livro.DTO;

namespace BibliotecaApi.Application.UseCases.Livro;

public class CadastrarLivroUC(ILivroRepository livroRepository) : ICadastrarLivroUC
{
    public async Task<int> Execute(CadastrarLivroInputDTO input)
    {
        try
        {
            var livro = new LivroEntity();
            livro.Cadastrar(input.Titulo, input.Autor, input.ISBN);

            int idNovoLivro = await livroRepository.Cadastrar(livro);
            return idNovoLivro;
        }
        catch (Exception ex)
        {
            throw new Exception("Erro ao cadastrar livro: " + ex.Message);
        }
        
    }
}
