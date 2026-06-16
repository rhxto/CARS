using Api.Auth;
using Api.Controllers;
using Api.Domain;
using Api.Dto;
using Api.Persistence;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Tests.Common;

namespace Tests.Controllers;

public class ControllerAutenticazioneTests
{
    private static ControllerAutenticazione CreaController(TestDb db)
    {
        var repo = new Repository<Utente>(db.Ctx);
        var hasher = new HasherPassword();
        var token = new GeneratoreToken(new OpzioniJwt { Key = "test-key-test-key-test-key-test-key-123456" });
        return new ControllerAutenticazione(repo, hasher, token);
    }

    private static RegistrazioneRequest Reg(string username = "mario.rossi", string pwd = "Password!1")
        => new(username, pwd, "mario@example.com", "Mario", "Rossi");

    [Test]
    public async Task Registra_PoiLogin_RestituisceToken()
    {
        using var db = new TestDb();
        var c = CreaController(db);

        var reg = await c.Registra(Reg());
        Assert.That(reg.Result, Is.InstanceOf<OkObjectResult>());

        var login = await c.Login(new LoginRequest("mario.rossi", "Password!1"));
        var ok = login.Result as OkObjectResult;
        Assert.That(ok, Is.Not.Null);
        Assert.That((ok!.Value as TokenResponse)!.Token, Is.Not.Empty);
    }

    [Test]
    public async Task Registra_UsernameDuplicato_Conflict()
    {
        using var db = new TestDb();
        var c = CreaController(db);
        await c.Registra(Reg());

        var dup = await c.Registra(Reg(username: "mario.rossi"));

        Assert.That(dup.Result, Is.InstanceOf<ConflictObjectResult>());
    }

    [Test]
    public async Task Registra_PasswordDebole_BadRequest()
    {
        using var db = new TestDb();
        var c = CreaController(db);

        var r = await c.Registra(Reg(pwd: "debole"));

        Assert.That(r.Result, Is.InstanceOf<BadRequestObjectResult>());
    }

    [Test]
    public async Task Login_TreTentativiFalliti_BloccaAccount()
    {
        using var db = new TestDb();
        var c = CreaController(db);
        await c.Registra(Reg());

        for (int i = 0; i < 3; i++)
        {
            var bad = await c.Login(new LoginRequest("mario.rossi", "Sbagliata!1"));
            Assert.That(bad.Result, Is.InstanceOf<UnauthorizedObjectResult>());
        }

        // Anche con la password corretta l'account è ora bloccato.
        var locked = await c.Login(new LoginRequest("mario.rossi", "Password!1"));
        var obj = locked.Result as ObjectResult;
        Assert.That(obj!.StatusCode, Is.EqualTo(StatusCodes.Status423Locked));
    }
}
