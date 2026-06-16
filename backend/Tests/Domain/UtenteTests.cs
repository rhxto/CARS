using Api.Domain;

namespace Tests.Domain;

public class UtenteTests
{
    [Test]
    public void Costruttore_AssegnaICampiPrincipali_ESenzaLockout()
    {
        var u = new Utente("mario.rossi", "hash", "mario@example.com", "Mario", "Rossi");

        Assert.Multiple(() =>
        {
            Assert.That(u.Username, Is.EqualTo("mario.rossi"));
            Assert.That(u.Email, Is.EqualTo("mario@example.com"));
            Assert.That(u.Nome, Is.EqualTo("Mario"));
            Assert.That(u.Cognome, Is.EqualTo("Rossi"));
            Assert.That(u.TentativiFalliti, Is.EqualTo(0));
            Assert.That(u.BloccatoFinoA, Is.Null);
        });
    }
}
