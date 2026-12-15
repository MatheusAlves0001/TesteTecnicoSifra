using System.Net;
using BibliotecaApi.Infrastructure.Exceptions;

namespace BibliotecaApi.Domain.Entities;

public class EmprestimoEntity
{
    public int Id { get; set; }
    public int IdUsuario { get; private set; }
    public int IdLivro { get; private set; }
    public DateTime DataEmprestimo { get; private set; }
    public DateTime DataPrevistaDevolucao { get; private set; }
    public DateTime? DataDevolucao { get; private set; }
    public Decimal Valor { get; private set; }
    public Decimal Multa { get; private set; }
    public Decimal Total { get; private set; }

    public void Cadastrar(int idUsuario, int idLivro, DateTime dataPrevista)
    {
        if (idUsuario <= 0)
            throw new Exception("Usuário inválido.");

        if (idLivro <= 0)
            throw new Exception("Livro inválido.");

        if (dataPrevista <= DateTime.Now)
            throw new Exception("A data prevista de devolução deve ser futura.");

        IdUsuario = idUsuario;
        IdLivro = idLivro;
        DataEmprestimo = DateTime.Now;
        DataPrevistaDevolucao = dataPrevista;
        DataDevolucao = null;
        Valor = 5.00m;
    }

    public void RegistrarDevolucao()
    {
        DataDevolucao = DateTime.Now;
        Multa = CalcularMulta();
        Total = Valor + Multa;
    }

    private decimal CalcularMulta()
    {
        if (DataDevolucao == null)
            throw new GlobalException(HttpStatusCode.BadRequest, "Empréstimo ainda não devolvido.");

        if (DataDevolucao.Value <= DataPrevistaDevolucao)
            return 0.00m;

        TimeSpan atraso = DataDevolucao.Value.AddDays(15) - DataPrevistaDevolucao;
        
        if (atraso.Days <= 3)
            return atraso.Days * 2.00m;
            
        var valorTotalMulta = (3 * 2.00m) + ((decimal)atraso.Days  - 3) * 3.50m;

        if (valorTotalMulta > 50)
            valorTotalMulta = 50;

        return valorTotalMulta;

    }
}
