using System.ComponentModel.DataAnnotations;
using Api.Domain;

namespace Api.Dto;

/// <summary>Richiesta di creazione viaggio: <see cref="Prezzo"/> è il prezzo base del conducente
/// (la quota piattaforma viene aggiunta dal sistema).</summary>
public record CreaViaggioRequest(
    [Range(1, int.MaxValue, ErrorMessage = "Veicolo non valido.")] int VeicoloId,
    [Required, StringLength(128, ErrorMessage = "Luogo di partenza troppo lungo (max 128 caratteri).")] string LuogoPartenza,
    [Required, StringLength(128, ErrorMessage = "Luogo di arrivo troppo lungo (max 128 caratteri).")] string LuogoArrivo,
    DateTime DataOraPartenza,
    [Range(1, 9, ErrorMessage = "Numero posti non valido (1-9).")] int Posti,
    [Range(0, 100000, ErrorMessage = "Prezzo non valido.")] decimal Prezzo,
    [StringLength(500, ErrorMessage = "Informazioni troppo lunghe (max 500 caratteri).")] string? InformazioniAggiuntive);

public record ViaggioDto(
    int Id, string LuogoPartenza, string LuogoArrivo, DateTime DataOraPartenza,
    int PostiTotali, int PostiDisponibili, decimal Prezzo, string? InformazioniAggiuntive,
    StatoViaggio Stato, int ConducenteId, int VeicoloId,
    string ConducenteUsername, double ConducenteVoto,
    string VeicoloMarca, string VeicoloModello, Tipologia VeicoloTipo,
    bool ConducenteAnimali, bool ConducenteFumo, bool ConducenteMusica);

public record ModificaViaggioRequest(
    DateTime DataOraPartenza,
    [Range(0, 100000, ErrorMessage = "Prezzo non valido.")] decimal Prezzo,
    [StringLength(500, ErrorMessage = "Informazioni troppo lunghe (max 500 caratteri).")] string? InformazioniAggiuntive);

public record FiltriRicercaViaggi(
    [StringLength(128)] string? LuogoPartenza,
    [StringLength(128)] string? LuogoArrivo,
    DateOnly? Data,
    Tipologia? TipoVettura, int? PostiMinimi, decimal? PrezzoMin, decimal? PrezzoMax);
