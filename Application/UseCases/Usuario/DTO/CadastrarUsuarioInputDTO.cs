namespace BibliotecaApi.Application.UseCases.Usuario.DTO;

public class CadastrarUsuarioInputDTO
{
    private string _cpf;
    public string Nome { get; set; }
    public string CPF { get => _cpf; set => _cpf = value.Replace(".", "").Replace("-", ""); }
    public string Email { get; set; }
    public string Senha { get; set; }
}