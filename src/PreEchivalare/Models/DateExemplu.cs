namespace PreEchivalare.Models;

/// <summary>Date de test / demonstrație (nu sunt date reale).</summary>
public static class DateExemplu
{
    public static FisaEchivalare Creeaza()
    {
        var fisa = new FisaEchivalare
        {
            Student = new StudentInfo
            {
                NumeStudent = "Popescu Ion",
                Facultate = "Automatică și Calculatoare",
                Specializare = "Calculatoare",
                AnStudiu = "III",
                UniversitateGazda = "Technical University of Vienna",
                Tara = "Austria",
                AnUniversitar = "2025-2026",
                Perioada = "Semestrul I"
            }
        };

        fisa.Linii.Add(new LinieEchivalare { DisciplinaUpt = "Analiză matematică", CrediteUpt = 6, DisciplinaGazda = "Calculus", CrediteGazda = 6, Nota = 9, NotaEchivalata = 9 });
        fisa.Linii.Add(new LinieEchivalare { DisciplinaUpt = "Structuri de date", CrediteUpt = 5, DisciplinaGazda = "Data Structures and Algorithms", CrediteGazda = 9, Nota = 8, NotaEchivalata = 8 });
        // linie de continuare: aceeași disciplină gazdă, fără credite copiate
        fisa.Linii.Add(new LinieEchivalare { DisciplinaUpt = "Algoritmi fundamentali", CrediteUpt = 4, DisciplinaGazda = "Data Structures and Algorithms", CrediteGazda = null, Nota = 8, NotaEchivalata = 8 });
        fisa.Linii.Add(new LinieEchivalare { DisciplinaUpt = "Programare orientată pe obiecte", CrediteUpt = 5, DisciplinaGazda = "Object-Oriented Programming", CrediteGazda = 5, Nota = 10, NotaEchivalata = 10 });
        // exemplu de linie NEacoperită (4 < 5) pentru a demonstra verificarea
        fisa.Linii.Add(new LinieEchivalare { DisciplinaUpt = "Baze de date", CrediteUpt = 5, DisciplinaGazda = "Databases", CrediteGazda = 4, Nota = 7, NotaEchivalata = 7 });

        fisa.Renumeroteaza();
        return fisa;
    }
}
