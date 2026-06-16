namespace Api.Domain;

/// <summary>Veicolo di un conducente (1..* con Utente).</summary>
public class Veicolo
{
    public int Id { get; private set; }
    public int UtenteId { get; private set; }
    public string Targa { get; private set; } = null!;
    public string Marca { get; private set; } = null!;
    public string Modello { get; private set; } = null!;
    public Tipologia Tipo { get; private set; }
    public int Posti { get; private set; }

    private Veicolo() { } // EF

    public Veicolo(string targa, string marca, string modello, Tipologia tipo, int posti)
    {
        Targa = targa;
        Marca = marca;
        Modello = modello;
        Tipo = tipo;
        Posti = posti;
    }
}
