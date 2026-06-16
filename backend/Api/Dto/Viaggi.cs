using Api.Domain;

namespace Api.Dto;

/// <summary>Richiesta di creazione viaggio: <see cref="Prezzo"/> è il prezzo base del conducente
/// (la quota piattaforma viene aggiunta dal sistema).</summary>
public record CreaViaggioRequest(
    int VeicoloId, string LuogoPartenza, string LuogoArrivo, DateTime DataOraPartenza,
    int Posti, decimal Prezzo, string? InformazioniAggiuntive);

public record ViaggioDto(
    int Id, string LuogoPartenza, string LuogoArrivo, DateTime DataOraPartenza,
    int PostiTotali, int PostiDisponibili, decimal Prezzo, string? InformazioniAggiuntive,
    StatoViaggio Stato, int ConducenteId, int VeicoloId,
    string ConducenteUsername, double ConducenteVoto);

public record ModificaViaggioRequest(DateTime DataOraPartenza, decimal Prezzo, string? InformazioniAggiuntive);

public record FiltriRicercaViaggi(
    string? LuogoPartenza, string? LuogoArrivo, DateOnly? Data,
    Tipologia? TipoVettura, int? PostiMinimi, decimal? PrezzoMin, decimal? PrezzoMax);
