using PreEchivalare.Models;

namespace PreEchivalare.Services;

/// <summary>Rezultatul verificării pentru un grup de linii echivalate împreună.</summary>
public sealed record RezultatGrup(int NrStart, int NrEnd, decimal CrediteUpt, decimal CrediteGazda)
{
    /// <summary>Creditele UPT trebuie acoperite (&lt;=) de creditele universității gazdă.</summary>
    public bool Acoperit => CrediteGazda >= CrediteUpt;

    public string Linii => NrStart == NrEnd ? $"{NrStart}" : $"{NrStart}-{NrEnd}";
}

public static class VerificareCredite
{
    /// <summary>
    /// Împarte liniile în grupuri și compară creditele UPT cu cele ale universității gazdă.
    /// O linie la care lipsesc creditele de pe una dintre părți (UPT sau gazdă)
    /// este considerată continuare a grupului precedent (ex.: aceeași disciplină gazdă
    /// apare pe încă o linie fără a mai copia numărul de credite).
    /// </summary>
    public static List<RezultatGrup> Verifica(IReadOnlyList<LinieEchivalare> linii)
    {
        var grupuri = new List<List<int>>();

        for (int i = 0; i < linii.Count; i++)
        {
            var l = linii[i];
            bool continuare = grupuri.Count > 0 && (l.CrediteUpt is null || l.CrediteGazda is null);
            if (!continuare)
                grupuri.Add(new List<int>());
            grupuri[^1].Add(i);
        }

        var rezultate = new List<RezultatGrup>();
        foreach (var g in grupuri)
        {
            decimal upt = g.Sum(i => linii[i].CrediteUpt ?? 0m);
            decimal gazda = g.Sum(i => linii[i].CrediteGazda ?? 0m);
            rezultate.Add(new RezultatGrup(g[0] + 1, g[^1] + 1, upt, gazda));
        }
        return rezultate;
    }

    public static bool EsteValida(IReadOnlyList<LinieEchivalare> linii) =>
        Verifica(linii).All(r => r.Acoperit);
}
