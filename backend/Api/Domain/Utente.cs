namespace Api.Domain;

/// <summary>
/// Utente registrato della piattaforma. Identità pubblica = <see cref="Username"/> (univoco).
/// Lo stato di lockout (<see cref="TentativiFalliti"/>, <see cref="BloccatoFinoA"/>) è persistito
/// qui così il backend resta stateless.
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

    private Utente() { } // richiesto da EF Core

    public Utente(string username, string passwordHash, string email, string nome, string cognome)
    {
        Username = username;
        PasswordHash = passwordHash;
        Email = email;
        Nome = nome;
        Cognome = cognome;
    }
}
