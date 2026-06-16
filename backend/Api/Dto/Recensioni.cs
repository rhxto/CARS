namespace Api.Dto;

public record CreaRecensioneRequest(int ViaggioId, string UsernameDestinatario, int Voto, string? Commento);

public record ModificaRecensioneRequest(int Voto, string? Commento);

public record RecensioneDto(int Id, int ViaggioId, string Autore, string Destinatario, int Voto,
    string? Commento, DateTime DataRecensione);
