using Api.Adapters;
using Api.Controllers;
using Api.Domain;
using Api.Domain.Eccezioni;
using Api.Dto;
using Api.Persistence;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Tests.Common;

namespace Tests.Controllers;

public class ControllerPrenotazioniTests
{
    private static async Task<(int viaggioId, int passeggeroId)> Seed(TestDb db, int posti = 3)
    {
        var conducente = new Utente("mario.rossi", "h", "m@e.com", "Mario", "Rossi");
        conducente.ImpostaDatiAmministrativi(new DatiAmministrativi("RSSMRA80A01H501U", "PAT123",
            DateOnly.FromDateTime(DateTime.UtcNow).AddYears(2), "IT60X0542811101000000123456", "Via Roma 1"));
        var ve = new Veicolo("AB123CD", "Fiat", "Panda", Tipologia.Auto, 4);
        conducente.AggiungiVeicolo(ve);
        var passeggero = new Utente("luigi.verdi", "h", "l@e.com", "Luigi", "Verdi");
        await db.Ctx.Utenti.AddRangeAsync(conducente, passeggero);
        await db.Ctx.SaveChangesAsync();

        var v = new Viaggio(conducente.Id, ve.Id, "Bologna", "Firenze", DateTime.UtcNow.AddDays(2), posti, 22m, null);
        await db.Ctx.Viaggi.AddAsync(v);
        await db.Ctx.SaveChangesAsync();
        return (v.Id, passeggero.Id);
    }

    private static ControllerPrenotazioni Crea(TestDb db, IServizioPagamento pagamento, int utenteId)
        => new ControllerPrenotazioni(new Repository<Viaggio>(db.Ctx), new Repository<Prenotazione>(db.Ctx), pagamento)
            .ConUtente(utenteId);

    [Test]
    public async Task Prenota_PagamentoOk_DecrementaPostiECreaPrenotazione()
    {
        using var db = new TestDb();
        var (vid, pid) = await Seed(db, posti: 3);
        var c = Crea(db, new SimulatorePagamenti(), pid);

        var res = await c.Prenota(vid, new CreaPrenotazioneRequest(2));

        Assert.That(res.Result, Is.InstanceOf<OkObjectResult>());
        var viaggio = await db.Ctx.Viaggi.FindAsync(vid);
        Assert.That(viaggio!.PostiDisponibili, Is.EqualTo(1));
        Assert.That(await db.Ctx.Prenotazioni.CountAsync(), Is.EqualTo(1));
    }

    [Test]
    public async Task Prenota_PagamentoFallito_NessunaPrenotazione_PostiInvariati()
    {
        using var db = new TestDb();
        var (vid, pid) = await Seed(db, posti: 3);
        var c = Crea(db, new PagamentoFallisce(), pid);

        Assert.ThrowsAsync<PagamentoFallitoException>(() => c.Prenota(vid, new CreaPrenotazioneRequest(2)));

        var viaggio = await db.Ctx.Viaggi.FindAsync(vid);
        Assert.That(viaggio!.PostiDisponibili, Is.EqualTo(3), "posti invariati");
        Assert.That(await db.Ctx.Prenotazioni.CountAsync(), Is.EqualTo(0), "nessuna prenotazione creata");
    }

    [Test]
    public async Task Prenota_TroppiPosti_BadRequest()
    {
        using var db = new TestDb();
        var (vid, pid) = await Seed(db, posti: 2);
        var c = Crea(db, new SimulatorePagamenti(), pid);

        var res = await c.Prenota(vid, new CreaPrenotazioneRequest(3));

        Assert.That(res.Result, Is.InstanceOf<BadRequestObjectResult>());
    }
}
