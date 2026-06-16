using Api.Adapters;

namespace Tests.Common;

/// <summary>Doppio di test: pagamento che fallisce sempre (per i test di rollback).</summary>
public class PagamentoFallisce : IServizioPagamento
{
    public Task<RisultatoPagamento> AddebitaAsync(decimal importo, string riferimento, CancellationToken ct = default)
        => Task.FromResult(RisultatoPagamento.Fallito("carta rifiutata"));

    public Task<RisultatoPagamento> RimborsaAsync(string idTransazione, CancellationToken ct = default)
        => Task.FromResult(RisultatoPagamento.Fallito("n/d"));
}
