using Api.Domain;
using Api.Dto;
using Api.Persistence;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Api.Controllers;

[ApiController]
[Authorize]
public class ControllerRecensioni : ControllerBase
{
    private readonly IRepository<Recensione> _recensioni;
    private readonly IRepository<Viaggio> _viaggi;
    private readonly IRepository<Prenotazione> _prenotazioni;
    private readonly IRepository<Utente> _utenti;

    public ControllerRecensioni(IRepository<Recensione> recensioni, IRepository<Viaggio> viaggi,
        IRepository<Prenotazione> prenotazioni, IRepository<Utente> utenti)
    {
        _recensioni = recensioni;
        _viaggi = viaggi;
        _prenotazioni = prenotazioni;
        _utenti = utenti;
    }

    private int UtenteCorrenteId => int.Parse(User.FindFirst("sub")!.Value);

    [HttpPost("/api/recensioni")]
    public async Task<ActionResult<RecensioneDto>> Crea(CreaRecensioneRequest req)
    {
        var autoreId = UtenteCorrenteId;

        var viaggio = await _viaggi.GetByIdAsync(req.ViaggioId);
        if (viaggio is null) return NotFound("Viaggio inesistente.");
        if (viaggio.Stato != StatoViaggio.Completato)
            return BadRequest("Si può recensire solo al termine di un viaggio completato.");

        var destinatario = (await _utenti.FindAsync(u => u.Username == req.UsernameDestinatario)).FirstOrDefault();
        if (destinatario is null) return BadRequest("Utente destinatario inesistente.");
        if (destinatario.Id == autoreId) return BadRequest("Non puoi recensire te stesso.");

        var prenotazioni = await _prenotazioni.FindAsync(p => p.ViaggioId == viaggio.Id);
        bool Partecipa(int uid) => viaggio.ConducenteId == uid || prenotazioni.Any(p => p.PasseggeroId == uid);
        if (!Partecipa(autoreId) || !Partecipa(destinatario.Id))
            return BadRequest("Potete recensirvi solo se avete condiviso il viaggio.");

        var recensione = new Recensione(viaggio.Id, autoreId, destinatario.Id, req.Voto, req.Commento, DateTime.UtcNow);
        await _recensioni.AddAsync(recensione);
        await _recensioni.SaveChangesAsync();

        await RicalcolaValutazione(destinatario.Id);

        var autore = await _utenti.GetByIdAsync(autoreId);
        return Ok(new RecensioneDto(recensione.Id, viaggio.Id, autore!.Username, destinatario.Username,
            recensione.Voto, recensione.Commento, recensione.DataRecensione));
    }

    [HttpPut("/api/recensioni/{id:int}")]
    public async Task<IActionResult> Modifica(int id, ModificaRecensioneRequest req)
    {
        var r = await _recensioni.GetByIdAsync(id);
        if (r is null) return NotFound();
        if (r.AutoreId != UtenteCorrenteId)
            return StatusCode(StatusCodes.Status403Forbidden, "Solo l'autore può modificare la recensione.");

        r.Modifica(req.Voto, req.Commento);
        await _recensioni.SaveChangesAsync();
        await RicalcolaValutazione(r.DestinatarioId);
        return NoContent();
    }

    [HttpDelete("/api/recensioni/{id:int}")]
    public async Task<IActionResult> Elimina(int id)
    {
        var r = await _recensioni.GetByIdAsync(id);
        if (r is null) return NotFound();
        if (r.AutoreId != UtenteCorrenteId)
            return StatusCode(StatusCodes.Status403Forbidden, "Solo l'autore può eliminare la recensione.");

        var destinatarioId = r.DestinatarioId;
        _recensioni.Remove(r);
        await _recensioni.SaveChangesAsync();
        await RicalcolaValutazione(destinatarioId);
        return NoContent();
    }

    [AllowAnonymous]
    [HttpGet("/api/utenti/{username}/recensioni")]
    public async Task<ActionResult<IReadOnlyList<RecensioneDto>>> Ricevute(string username)
    {
        var destinatario = (await _utenti.FindAsync(u => u.Username == username)).FirstOrDefault();
        if (destinatario is null) return NotFound();

        return await (
            from r in _recensioni.Query()
            where r.DestinatarioId == destinatario.Id
            join a in _utenti.Query() on r.AutoreId equals a.Id
            orderby r.DataRecensione descending
            select new RecensioneDto(r.Id, r.ViaggioId, a.Username, destinatario.Username, r.Voto, r.Commento, r.DataRecensione)
        ).ToListAsync();
    }

    private async Task RicalcolaValutazione(int destinatarioId)
    {
        var ricevute = await _recensioni.FindAsync(r => r.DestinatarioId == destinatarioId);
        var destinatario = await _utenti.GetByIdAsync(destinatarioId);
        if (destinatario is null) return;
        var media = ricevute.Count == 0 ? 0 : ricevute.Average(r => r.Voto);
        destinatario.AggiornaValutazione(media, ricevute.Count);
        await _utenti.SaveChangesAsync();
    }
}
