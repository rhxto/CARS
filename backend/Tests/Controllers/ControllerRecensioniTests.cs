using Api.Controllers;
using Api.Domain;
using Api.Dto;
using Api.Persistence;
using Microsoft.AspNetCore.Mvc;
using Tests.Common;

namespace Tests.Controllers;

public class ControllerRecensioniTests
{
    private static ControllerRecensioni Crea(TestDb db, int utenteId)
        => new ControllerRecensioni(new Repository<Recensione>(db.Ctx), new Repository<Viaggio>(db.Ctx),
            new Repository<Prenotazione>(db.Ctx), new Repository<Utente>(db.Ctx)).ConUtente(utenteId);

    private static async Task<(int viaggioId, int conducenteId, string conducenteUsername, int passeggeroId)>
        Seed(TestDb db, bool completato)
    {
        var conducente = new Utente("mario.rossi", "h", "m@e.com", "Mario", "Rossi");
        conducente.ImpostaDatiAmministrativi(new DatiAmministrativi("RSSMRA80A01H501U", "PAT123",
            DateOnly.FromDateTime(DateTime.UtcNow).AddYears(2), "IT60X0542811101000000123456", "Via Roma 1"));
        var ve = new Veicolo("AB123CD", "Fiat", "Panda", Tipologia.Auto, 4);
        conducente.AggiungiVeicolo(ve);
        var passeggero = new Utente("luigi.verdi", "h", "l@e.com", "Luigi", "Verdi");
        await db.Ctx.Utenti.AddRangeAsync(conducente, passeggero);
        await db.Ctx.SaveChangesAsync();

        var v = new Viaggio(conducente.Id, ve.Id, "Bologna", "Firenze", DateTime.UtcNow.AddDays(1), 3, 22m, null);
        if (completato) { v.Avvia(); v.Completa(); }
        await db.Ctx.Viaggi.AddAsync(v);
        await db.Ctx.SaveChangesAsync();
        await db.Ctx.Prenotazioni.AddAsync(new Prenotazione(v.Id, passeggero.Id, 1, "SIM-abc", DateTime.UtcNow));
        await db.Ctx.SaveChangesAsync();

        return (v.Id, conducente.Id, conducente.Username, passeggero.Id);
    }

    [Test]
    public async Task Crea_SuViaggioCompletatoCondiviso_AggiornaValutazione()
    {
        using var db = new TestDb();
        var (vid, conducenteId, conducenteUsername, passeggeroId) = await Seed(db, completato: true);
        var c = Crea(db, passeggeroId);

        var res = await c.Crea(new CreaRecensioneRequest(vid, conducenteUsername, 5, "Ottimo viaggio"));

        Assert.That(res.Result, Is.InstanceOf<OkObjectResult>());
        var conducente = await db.Ctx.Utenti.FindAsync(conducenteId);
        Assert.Multiple(() =>
        {
            Assert.That(conducente!.NumRecensioni, Is.EqualTo(1));
            Assert.That(conducente.Voto, Is.EqualTo(5.0));
        });
    }

    [Test]
    public async Task Crea_SuViaggioNonCompletato_BadRequest()
    {
        using var db = new TestDb();
        var (vid, _, conducenteUsername, passeggeroId) = await Seed(db, completato: false);
        var c = Crea(db, passeggeroId);

        var res = await c.Crea(new CreaRecensioneRequest(vid, conducenteUsername, 5, null));

        Assert.That(res.Result, Is.InstanceOf<BadRequestObjectResult>());
    }
}
