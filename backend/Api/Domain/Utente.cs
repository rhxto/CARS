namespace Api.Domain;

/// <summary>
/// Utente registrato della piattaforma. Identità pubblica = <see cref="Username"/> (univoco).
/// Lo stato di lockout è persistito qui così il backend resta stateless.
/// </summary>
public class Utente
{
    public int Id { get; private set; }
    public string Username { get; private set; } = null!;
    public string PasswordHash { get; private set; } = null!;
    public string Email { get; private set; } = null!;
    public string Nome { get; private set; } = null!;
    public string Cognome { get; private set; } = null!;
    public string? Biografia { get; private set; }
    public string? ImmagineProfilo { get; private set; }
    public double Voto { get; private set; }
    public int NumRecensioni { get; private set; }
    public int TentativiFalliti { get; private set; }
    public DateTime? BloccatoFinoA { get; private set; }

    // Navigazioni (BCE: Entity)
    public PreferenzeViaggio Preferenze { get; private set; } = null!;
    public DatiAmministrativi? DatiAmministrativi { get; private set; }
    private readonly List<Veicolo> _veicoli = new();
    public IReadOnlyCollection<Veicolo> Veicoli => _veicoli;

    private Utente() { } // EF

    public Utente(string username, string passwordHash, string email, string nome, string cognome)
    {
        Username = username;
        PasswordHash = passwordHash;
        Email = email;
        Nome = nome;
        Cognome = cognome;
        Preferenze = new PreferenzeViaggio(); // default: tutto disabilitato
    }

    // --- Profilo ---
    public void AggiornaProfilo(string nome, string cognome, string? biografia, string? immagineProfilo)
    {
        Nome = nome;
        Cognome = cognome;
        Biografia = biografia;
        ImmagineProfilo = immagineProfilo;
    }

    public void AggiornaValutazione(double media, int numeroRecensioni)
    {
        Voto = media;
        NumRecensioni = numeroRecensioni;
    }

    public void ImpostaDatiAmministrativi(DatiAmministrativi dati) => DatiAmministrativi = dati;

    public void AggiungiVeicolo(Veicolo veicolo) => _veicoli.Add(veicolo);

    public bool RimuoviVeicolo(Veicolo veicolo) => _veicoli.Remove(veicolo);

    /// <summary>Può pubblicare viaggi (conducente) solo con dati amministrativi e almeno un veicolo.</summary>
    public bool PuoGuidare => DatiAmministrativi is not null && _veicoli.Count > 0;

    // --- Autenticazione ---
    public bool IsBloccato(DateTime nowUtc) => BloccatoFinoA.HasValue && BloccatoFinoA.Value > nowUtc;

    public void RegistraLoginFallito(int soglia, TimeSpan durataBlocco, DateTime nowUtc)
    {
        TentativiFalliti++;
        if (TentativiFalliti >= soglia)
        {
            BloccatoFinoA = nowUtc.Add(durataBlocco);
            TentativiFalliti = 0;
        }
    }

    public void RegistraLoginRiuscito()
    {
        TentativiFalliti = 0;
        BloccatoFinoA = null;
    }
}
