using Api.Adapters;
using Api.Controllers;
using Api.Domain;
using Api.Dto;
using Api.Persistence;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Tests.Common;

namespace Tests.Controllers;

public class ControllerViaggiTests
{
    private static ControllerViaggi Crea(TestDb db, int utenteId)
        => new ControllerViaggi(new Repository<Viaggio>(db.Ctx), new Repository<Utente>(db.Ctx),
            new Repository<Veicolo>(db.Ctx), new Repository<Prenotazione>(db.Ctx), new SimulatorePagamenti(),
            new Repository<PreferenzeViaggio>(db.Ctx))
            .ConUtente(utenteId);

    private static async Task<(int utenteId, int veicoloId)> SeedConducente(TestDb db)
    {
        var u = new Utente("mario.rossi", "h", "m@e.com", "Mario", "Rossi");
        u.ImpostaDatiAmministrativi(new DatiAmministrativi("RSSMRA80A01H501U", "PAT123",
            DateOnly.FromDateTime(DateTime.UtcNow).AddYears(2), "IT60X0542811101000000123456", "Via Roma 1"));
        var v = new Veicolo("AB123CD", "Fiat", "Panda", Tipologia.Auto, 4);
        u.AggiungiVeicolo(v);
        await db.Ctx.Utenti.AddAsync(u);
        await db.Ctx.SaveChangesAsync();
        return (u.Id, v.Id);
    }

    [Test]
    public async Task Crea_ApplicaQuotaPiattaforma()
    {
        using var db = new TestDb();
        var (uid, vid) = await SeedConducente(db);
        var c = Crea(db, uid);

        var res = await c.Crea(new CreaViaggioRequest(vid, "Bologna", "Firenze",
            DateTime.UtcNow.AddDays(3), 3, 20.00m, null));

        var ok = res.Result as OkObjectResult;
        Assert.That(ok, Is.Not.Null);
        var dto = ok!.Value as ViaggioDto;
        Assert.That(dto!.Prezzo, Is.EqualTo(22.00m)); // 20 + 10%
    }

    [Test]
    public async Task Crea_NonConducente_Forbidden()
    {
        using var db = new TestDb();
        var u = new Utente("nuovo.utente", "h", "n@e.com", "Nuovo", "Utente"); // niente dati/veicoli
        await db.Ctx.Utenti.AddAsync(u);
        await db.Ctx.SaveChangesAsync();
        var c = Crea(db, u.Id);

        var res = await c.Crea(new CreaViaggioRequest(1, "Bologna", "Firenze",
            DateTime.UtcNow.AddDays(3), 3, 20m, null));

        var obj = res.Result as ObjectResult;
        Assert.That(obj!.StatusCode, Is.EqualTo(StatusCodes.Status403Forbidden));
    }
}
