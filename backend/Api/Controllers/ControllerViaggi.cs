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
[Route("api/viaggi")]
public class ControllerViaggi : ControllerBase
{
    private const decimal QuotaPiattaforma = 0.10m; // R16N

    private readonly IRepository<Viaggio> _viaggi;
    private readonly IRepository<Utente> _utenti;
    private readonly IRepository<Veicolo> _veicoli;

    public ControllerViaggi(IRepository<Viaggio> viaggi, IRepository<Utente> utenti, IRepository<Veicolo> veicoli)
    {
        _viaggi = viaggi;
        _utenti = utenti;
        _veicoli = veicoli;
    }

    private int UtenteCorrenteId => int.Parse(User.FindFirst("sub")!.Value);

    [HttpPost]
    public async Task<ActionResult<ViaggioDto>> Crea(CreaViaggioRequest req)
    {
        var conducente = await _utenti.Query()
            .Include(u => u.DatiAmministrativi)
            .Include(u => u.Veicoli)
            .FirstOrDefaultAsync(u => u.Id == UtenteCorrenteId);
        if (conducente is null) return NotFound();

        if (!conducente.PuoGuidare)
            return StatusCode(StatusCodes.Status403Forbidden,
                "Per pubblicare un viaggio servono dati amministrativi e almeno un veicolo.");

        var veicolo = conducente.Veicoli.FirstOrDefault(v => v.Id == req.VeicoloId);
        if (veicolo is null) return BadRequest("Veicolo non valido.");

        var partenzaUtc = ToUtc(req.DataOraPartenza);
        if (partenzaUtc <= DateTime.UtcNow) return BadRequest("La data di partenza deve essere futura.");
        if (req.Posti < 1 || req.Posti > veicolo.Posti) return BadRequest($"Posti non validi (1..{veicolo.Posti}).");
        if (req.Prezzo < 0) return BadRequest("Il prezzo non può essere negativo.");

        var prezzoFinale = Math.Round(req.Prezzo * (1 + QuotaPiattaforma), 2, MidpointRounding.AwayFromZero);
        var viaggio = new Viaggio(conducente.Id, veicolo.Id, req.LuogoPartenza, req.LuogoArrivo,
            partenzaUtc, req.Posti, prezzoFinale, req.InformazioniAggiuntive);

        await _viaggi.AddAsync(viaggio);
        await _viaggi.SaveChangesAsync();
        return Ok(Mappa(viaggio));
    }

    /// <summary>Ricerca dei viaggi PROGRAMMATI con posti disponibili. Accessibile anche ai visitatori.</summary>
    [AllowAnonymous]
    [HttpGet]
    public async Task<ActionResult<IReadOnlyList<ViaggioDto>>> Cerca([FromQuery] FiltriRicercaViaggi filtro)
    {
        var q = _viaggi.Query().Where(v => v.Stato == StatoViaggio.Programmato && v.PostiDisponibili > 0);

        if (!string.IsNullOrWhiteSpace(filtro.LuogoPartenza))
        {
            var lp = filtro.LuogoPartenza.ToLower();
            q = q.Where(v => v.LuogoPartenza.ToLower().Contains(lp));
        }
        if (!string.IsNullOrWhiteSpace(filtro.LuogoArrivo))
        {
            var la = filtro.LuogoArrivo.ToLower();
            q = q.Where(v => v.LuogoArrivo.ToLower().Contains(la));
        }
        if (filtro.PostiMinimi is { } pm) q = q.Where(v => v.PostiDisponibili >= pm);
        if (filtro.PrezzoMin is { } min) q = q.Where(v => v.Prezzo >= min);
        if (filtro.PrezzoMax is { } max) q = q.Where(v => v.Prezzo <= max);
        if (filtro.Data is { } data)
        {
            var inizio = data.ToDateTime(TimeOnly.MinValue, DateTimeKind.Utc);
            var fine = inizio.AddDays(1);
            q = q.Where(v => v.DataOraPartenza >= inizio && v.DataOraPartenza < fine);
        }
        if (filtro.TipoVettura is { } tipo)
            q = q.Where(v => _veicoli.Query().Any(ve => ve.Id == v.VeicoloId && ve.Tipo == tipo));

        var risultati = await q.OrderBy(v => v.DataOraPartenza).ToListAsync();
        return risultati.Select(Mappa).ToList();
    }

    internal static ViaggioDto Mappa(Viaggio v) => new(
        v.Id, v.LuogoPartenza, v.LuogoArrivo, v.DataOraPartenza, v.PostiTotali, v.PostiDisponibili,
        v.Prezzo, v.InformazioniAggiuntive, v.Stato, v.ConducenteId, v.VeicoloId);

    private static DateTime ToUtc(DateTime dt) => dt.Kind switch
    {
        DateTimeKind.Utc => dt,
        DateTimeKind.Local => dt.ToUniversalTime(),
        _ => DateTime.SpecifyKind(dt, DateTimeKind.Utc)
    };
}
