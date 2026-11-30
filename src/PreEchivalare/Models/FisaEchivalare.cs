namespace PreEchivalare.Models;

public class FisaEchivalare
{
    public StudentInfo Student { get; set; } = new();
    public List<LinieEchivalare> Linii { get; set; } = new();

    public void Renumeroteaza()
    {
        for (int i = 0; i < Linii.Count; i++)
            Linii[i].Nr = i + 1;
    }
}
