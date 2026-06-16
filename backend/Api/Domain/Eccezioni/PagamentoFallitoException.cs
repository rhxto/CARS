namespace Api.Domain.Eccezioni;

public class PagamentoFallitoException : DominioException
{
    public PagamentoFallitoException(string motivo) : base($"Pagamento fallito: {motivo}") { }
}
