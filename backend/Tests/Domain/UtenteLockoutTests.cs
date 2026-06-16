using Api.Domain;

namespace Tests.Domain;

public class UtenteLockoutTests
{
    private static readonly DateTime Now = new(2026, 6, 16, 12, 0, 0, DateTimeKind.Utc);

    [Test]
    public void TreLoginFalliti_BloccanoLAccount()
    {
        var u = new Utente("a.b", "h", "e@e.com", "A", "B");

        for (int i = 0; i < 3; i++)
            u.RegistraLoginFallito(3, TimeSpan.FromMinutes(15), Now);

        Assert.That(u.IsBloccato(Now), Is.True);
        Assert.That(u.IsBloccato(Now.AddMinutes(16)), Is.False, "il blocco deve scadere");
    }

    [Test]
    public void LoginRiuscito_AzzeraTentativiESblocca()
    {
        var u = new Utente("a.b", "h", "e@e.com", "A", "B");
        u.RegistraLoginFallito(3, TimeSpan.FromMinutes(15), Now);

        u.RegistraLoginRiuscito();

        Assert.That(u.IsBloccato(Now), Is.False);
    }
}
