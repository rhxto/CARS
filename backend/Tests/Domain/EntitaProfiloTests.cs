using Api.Domain;

namespace Tests.Domain;

public class EntitaProfiloTests
{
    [Test]
    public void PreferenzeViaggio_Default_TuttoFalso()
    {
        var p = new PreferenzeViaggio();
        Assert.That(p.Animali || p.Fumo || p.Musica, Is.False);
    }

    [Test]
    public void PreferenzeViaggio_Aggiorna_ImpostaIValori()
    {
        var p = new PreferenzeViaggio();
        p.Aggiorna(animali: true, fumo: false, musica: true);
        Assert.Multiple(() =>
        {
            Assert.That(p.Animali, Is.True);
            Assert.That(p.Fumo, Is.False);
            Assert.That(p.Musica, Is.True);
        });
    }

    [Test]
    public void Veicolo_Costruttore_AssegnaCampi()
    {
        var v = new Veicolo("AB123CD", "Fiat", "Panda", Tipologia.Auto, 4);
        Assert.Multiple(() =>
        {
            Assert.That(v.Targa, Is.EqualTo("AB123CD"));
            Assert.That(v.Tipo, Is.EqualTo(Tipologia.Auto));
            Assert.That(v.Posti, Is.EqualTo(4));
        });
    }

    [Test]
    public void Utente_PuoGuidare_SoloConDatiAmministrativiEAlmenoUnVeicolo()
    {
        var u = new Utente("a.b", "h", "e@e.com", "A", "B");
        Assert.That(u.PuoGuidare, Is.False);

        u.ImpostaDatiAmministrativi(new DatiAmministrativi("CF", "PAT",
            DateOnly.FromDateTime(DateTime.UtcNow).AddYears(2), "IT60X", "Via Roma 1"));
        Assert.That(u.PuoGuidare, Is.False, "servono anche i veicoli");

        u.AggiungiVeicolo(new Veicolo("AB123CD", "Fiat", "Panda", Tipologia.Auto, 4));
        Assert.That(u.PuoGuidare, Is.True);
    }
}
