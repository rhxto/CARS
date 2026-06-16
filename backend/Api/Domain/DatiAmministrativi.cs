namespace Api.Domain;

/// <summary>Dati amministrativi del conducente (0..1 con Utente): obbligatori per pubblicare viaggi.</summary>
public class DatiAmministrativi
{
    public int Id { get; private set; }
    public int UtenteId { get; private set; }
    public string CodiceFiscale { get; private set; } = null!;
    public string NumeroPatente { get; private set; } = null!;
    public DateOnly DataScadenzaPatente { get; private set; }
    public string Iban { get; private set; } = null!;
    public string IndirizzoResidenza { get; private set; } = null!;

    private DatiAmministrativi() { } // EF

    public DatiAmministrativi(string codiceFiscale, string numeroPatente, DateOnly dataScadenzaPatente,
        string iban, string indirizzoResidenza)
        => Aggiorna(codiceFiscale, numeroPatente, dataScadenzaPatente, iban, indirizzoResidenza);

    public void Aggiorna(string codiceFiscale, string numeroPatente, DateOnly dataScadenzaPatente,
        string iban, string indirizzoResidenza)
    {
        CodiceFiscale = codiceFiscale;
        NumeroPatente = numeroPatente;
        DataScadenzaPatente = dataScadenzaPatente;
        Iban = iban;
        IndirizzoResidenza = indirizzoResidenza;
    }
}
