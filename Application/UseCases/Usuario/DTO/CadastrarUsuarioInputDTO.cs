namespace BibliotecaApi.Application.UseCases.Usuario.DTO;

public class CadastrarUsuarioInputDTO
{
    public string Nome { get; set; }
    public string CPF { get { return CPF; } set { CPF = value.Replace(".", "").Replace("-", ""); } }
    public string Email { get; set; }
    public string Senha { get; set; }
}