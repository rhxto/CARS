using Api.Domain.Eccezioni;

namespace Api.Domain;

/// <summary>
/// Viaggio pubblicato da un conducente. Macchina a stati (StatoViaggio) con invarianti nel dominio:
/// modifica/annullamento solo se PROGRAMMATO; i posti non scendono sotto zero.
/// </summary>
public class Viaggio
{
    public int Id { get; private set; }
    public int ConducenteId { get; private set; }
    public int VeicoloId { get; private set; }
    public string LuogoPartenza { get; private set; } = null!;
    public string LuogoArrivo { get; private set; } = null!;
    public DateTime DataOraPartenza { get; private set; } // UTC
    public int PostiTotali { get; private set; }
    public int PostiDisponibili { get; private set; }
    public decimal Prezzo { get; private set; } // prezzo finale per posto, quota piattaforma inclusa
    public string? InformazioniAggiuntive { get; private set; }
    public StatoViaggio Stato { get; private set; }

    private Viaggio() { } // EF

    public Viaggio(int conducenteId, int veicoloId, string luogoPartenza, string luogoArrivo,
        DateTime dataOraPartenzaUtc, int posti, decimal prezzo, string? informazioniAggiuntive)
    {
        ConducenteId = conducenteId;
        VeicoloId = veicoloId;
        LuogoPartenza = luogoPartenza;
        LuogoArrivo = luogoArrivo;
        DataOraPartenza = dataOraPartenzaUtc;
        PostiTotali = posti;
        PostiDisponibili = posti;
        Prezzo = prezzo;
        InformazioniAggiuntive = informazioniAggiuntive;
        Stato = StatoViaggio.Programmato;
    }

    public void DecrementaPosti(int n)
    {
        if (n <= 0) throw new ArgumentException("Il numero di posti deve essere positivo.", nameof(n));
        if (n > PostiDisponibili) throw new PostiNonDisponibiliException();
        PostiDisponibili -= n;
    }

    public void Modifica(DateTime dataOraPartenzaUtc, decimal prezzo, string? informazioniAggiuntive)
    {
        RichiediProgrammato("modificato");
        DataOraPartenza = dataOraPartenzaUtc;
        Prezzo = prezzo;
        InformazioniAggiuntive = informazioniAggiuntive;
    }

    public void Annulla() { RichiediProgrammato("annullato"); Stato = StatoViaggio.Annullato; }

    public void Avvia() { RichiediProgrammato("avviato"); Stato = StatoViaggio.InCorso; }

    public void Completa()
    {
        if (Stato != StatoViaggio.InCorso)
            throw new StatoViaggioNonValidoException("Solo un viaggio in corso può essere completato.");
        Stato = StatoViaggio.Completato;
    }

    private void RichiediProgrammato(string azione)
    {
        if (Stato != StatoViaggio.Programmato)
            throw new StatoViaggioNonValidoException($"Solo un viaggio programmato può essere {azione}.");
    }
}
