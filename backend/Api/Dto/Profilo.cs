using System.ComponentModel.DataAnnotations;
using Api.Domain;

namespace Api.Dto;

public record ProfiloPersonaleDto(
    string Username, string Email, string Nome, string Cognome, string? Biografia, string? ImmagineProfilo,
    double Voto, int NumRecensioni, PreferenzeDto Preferenze, DatiAmministrativiDto? DatiAmministrativi,
    IReadOnlyList<VeicoloDto> Veicoli);

public record ProfiloPubblicoDto(string Username, string Nome, string? Biografia, string? ImmagineProfilo,
    double Voto, int NumRecensioni);

public record AggiornaProfiloRequest(
    [Required, StringLength(32, ErrorMessage = "Nome troppo lungo (max 32 caratteri).")] string Nome,
    [Required, StringLength(32, ErrorMessage = "Cognome troppo lungo (max 32 caratteri).")] string Cognome,
    [StringLength(500, ErrorMessage = "Biografia troppo lunga (max 500 caratteri).")] string? Biografia,
    [StringLength(256, ErrorMessage = "URL immagine troppo lungo (max 256 caratteri).")] string? ImmagineProfilo);

public record PreferenzeDto(bool Animali, bool Fumo, bool Musica);

public record DatiAmministrativiDto(
    [Required, StringLength(16, MinimumLength = 16, ErrorMessage = "Il codice fiscale deve essere di 16 caratteri.")] string CodiceFiscale,
    [Required, StringLength(32, ErrorMessage = "Numero patente troppo lungo (max 32 caratteri).")] string NumeroPatente,
    [Required] DateOnly DataScadenzaPatente,
    [Required, StringLength(34, ErrorMessage = "IBAN troppo lungo (max 34 caratteri).")] string Iban,
    [Required, StringLength(128, ErrorMessage = "Indirizzo troppo lungo (max 128 caratteri).")] string IndirizzoResidenza);

public record VeicoloRequest(
    [Required, StringLength(7, ErrorMessage = "Targa: massimo 7 caratteri.")] string Targa,
    [Required, StringLength(32, ErrorMessage = "Marca troppo lunga (max 32 caratteri).")] string Marca,
    [Required, StringLength(32, ErrorMessage = "Modello troppo lungo (max 32 caratteri).")] string Modello,
    [Required] Tipologia Tipo,
    [Range(1, 9, ErrorMessage = "Numero posti non valido (1-9).")] int Posti);

public record VeicoloDto(int Id, string Targa, string Marca, string Modello, Tipologia Tipo, int Posti);
