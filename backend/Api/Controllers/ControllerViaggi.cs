using Api.Adapters;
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
    private readonly IRepository<Prenotazione> _prenotazioni;
    private readonly IServizioPagamento _pagamento;
    private readonly IRepository<PreferenzeViaggio> _preferenze;

    public ControllerViaggi(IRepository<Viaggio> viaggi, IRepository<Utente> utenti, IRepository<Veicolo> veicoli,
        IRepository<Prenotazione> prenotazioni, IServizioPagamento pagamento, IRepository<PreferenzeViaggio> preferenze)
    {
        _viaggi = viaggi;
        _utenti = utenti;
        _veicoli = veicoli;
        _prenotazioni = prenotazioni;
        _pagamento = pagamento;
        _preferenze = preferenze;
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
        return Ok(await Proietta(_viaggi.Query().Where(v => v.Id == viaggio.Id)).FirstAsync());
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

        return await Proietta(q.OrderBy(v => v.DataOraPartenza)).ToListAsync();
    }

    [AllowAnonymous]
    [HttpGet("{id:int}")]
    public async Task<ActionResult<ViaggioDto>> Dettaglio(int id)
    {
        var dto = await Proietta(_viaggi.Query().Where(v => v.Id == id)).FirstOrDefaultAsync();
        return dto is null ? NotFound() : dto;
    }

    [HttpGet("miei")]
    public async Task<ActionResult<IReadOnlyList<ViaggioDto>>> Miei()
    {
        var uid = UtenteCorrenteId;
        return await Proietta(_viaggi.Query()
            .Where(v => v.ConducenteId == uid)
            .OrderByDescending(v => v.DataOraPartenza)).ToListAsync();
    }

    [HttpPut("{id:int}")]
    public async Task<IActionResult> Modifica(int id, ModificaViaggioRequest req)
    {
        var viaggio = await _viaggi.GetByIdAsync(id);
        if (viaggio is null) return NotFound();
        if (viaggio.ConducenteId != UtenteCorrenteId)
            return StatusCode(StatusCodes.Status403Forbidden, "Solo il conducente può modificare il viaggio.");

        var partenzaUtc = ToUtc(req.DataOraPartenza);
        if (partenzaUtc <= DateTime.UtcNow) return BadRequest("La data di partenza deve essere futura.");
        if (req.Prezzo < 0) return BadRequest("Il prezzo non può essere negativo.");

        var prezzoFinale = Math.Round(req.Prezzo * (1 + QuotaPiattaforma), 2, MidpointRounding.AwayFromZero);
        viaggio.Modifica(partenzaUtc, prezzoFinale, req.InformazioniAggiuntive); // solo se PROGRAMMATO
        await _viaggi.SaveChangesAsync();
        return NoContent();
    }

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Annulla(int id)
    {
        var viaggio = await _viaggi.GetByIdAsync(id);
        if (viaggio is null) return NotFound();
        if (viaggio.ConducenteId != UtenteCorrenteId)
            return StatusCode(StatusCodes.Status403Forbidden, "Solo il conducente può annullare il viaggio.");

        viaggio.Annulla(); // solo se PROGRAMMATO

        // Cascata: rimborso simulato e rimozione delle prenotazioni associate, in un'unica SaveChanges.
        var prenotazioni = await _prenotazioni.FindAsync(p => p.ViaggioId == viaggio.Id);
        foreach (var p in prenotazioni)
        {
            await _pagamento.RimborsaAsync(p.IdTransazione);
            _prenotazioni.Remove(p);
        }
        await _viaggi.SaveChangesAsync();
        return NoContent();
    }

    // Proietta un viaggio sul DTO completo (conducente, veicolo, preferenze) con un'unica query.
    private IQueryable<ViaggioDto> Proietta(IQueryable<Viaggio> q) =>
        from v in q
        join u in _utenti.Query() on v.ConducenteId equals u.Id
        join ve in _veicoli.Query() on v.VeicoloId equals ve.Id
        join pr in _preferenze.Query() on v.ConducenteId equals pr.UtenteId
        select new ViaggioDto(v.Id, v.LuogoPartenza, v.LuogoArrivo, v.DataOraPartenza, v.PostiTotali,
            v.PostiDisponibili, v.Prezzo, v.InformazioniAggiuntive, v.Stato, v.ConducenteId, v.VeicoloId,
            u.Username, u.Voto, ve.Marca, ve.Modello, ve.Tipo, pr.Animali, pr.Fumo, pr.Musica);

    private static DateTime ToUtc(DateTime dt) => dt.Kind switch
    {
        DateTimeKind.Utc => dt,
        DateTimeKind.Local => dt.ToUniversalTime(),
        _ => DateTime.SpecifyKind(dt, DateTimeKind.Utc)
    };
}
