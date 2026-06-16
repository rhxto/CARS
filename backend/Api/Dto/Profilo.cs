using Api.Domain;

namespace Api.Dto;

public record ProfiloPersonaleDto(
    string Username, string Email, string Nome, string Cognome, string? Biografia, string? ImmagineProfilo,
    double Voto, int NumRecensioni, PreferenzeDto Preferenze, DatiAmministrativiDto? DatiAmministrativi,
    IReadOnlyList<VeicoloDto> Veicoli);

public record ProfiloPubblicoDto(string Username, string Nome, string? Biografia, string? ImmagineProfilo,
    double Voto, int NumRecensioni);

public record AggiornaProfiloRequest(string Nome, string Cognome, string? Biografia, string? ImmagineProfilo);

public record PreferenzeDto(bool Animali, bool Fumo, bool Musica);

public record DatiAmministrativiDto(string CodiceFiscale, string NumeroPatente, DateOnly DataScadenzaPatente,
    string Iban, string IndirizzoResidenza);

public record VeicoloRequest(string Targa, string Marca, string Modello, Tipologia Tipo, int Posti);

public record VeicoloDto(int Id, string Targa, string Marca, string Modello, Tipologia Tipo, int Posti);
