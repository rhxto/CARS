using Api.Adapters;
using Api.Controllers;
using Api.Domain;
using Api.Dto;
using Api.Persistence;
using Tests.Common;

namespace Tests.Controllers;

public class ControllerRicercaViaggiTests
{
    private static ControllerViaggi Crea(TestDb db)
        => new(new Repository<Viaggio>(db.Ctx), new Repository<Utente>(db.Ctx), new Repository<Veicolo>(db.Ctx),
            new Repository<Prenotazione>(db.Ctx), new SimulatorePagamenti(), new Repository<PreferenzeViaggio>(db.Ctx));

    private static async Task SeedViaggi(TestDb db)
    {
        var u = new Utente("mario.rossi", "h", "m@e.com", "Mario", "Rossi");
        u.ImpostaDatiAmministrativi(new DatiAmministrativi("RSSMRA80A01H501U", "PAT123",
            DateOnly.FromDateTime(DateTime.UtcNow).AddYears(2), "IT60X0542811101000000123456", "Via Roma 1"));
        var ve = new Veicolo("AB123CD", "Fiat", "Panda", Tipologia.Auto, 4);
        u.AggiungiVeicolo(ve);
        await db.Ctx.Utenti.AddAsync(u);
        await db.Ctx.SaveChangesAsync();

        var programmato = new Viaggio(u.Id, ve.Id, "Bologna", "Firenze", DateTime.UtcNow.AddDays(2), 3, 22m, null);
        var annullato = new Viaggio(u.Id, ve.Id, "Bologna", "Roma", DateTime.UtcNow.AddDays(3), 3, 33m, null);
        annullato.Annulla();
        var completato = new Viaggio(u.Id, ve.Id, "Torino", "Milano", DateTime.UtcNow.AddDays(4), 3, 18m, null);
        completato.Avvia();
        completato.Completa();
        await db.Ctx.Viaggi.AddRangeAsync(programmato, annullato, completato);
        await db.Ctx.SaveChangesAsync();
    }

    private static FiltriRicercaViaggi Filtro(string? partenza = null)
        => new(partenza, null, null, null, null, null, null);

    [Test]
    public async Task Cerca_RitornaSoloProgrammatiConPosti()
    {
        using var db = new TestDb();
        await SeedViaggi(db);

        var res = await Crea(db).Cerca(Filtro());

        Assert.That(res.Value, Has.Count.EqualTo(1));
        Assert.That(res.Value![0].LuogoArrivo, Is.EqualTo("Firenze"));
    }

    [Test]
    public async Task Cerca_FiltraPerLuogoPartenza()
    {
        using var db = new TestDb();
        await SeedViaggi(db);

        var bologna = await Crea(db).Cerca(Filtro("bologna"));
        Assert.That(bologna.Value, Has.Count.EqualTo(1), "solo il programmato (l'annullato è escluso)");

        var torino = await Crea(db).Cerca(Filtro("torino"));
        Assert.That(torino.Value, Is.Empty, "il viaggio Torino->Milano è completato");
    }
}
