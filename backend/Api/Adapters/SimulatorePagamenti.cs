namespace Api.Adapters;

/// <summary>
/// Adapter di pagamento SIMULATO in locale (primo prototipo): nessun provider reale.
/// In futuro basterà un nuovo adapter + una riga di DI, senza toccare i controller (DIP).
/// </summary>
public class SimulatorePagamenti : IServizioPagamento
{
    public Task<RisultatoPagamento> AddebitaAsync(decimal importo, string riferimento, CancellationToken ct = default)
        => Task.FromResult(RisultatoPagamento.Ok($"SIM-{Guid.NewGuid():N}"));

    public Task<RisultatoPagamento> RimborsaAsync(string idTransazione, CancellationToken ct = default)
        => Task.FromResult(RisultatoPagamento.Ok(idTransazione));
}
