using System.ComponentModel.DataAnnotations;

namespace Api.Dto;

public record CreaRecensioneRequest(
    [Range(1, int.MaxValue, ErrorMessage = "Viaggio non valido.")] int ViaggioId,
    [Required, StringLength(32, ErrorMessage = "Username destinatario troppo lungo (max 32 caratteri).")] string UsernameDestinatario,
    [Range(1, 5, ErrorMessage = "Il voto deve essere compreso tra 1 e 5.")] int Voto,
    [StringLength(500, ErrorMessage = "Commento troppo lungo (max 500 caratteri).")] string? Commento);

public record ModificaRecensioneRequest(
    [Range(1, 5, ErrorMessage = "Il voto deve essere compreso tra 1 e 5.")] int Voto,
    [StringLength(500, ErrorMessage = "Commento troppo lungo (max 500 caratteri).")] string? Commento);

public record RecensioneDto(int Id, int ViaggioId, string Autore, string Destinatario, int Voto,
    string? Commento, DateTime DataRecensione);
