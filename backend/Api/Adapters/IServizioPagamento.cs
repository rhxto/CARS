namespace Api.Adapters;

public record RisultatoPagamento(bool Successo, string? IdTransazione, string? Errore)
{
    public static RisultatoPagamento Ok(string idTransazione) => new(true, idTransazione, null);
    public static RisultatoPagamento Fallito(string errore) => new(false, null, errore);
}

/// <summary>Porta del pattern Adapter verso il fornitore di pagamenti esterno.</summary>
public interface IServizioPagamento
{
    Task<RisultatoPagamento> AddebitaAsync(decimal importo, string riferimento, CancellationToken ct = default);
    Task<RisultatoPagamento> RimborsaAsync(string idTransazione, CancellationToken ct = default);
}
