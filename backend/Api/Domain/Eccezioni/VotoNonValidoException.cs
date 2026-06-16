namespace Api.Domain.Eccezioni;

public class VotoNonValidoException : DominioException
{
    public VotoNonValidoException() : base("Il voto deve essere compreso tra 1 e 5.") { }
}
