using Api.Domain;
using Api.Domain.Eccezioni;

namespace Tests.Domain;

public class RecensioneTests
{
    [Test]
    public void Costruttore_VotoFuoriRange_Lancia()
    {
        Assert.Throws<VotoNonValidoException>(() => new Recensione(1, 1, 2, 0, null, DateTime.UtcNow));
        Assert.Throws<VotoNonValidoException>(() => new Recensione(1, 1, 2, 6, null, DateTime.UtcNow));
    }

    [Test]
    public void Modifica_VotoFuoriRange_Lancia()
    {
        var r = new Recensione(1, 1, 2, 3, null, DateTime.UtcNow);
        Assert.Throws<VotoNonValidoException>(() => r.Modifica(0, null));
    }

    [Test]
    public void Costruttore_VotoValido_AssegnaCampi()
    {
        var r = new Recensione(1, 1, 2, 4, "buono", DateTime.UtcNow);
        Assert.Multiple(() =>
        {
            Assert.That(r.Voto, Is.EqualTo(4));
            Assert.That(r.Commento, Is.EqualTo("buono"));
        });
    }
}
