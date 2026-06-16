namespace Api.Domain.Eccezioni;

public class PostiNonDisponibiliException : DominioException
{
    public PostiNonDisponibiliException() : base("Posti non sufficienti per il viaggio richiesto.") { }
}
