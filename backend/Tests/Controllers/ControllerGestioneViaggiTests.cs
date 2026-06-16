using Api.Adapters;
using Api.Controllers;
using Api.Domain;
using Api.Dto;
using Api.Persistence;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Tests.Common;

namespace Tests.Controllers;

public class ControllerGestioneViaggiTests
{
    private static ControllerViaggi Crea(TestDb db, int utenteId)
        => new ControllerViaggi(new Repository<Viaggio>(db.Ctx), new Repository<Utente>(db.Ctx),
            new Repository<Veicolo>(db.Ctx), new Repository<Prenotazione>(db.Ctx), new SimulatorePagamenti(),
            new Repository<PreferenzeViaggio>(db.Ctx))
            .ConUtente(utenteId);

    private static async Task<(int viaggioId, int conducenteId, int passeggeroId)> SeedConPrenotazione(TestDb db)
    {
        var conducente = new Utente("mario.rossi", "h", "m@e.com", "Mario", "Rossi");
        conducente.ImpostaDatiAmministrativi(new DatiAmministrativi("RSSMRA80A01H501U", "PAT123",
            DateOnly.FromDateTime(DateTime.UtcNow).AddYears(2), "IT60X0542811101000000123456", "Via Roma 1"));
        var ve = new Veicolo("AB123CD", "Fiat", "Panda", Tipologia.Auto, 4);
        conducente.AggiungiVeicolo(ve);
        var passeggero = new Utente("luigi.verdi", "h", "l@e.com", "Luigi", "Verdi");
        await db.Ctx.Utenti.AddRangeAsync(conducente, passeggero);
        await db.Ctx.SaveChangesAsync();

        var v = new Viaggio(conducente.Id, ve.Id, "Bologna", "Firenze", DateTime.UtcNow.AddDays(2), 3, 22m, null);
        await db.Ctx.Viaggi.AddAsync(v);
        await db.Ctx.SaveChangesAsync();

        await db.Ctx.Prenotazioni.AddAsync(new Prenotazione(v.Id, passeggero.Id, 1, "SIM-abc", DateTime.UtcNow));
        await db.Ctx.SaveChangesAsync();

        return (v.Id, conducente.Id, passeggero.Id);
    }

    [Test]
    public async Task Annulla_DalConducente_AnnullaConCascataSullePrenotazioni()
    {
        using var db = new TestDb();
        var (vid, conducenteId, _) = await SeedConPrenotazione(db);
        var c = Crea(db, conducenteId);

        var res = await c.Annulla(vid);

        Assert.That(res, Is.InstanceOf<NoContentResult>());
        var viaggio = await db.Ctx.Viaggi.FindAsync(vid);
        Assert.That(viaggio!.Stato, Is.EqualTo(StatoViaggio.Annullato));
        Assert.That(await db.Ctx.Prenotazioni.CountAsync(p => p.ViaggioId == vid), Is.EqualTo(0),
            "le prenotazioni associate vengono rimborsate e rimosse");
    }

    [Test]
    public async Task Annulla_NonConducente_Forbidden()
    {
        using var db = new TestDb();
        var (vid, _, passeggeroId) = await SeedConPrenotazione(db);
        var c = Crea(db, passeggeroId);

        var res = await c.Annulla(vid);

        Assert.That((res as ObjectResult)!.StatusCode, Is.EqualTo(StatusCodes.Status403Forbidden));
    }

    [Test]
    public async Task Modifica_DalConducente_AggiornaPrezzoConQuota()
    {
        using var db = new TestDb();
        var (vid, conducenteId, _) = await SeedConPrenotazione(db);
        var c = Crea(db, conducenteId);

        var res = await c.Modifica(vid, new ModificaViaggioRequest(DateTime.UtcNow.AddDays(5), 30m, "nuove info"));

        Assert.That(res, Is.InstanceOf<NoContentResult>());
        var viaggio = await db.Ctx.Viaggi.FindAsync(vid);
        Assert.That(viaggio!.Prezzo, Is.EqualTo(33.00m)); // 30 + 10%
    }
}
