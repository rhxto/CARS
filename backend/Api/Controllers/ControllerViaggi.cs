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

    public ControllerViaggi(IRepository<Viaggio> viaggi, IRepository<Utente> utenti)
    {
        _viaggi = viaggi;
        _utenti = utenti;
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
