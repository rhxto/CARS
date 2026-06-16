using Api.Adapters;
using Api.Domain;
using Api.Domain.Eccezioni;
using Api.Dto;
using Api.Persistence;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Api.Controllers;

[ApiController]
[Authorize]
public class ControllerPrenotazioni : ControllerBase
{
    private readonly IRepository<Viaggio> _viaggi;
    private readonly IRepository<Prenotazione> _prenotazioni;
    private readonly IServizioPagamento _pagamento;

    public ControllerPrenotazioni(IRepository<Viaggio> viaggi, IRepository<Prenotazione> prenotazioni,
        IServizioPagamento pagamento)
    {
        _viaggi = viaggi;
        _prenotazioni = prenotazioni;
        _pagamento = pagamento;
    }

    private int UtenteCorrenteId => int.Parse(User.FindFirst("sub")!.Value);

    [HttpPost("/api/viaggi/{viaggioId:int}/prenotazioni")]
    public async Task<ActionResult<PrenotazioneDto>> Prenota(int viaggioId, CreaPrenotazioneRequest req)
    {
        var viaggio = await _viaggi.GetByIdAsync(viaggioId);
        if (viaggio is null) return NotFound();
        if (viaggio.Stato != StatoViaggio.Programmato) return BadRequest("Il viaggio non è prenotabile.");
        if (viaggio.ConducenteId == UtenteCorrenteId) return BadRequest("Non puoi prenotare un tuo viaggio.");
        if (req.Posti < 1) return BadRequest("Numero di posti non valido.");
        if (req.Posti > viaggio.PostiDisponibili) return BadRequest("Posti non disponibili.");

        var importo = viaggio.Prezzo * req.Posti;

        // 1) Pagamento simulato: se fallisce non viene scritto nulla.
        var esito = await _pagamento.AddebitaAsync(importo, $"viaggio:{viaggio.Id};utente:{UtenteCorrenteId}");
        if (!esito.Successo) throw new PagamentoFallitoException(esito.Errore ?? "errore sconosciuto");

        // 2) Un'unica SaveChanges: decremento posti + creazione prenotazione (atomico).
        viaggio.DecrementaPosti(req.Posti);
        var prenotazione = new Prenotazione(viaggio.Id, UtenteCorrenteId, req.Posti, esito.IdTransazione!, DateTime.UtcNow);
        await _prenotazioni.AddAsync(prenotazione);
        await _prenotazioni.SaveChangesAsync();

        return Ok(new PrenotazioneDto(prenotazione.Id, viaggio.Id, UtenteCorrenteId, req.Posti,
            prenotazione.IdTransazione, importo, prenotazione.DataPrenotazione));
    }

    [HttpGet("/api/prenotazioni/mie")]
    public async Task<ActionResult<IReadOnlyList<PrenotazioneDto>>> Mie()
    {
        var uid = UtenteCorrenteId;
        return await (
            from p in _prenotazioni.Query()
            where p.PasseggeroId == uid
            join v in _viaggi.Query() on p.ViaggioId equals v.Id
            orderby p.DataPrenotazione descending
            select new PrenotazioneDto(p.Id, p.ViaggioId, p.PasseggeroId, p.PostiPrenotati,
                p.IdTransazione, v.Prezzo * p.PostiPrenotati, p.DataPrenotazione)
        ).ToListAsync();
    }
}
