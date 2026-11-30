using PreEchivalare.Models;
using PreEchivalare.Services;
using Xunit;

namespace PreEchivalare.Tests;

public class VerificareCrediteTests
{
    private static LinieEchivalare L(string upt, decimal? cUpt, string gazda, decimal? cGazda) =>
        new() { DisciplinaUpt = upt, CrediteUpt = cUpt, DisciplinaGazda = gazda, CrediteGazda = cGazda };

    [Fact]
    public void CrediteEgale_EsteAcoperit()
    {
        var r = VerificareCredite.Verifica(new[] { L("A", 5, "X", 5) });
        Assert.Single(r);
        Assert.True(r[0].Acoperit);
    }

    [Fact]
    public void CrediteGazdaMaiMari_EsteAcoperit()
    {
        var r = VerificareCredite.Verifica(new[] { L("A", 5, "X", 6) });
        Assert.True(r[0].Acoperit);
    }

    [Fact]
    public void CrediteGazdaMaiMici_NuEsteAcoperit()
    {
        var r = VerificareCredite.Verifica(new[] { L("A", 5, "X", 4) });
        Assert.False(r[0].Acoperit);
    }

    [Fact]
    public void DouaDisciplineUptLaOGazda_SeSumeazaCreditele()
    {
        var linii = new[]
        {
            L("A", 5, "X", 9),
            L("B", 4, "X", null) // continuare fără credite gazdă
        };
        var r = VerificareCredite.Verifica(linii);
        Assert.Single(r);
        Assert.Equal(9m, r[0].CrediteUpt);
        Assert.Equal(9m, r[0].CrediteGazda);
        Assert.True(r[0].Acoperit);
    }

    [Fact]
    public void DouaDisciplineUptLaOGazda_Insuficient()
    {
        var linii = new[] { L("A", 5, "X", 8), L("B", 4, "X", null) };
        Assert.False(VerificareCredite.EsteValida(linii));
    }

    [Fact]
    public void DouaDisciplineGazdaLaOUpt_SeSumeazaCreditele()
    {
        var linii = new[]
        {
            L("A", 10, "X", 5),
            L("", null, "Y", 5)   // continuare fără credite UPT
        };
        var r = VerificareCredite.Verifica(linii);
        Assert.Single(r);
        Assert.True(r[0].Acoperit);
    }

    [Fact]
    public void LinieNouaCuAmbeleCredite_PornesteGrupNou()
    {
        var linii = new[] { L("A", 5, "X", 5), L("B", 6, "Y", 3) };
        var r = VerificareCredite.Verifica(linii);
        Assert.Equal(2, r.Count);
        Assert.True(r[0].Acoperit);
        Assert.False(r[1].Acoperit);
    }
}
