namespace Api.Domain;

/// <summary>Preferenze di viaggio dell'utente (1:1 con Utente). Default: tutto disabilitato.</summary>
public class PreferenzeViaggio
{
    public int Id { get; private set; }
    public int UtenteId { get; private set; }
    public bool Animali { get; private set; }
    public bool Fumo { get; private set; }
    public bool Musica { get; private set; }

    public PreferenzeViaggio() { } // default (false) + usato da EF

    public void Aggiorna(bool animali, bool fumo, bool musica)
    {
        Animali = animali;
        Fumo = fumo;
        Musica = musica;
    }
}
