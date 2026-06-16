namespace Api.Dto;

public record RegistrazioneRequest(string Username, string Password, string Email, string Nome, string Cognome);

public record LoginRequest(string Username, string Password);

public record TokenResponse(string Token);
