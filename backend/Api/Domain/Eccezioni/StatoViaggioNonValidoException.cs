namespace Api.Domain.Eccezioni;

public class StatoViaggioNonValidoException : DominioException
{
    public StatoViaggioNonValidoException(string message) : base(message) { }
}
