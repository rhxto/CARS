using System.ComponentModel.DataAnnotations;

namespace Api.Dto;

public record RegistrazioneRequest(
    [Required] string Username,
    [Required] string Password,
    [Required, EmailAddress(ErrorMessage = "Email non valida."), StringLength(64, ErrorMessage = "Email troppo lunga (max 64 caratteri).")] string Email,
    [Required, StringLength(32, ErrorMessage = "Nome troppo lungo (max 32 caratteri).")] string Nome,
    [Required, StringLength(32, ErrorMessage = "Cognome troppo lungo (max 32 caratteri).")] string Cognome);

public record LoginRequest(
    [Required] string Username,
    [Required] string Password);

public record TokenResponse(string Token);
