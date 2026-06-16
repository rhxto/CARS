using Api.Domain.Eccezioni;

namespace Api.Domain;

/// <summary>Recensione: reificazione dell'associazione Utente (autore) × Utente (destinatario),
/// legata al Viaggio condiviso. Il voto è vincolato all'intervallo [1,5] (invariante di dominio).</summary>
public class Recensione
{
    public int Id { get; private set; }
    public int ViaggioId { get; private set; }
    public int AutoreId { get; private set; }
    public int DestinatarioId { get; private set; }
    public int Voto { get; private set; }
    public string? Commento { get; private set; }
    public DateTime DataRecensione { get; private set; } // UTC

    private Recensione() { } // EF

    public Recensione(int viaggioId, int autoreId, int destinatarioId, int voto, string? commento, DateTime dataUtc)
    {
        ValidaVoto(voto);
        ViaggioId = viaggioId;
        AutoreId = autoreId;
        DestinatarioId = destinatarioId;
        Voto = voto;
        Commento = commento;
        DataRecensione = dataUtc;
    }

    public void Modifica(int voto, string? commento)
    {
        ValidaVoto(voto);
        Voto = voto;
        Commento = commento;
    }

    private static void ValidaVoto(int voto)
    {
        if (voto is < 1 or > 5) throw new VotoNonValidoException();
    }
}
