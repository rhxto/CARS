using System.ComponentModel.DataAnnotations;

namespace Api.Dto;

public record CreaPrenotazioneRequest(
    [Range(1, 9, ErrorMessage = "Numero di posti non valido (1-9).")] int Posti);

public record PrenotazioneDto(int Id, int ViaggioId, int PasseggeroId, int PostiPrenotati,
    string IdTransazione, decimal ImportoPagato, DateTime DataPrenotazione);
