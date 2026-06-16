using Api.Domain;
using Api.Dto;
using Api.Persistence;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Api.Controllers;

[ApiController]
[Authorize]
public class ControllerProfilo : ControllerBase
{
    private readonly IRepository<Utente> _utenti;
    private readonly IRepository<Veicolo> _veicoli;

    public ControllerProfilo(IRepository<Utente> utenti, IRepository<Veicolo> veicoli)
    {
        _utenti = utenti;
        _veicoli = veicoli;
    }

    private int UtenteCorrenteId => int.Parse(User.FindFirst("sub")!.Value);

    [HttpGet("/api/profilo/me")]
    public async Task<ActionResult<ProfiloPersonaleDto>> Me()
    {
        var u = await _utenti.Query()
            .Include(x => x.Preferenze)
            .Include(x => x.DatiAmministrativi)
            .Include(x => x.Veicoli)
            .FirstOrDefaultAsync(x => x.Id == UtenteCorrenteId);
        return u is null ? NotFound() : Mappa(u);
    }

    [HttpPut("/api/profilo/me")]
    public async Task<IActionResult> AggiornaProfilo(AggiornaProfiloRequest req)
    {
        var u = await _utenti.GetByIdAsync(UtenteCorrenteId);
        if (u is null) return NotFound();
        u.AggiornaProfilo(req.Nome, req.Cognome, req.Biografia, req.ImmagineProfilo);
        await _utenti.SaveChangesAsync();
        return NoContent();
    }

    [HttpPut("/api/profilo/me/preferenze")]
    public async Task<IActionResult> AggiornaPreferenze(PreferenzeDto req)
    {
        var u = await _utenti.Query().Include(x => x.Preferenze).FirstOrDefaultAsync(x => x.Id == UtenteCorrenteId);
        if (u is null) return NotFound();
        u.Preferenze.Aggiorna(req.Animali, req.Fumo, req.Musica);
        await _utenti.SaveChangesAsync();
        return NoContent();
    }

    [HttpPut("/api/profilo/me/dati-amministrativi")]
    public async Task<IActionResult> AggiornaDatiAmministrativi(DatiAmministrativiDto req)
    {
        if (req.DataScadenzaPatente <= DateOnly.FromDateTime(DateTime.UtcNow))
            return BadRequest("La patente deve avere una data di scadenza futura.");

        var u = await _utenti.Query().Include(x => x.DatiAmministrativi).FirstOrDefaultAsync(x => x.Id == UtenteCorrenteId);
        if (u is null) return NotFound();

        if (u.DatiAmministrativi is null)
            u.ImpostaDatiAmministrativi(new DatiAmministrativi(req.CodiceFiscale, req.NumeroPatente,
                req.DataScadenzaPatente, req.Iban, req.IndirizzoResidenza));
        else
            u.DatiAmministrativi.Aggiorna(req.CodiceFiscale, req.NumeroPatente, req.DataScadenzaPatente,
                req.Iban, req.IndirizzoResidenza);

        await _utenti.SaveChangesAsync();
        return NoContent();
    }

    [HttpGet("/api/profilo/me/veicoli")]
    public async Task<ActionResult<IReadOnlyList<VeicoloDto>>> MieiVeicoli()
    {
        var veicoli = await _veicoli.FindAsync(v => v.UtenteId == UtenteCorrenteId);
        return veicoli.Select(MappaVeicolo).ToList();
    }

    [HttpPost("/api/profilo/me/veicoli")]
    public async Task<ActionResult<VeicoloDto>> AggiungiVeicolo(VeicoloRequest req)
    {
        var u = await _utenti.Query().Include(x => x.Veicoli).FirstOrDefaultAsync(x => x.Id == UtenteCorrenteId);
        if (u is null) return NotFound();
        var v = new Veicolo(req.Targa, req.Marca, req.Modello, req.Tipo, req.Posti);
        u.AggiungiVeicolo(v);
        await _utenti.SaveChangesAsync();
        return MappaVeicolo(v);
    }

    [HttpDelete("/api/profilo/me/veicoli/{id:int}")]
    public async Task<IActionResult> RimuoviVeicolo(int id)
    {
        var v = await _veicoli.GetByIdAsync(id);
        if (v is null || v.UtenteId != UtenteCorrenteId) return NotFound();
        _veicoli.Remove(v);
        await _veicoli.SaveChangesAsync();
        return NoContent();
    }

    [AllowAnonymous]
    [HttpGet("/api/utenti/{username}")]
    public async Task<ActionResult<ProfiloPubblicoDto>> ProfiloPubblico(string username)
    {
        var u = (await _utenti.FindAsync(x => x.Username == username)).FirstOrDefault();
        return u is null
            ? NotFound()
            : new ProfiloPubblicoDto(u.Username, u.Nome, u.Biografia, u.ImmagineProfilo, u.Voto, u.NumRecensioni);
    }

    private static ProfiloPersonaleDto Mappa(Utente u) => new(
        u.Username, u.Email, u.Nome, u.Cognome, u.Biografia, u.ImmagineProfilo, u.Voto, u.NumRecensioni,
        new PreferenzeDto(u.Preferenze.Animali, u.Preferenze.Fumo, u.Preferenze.Musica),
        u.DatiAmministrativi is null
            ? null
            : new DatiAmministrativiDto(u.DatiAmministrativi.CodiceFiscale, u.DatiAmministrativi.NumeroPatente,
                u.DatiAmministrativi.DataScadenzaPatente, u.DatiAmministrativi.Iban, u.DatiAmministrativi.IndirizzoResidenza),
        u.Veicoli.Select(MappaVeicolo).ToList());

    private static VeicoloDto MappaVeicolo(Veicolo v) => new(v.Id, v.Targa, v.Marca, v.Modello, v.Tipo, v.Posti);
}
