namespace Api.Domain;

/// <summary>Prenotazione: reificazione dell'associazione molti-a-molti Utente (passeggero) × Viaggio.
/// <see cref="IdTransazione"/> è valorizzato solo dopo un pagamento andato a buon fine.</summary>
public class Prenotazione
{
    public int Id { get; private set; }
    public int ViaggioId { get; private set; }
    public int PasseggeroId { get; private set; }
    public int PostiPrenotati { get; private set; }
    public string IdTransazione { get; private set; } = null!;
    public DateTime DataPrenotazione { get; private set; } // UTC

    private Prenotazione() { } // EF

    public Prenotazione(int viaggioId, int passeggeroId, int postiPrenotati, string idTransazione, DateTime dataUtc)
    {
        ViaggioId = viaggioId;
        PasseggeroId = passeggeroId;
        PostiPrenotati = postiPrenotati;
        IdTransazione = idTransazione;
        DataPrenotazione = dataUtc;
    }
}
