using Api.Domain;
using Api.Domain.Eccezioni;

namespace Tests.Domain;

public class ViaggioTests
{
    private static Viaggio NuovoViaggio(int posti = 3) => new(
        conducenteId: 1, veicoloId: 1, "Bologna", "Firenze",
        DateTime.UtcNow.AddDays(2), posti, 20m, null);

    [Test]
    public void Annulla_QuandoNonProgrammato_Lancia()
    {
        var v = NuovoViaggio();
        v.Avvia(); // -> InCorso
        Assert.Throws<StatoViaggioNonValidoException>(() => v.Annulla());
    }

    [Test]
    public void DecrementaPosti_OltreDisponibili_Lancia()
    {
        var v = NuovoViaggio(posti: 2);
        Assert.Throws<PostiNonDisponibiliException>(() => v.DecrementaPosti(3));
    }

    [Test]
    public void DecrementaPosti_RiduceIDisponibili()
    {
        var v = NuovoViaggio(posti: 3);
        v.DecrementaPosti(2);
        Assert.That(v.PostiDisponibili, Is.EqualTo(1));
    }

    [Test]
    public void TransizioniDiStato_ProgrammatoInCorsoCompletato()
    {
        var v = NuovoViaggio();
        Assert.That(v.Stato, Is.EqualTo(StatoViaggio.Programmato));
        v.Avvia();
        Assert.That(v.Stato, Is.EqualTo(StatoViaggio.InCorso));
        v.Completa();
        Assert.That(v.Stato, Is.EqualTo(StatoViaggio.Completato));
    }

    [Test]
    public void Completa_QuandoProgrammato_Lancia()
    {
        var v = NuovoViaggio();
        Assert.Throws<StatoViaggioNonValidoException>(() => v.Completa());
    }
}
