namespace PreEchivalare.Models;

/// <summary>
/// O linie din fișa de pre-echivalare: disciplina de la UPT (stânga)
/// și disciplina de la universitatea gazdă (dreapta).
/// Creditele pot lipsi (null) pe liniile de "continuare" – de exemplu când
/// aceeași disciplină gazdă acoperă mai multe discipline UPT și apare pe încă o linie,
/// fără a mai copia numărul de credite.
/// </summary>
public class LinieEchivalare
{
    public int Nr { get; set; }

    public string DisciplinaUpt { get; set; } = "";
    public decimal? CrediteUpt { get; set; }

    public string DisciplinaGazda { get; set; } = "";
    public decimal? CrediteGazda { get; set; }

    /// <summary>Nota obținută la universitatea gazdă (completată la final de stagiu).</summary>
    public decimal? Nota { get; set; }

    /// <summary>Nota echivalată pentru UPT (implicit egală cu Nota).</summary>
    public decimal? NotaEchivalata { get; set; }

    public bool EsteGoala =>
        string.IsNullOrWhiteSpace(DisciplinaUpt) && string.IsNullOrWhiteSpace(DisciplinaGazda)
        && CrediteUpt is null && CrediteGazda is null;
}
