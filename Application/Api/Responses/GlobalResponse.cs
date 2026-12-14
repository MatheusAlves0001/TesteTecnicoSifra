using System.Text.Json.Serialization;

namespace BibliotecaApi.Application.Api.Responses
{
    public class GlobalResponse(bool sucesso, string? mensagemErro, object? conteudo)
    {
        [JsonPropertyName("sucesso")]
        public bool Sucesso { get; set; } = sucesso;
        [JsonPropertyName("conteudo")]
        public object? Conteudo { get; set; } = conteudo;
        [JsonPropertyName("mensagem_erro")]
        public string? MensagemErro { get; set; } = mensagemErro;

    }
}
