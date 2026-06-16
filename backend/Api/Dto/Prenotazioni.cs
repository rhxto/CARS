namespace Api.Dto;

public record CreaPrenotazioneRequest(int Posti);

public record PrenotazioneDto(int Id, int ViaggioId, int PasseggeroId, int PostiPrenotati,
    string IdTransazione, decimal ImportoPagato, DateTime DataPrenotazione);
