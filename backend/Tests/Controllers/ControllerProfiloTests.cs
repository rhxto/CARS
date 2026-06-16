using System.Security.Claims;
using Api.Controllers;
using Api.Domain;
using Api.Dto;
using Api.Persistence;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Tests.Common;

namespace Tests.Controllers;

public class ControllerProfiloTests
{
    private static async Task<int> SeedUtente(TestDb db)
    {
        var u = new Utente("mario.rossi", "h", "m@e.com", "Mario", "Rossi");
        await db.Ctx.Utenti.AddAsync(u);
        await db.Ctx.SaveChangesAsync();
        return u.Id;
    }

    private static ControllerProfilo CreaController(TestDb db, int utenteId)
    {
        var c = new ControllerProfilo(new Repository<Utente>(db.Ctx), new Repository<Veicolo>(db.Ctx));
        var principal = new ClaimsPrincipal(new ClaimsIdentity(new[] { new Claim("sub", utenteId.ToString()) }, "test"));
        c.ControllerContext = new ControllerContext { HttpContext = new DefaultHttpContext { User = principal } };
        return c;
    }

    [Test]
    public async Task AggiornaPreferenze_PersisteIValori()
    {
        using var db = new TestDb();
        var id = await SeedUtente(db);
        var c = CreaController(db, id);

        var res = await c.AggiornaPreferenze(new PreferenzeDto(Animali: true, Fumo: false, Musica: true));

        Assert.That(res, Is.InstanceOf<NoContentResult>());
        var pref = (await db.Ctx.Utenti.Include(u => u.Preferenze).FirstAsync(u => u.Id == id)).Preferenze;
        Assert.Multiple(() =>
        {
            Assert.That(pref.Animali, Is.True);
            Assert.That(pref.Musica, Is.True);
        });
    }

    [Test]
    public async Task AggiungiVeicolo_ConsenteMoltiVeicoli_RelazioneUnoAMolti()
    {
        using var db = new TestDb();
        var id = await SeedUtente(db);
        var c = CreaController(db, id);

        await c.AggiungiVeicolo(new VeicoloRequest("AB123CD", "Fiat", "Panda", Tipologia.Auto, 4));
        await c.AggiungiVeicolo(new VeicoloRequest("EF456GH", "Ford", "Transit", Tipologia.Furgone, 3));

        var veicoli = await db.Ctx.Veicoli.Where(v => v.UtenteId == id).ToListAsync();
        Assert.That(veicoli, Has.Count.EqualTo(2));
    }

    [Test]
    public async Task AggiornaDatiAmministrativi_PatenteScaduta_BadRequest()
    {
        using var db = new TestDb();
        var id = await SeedUtente(db);
        var c = CreaController(db, id);

        var ieri = DateOnly.FromDateTime(DateTime.UtcNow).AddDays(-1);
        var res = await c.AggiornaDatiAmministrativi(
            new DatiAmministrativiDto("RSSMRA80A01H501U", "PAT123", ieri, "IT60X0542811101000000123456", "Via Roma 1"));

        Assert.That(res, Is.InstanceOf<BadRequestObjectResult>());
    }
}
