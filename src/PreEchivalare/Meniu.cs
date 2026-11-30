using System.Globalization;
using PreEchivalare.Models;
using PreEchivalare.Services;

namespace PreEchivalare;

/// <summary>Interfața de consolă a aplicației.</summary>
public sealed class Meniu
{
    private FisaEchivalare _fisa = new();

    public void Ruleaza()
    {
        bool iesire = false;
        while (!iesire)
        {
            AfiseazaMeniu();
            string? opt = Console.ReadLine()?.Trim();
            Console.WriteLine();

            try
            {
                switch (opt)
                {
                    case "1": Incarca(); break;
                    case "2": Afiseaza(); break;
                    case "3": AdaugaLinie(); break;
                    case "4": ModificaLinie(); break;
                    case "5": StergeLinie(); break;
                    case "6": VerificaCredite(); break;
                    case "7": EditeazaStudent(); break;
                    case "8": IntroduNote(); break;
                    case "9": ExportExcel(); break;
                    case "10": GenereazaProcesVerbal(); break;
                    case "11": GenereazaExemplu(); break;
                    case "0": iesire = true; break;
                    default: Console.WriteLine("Opțiune necunoscută."); break;
                }
            }
            catch (IOException ex)
            {
                Console.WriteLine($"Eroare de fișier: {ex.Message}");
                Console.WriteLine("(Dacă fișierul este deschis în Excel/Word, închide-l și încearcă din nou.)");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Eroare: {ex.Message}");
            }
        }
    }

    private static void AfiseazaMeniu()
    {
        Console.WriteLine();
        Console.WriteLine("=== Fișă de pre-echivalare Erasmus – UPT ===");
        Console.WriteLine(" 1. Încarcă fișier Excel");
        Console.WriteLine(" 2. Afișează fișa");
        Console.WriteLine(" 3. Adaugă linie");
        Console.WriteLine(" 4. Modifică linie");
        Console.WriteLine(" 5. Șterge linie");
        Console.WriteLine(" 6. Verifică creditele");
        Console.WriteLine(" 7. Editează datele studentului");
        Console.WriteLine(" 8. Introdu notele (la final de stagiu)");
        Console.WriteLine(" 9. Exportă fișa în Excel");
        Console.WriteLine("10. Generează procesul verbal (.docx)");
        Console.WriteLine("11. Creează un fișier Excel de exemplu");
        Console.WriteLine(" 0. Ieșire");
        Console.Write("Alege: ");
    }

    // ------------------------------------------------------------ ACȚIUNI
    private void Incarca()
    {
        string cale = CitesteCale("Calea fișierului Excel", "resurse/fisa_pre_echivalare.xlsx");
        _fisa = ExcelService.Citeste(cale);
        Console.WriteLine($"Au fost încărcate {_fisa.Linii.Count} linii din '{cale}'.");
    }

    private void Afiseaza()
    {
        var s = _fisa.Student;
        if (!string.IsNullOrWhiteSpace(s.NumeStudent))
            Console.WriteLine($"Student: {s.NumeStudent} | {s.UniversitateGazda} ({s.Tara}) | {s.AnUniversitar}");

        if (_fisa.Linii.Count == 0)
        {
            Console.WriteLine("Fișa este goală. Încarcă un fișier (1) sau adaugă linii (3).");
            return;
        }

        Console.WriteLine($"{"Nr",3} | {"Disciplina UPT",-30} | {"Cr.",5} | {"Disciplina gazdă",-30} | {"Cr.",5} | {"Notă",5} | {"Ech.",5}");
        Console.WriteLine(new string('-', 100));
        foreach (var l in _fisa.Linii)
        {
            Console.WriteLine(
                $"{l.Nr,3} | {Trunchiaza(l.DisciplinaUpt, 30),-30} | {Nr(l.CrediteUpt),5} | " +
                $"{Trunchiaza(l.DisciplinaGazda, 30),-30} | {Nr(l.CrediteGazda),5} | {Nr(l.Nota),5} | {Nr(l.NotaEchivalata),5}");
        }
    }

    private void AdaugaLinie()
    {
        int n = _fisa.Linii.Count;
        string p = CitesteText($"Poziția (1..{n + 1}, Enter = la final)", "");
        int poz = int.TryParse(p, out int x) && x >= 1 && x <= n + 1 ? x : n + 1;

        Console.WriteLine("Notă: pentru o linie de continuare (aceeași disciplină gazdă, fără credite copiate) lasă creditele goale.");
        var l = new LinieEchivalare
        {
            DisciplinaUpt = CitesteText("Disciplina UPT", ""),
            CrediteUpt = CitesteNumar("Credite UPT", null),
            DisciplinaGazda = CitesteText("Disciplina universitate gazdă", ""),
            CrediteGazda = CitesteNumar("Credite gazdă", null)
        };

        _fisa.Linii.Insert(poz - 1, l);
        _fisa.Renumeroteaza();
        Console.WriteLine($"Linia a fost adăugată la poziția {poz}.");
    }

    private void ModificaLinie()
    {
        var l = AlegeLinie();
        if (l is null) return;

        Console.WriteLine("Enter = păstrează valoarea, '-' = golește câmpul.");
        l.DisciplinaUpt = CitesteText("Disciplina UPT", l.DisciplinaUpt);
        l.CrediteUpt = CitesteNumar("Credite UPT", l.CrediteUpt);
        l.DisciplinaGazda = CitesteText("Disciplina universitate gazdă", l.DisciplinaGazda);
        l.CrediteGazda = CitesteNumar("Credite gazdă", l.CrediteGazda);
        Console.WriteLine("Linia a fost modificată.");
    }

    private void StergeLinie()
    {
        var l = AlegeLinie();
        if (l is null) return;

        _fisa.Linii.Remove(l);
        _fisa.Renumeroteaza();
        Console.WriteLine("Linia a fost ștearsă.");
    }

    private void VerificaCredite()
    {
        if (_fisa.Linii.Count == 0) { Console.WriteLine("Fișa este goală."); return; }

        var rezultate = VerificareCredite.Verifica(_fisa.Linii);
        Console.WriteLine($"{"Linii",-8} | {"Credite UPT",12} | {"Credite gazdă",14} | Rezultat");
        Console.WriteLine(new string('-', 55));
        foreach (var r in rezultate)
        {
            Console.WriteLine($"{r.Linii,-8} | {Nr(r.CrediteUpt),12} | {Nr(r.CrediteGazda),14} | {(r.Acoperit ? "OK" : "NEACOPERIT")}");
        }

        int erori = rezultate.Count(r => !r.Acoperit);
        Console.WriteLine(erori == 0
            ? "\nToate creditele UPT sunt acoperite de universitatea gazdă."
            : $"\nAtenție: {erori} grup(uri) cu credite UPT neacoperite.");
    }

    private void EditeazaStudent()
    {
        Console.WriteLine("Enter = păstrează valoarea, '-' = golește câmpul.");
        foreach (string eticheta in StudentInfo.Etichete)
            _fisa.Student.Set(eticheta, CitesteText(eticheta, _fisa.Student.Get(eticheta)));
        Console.WriteLine("Datele studentului au fost actualizate.");
    }

    private void IntroduNote()
    {
        if (_fisa.Linii.Count == 0) { Console.WriteLine("Fișa este goală."); return; }

        Console.WriteLine("Enter = păstrează valoarea, '-' = golește câmpul.");
        LinieEchivalare? prev = null;
        foreach (var l in _fisa.Linii)
        {
            Console.WriteLine($"\n{l.Nr}. {l.DisciplinaUpt}  ->  {l.DisciplinaGazda}");

            // pe linia de continuare se propune nota liniei precedente (aceeași disciplină gazdă)
            decimal? propusa = l.Nota;
            if (propusa is null && prev is not null &&
                string.Equals(prev.DisciplinaGazda, l.DisciplinaGazda, StringComparison.OrdinalIgnoreCase))
                propusa = prev.Nota;

            l.Nota = CitesteNumar("  Nota obținută", propusa);
            l.NotaEchivalata = CitesteNumar("  Nota echivalată", l.NotaEchivalata ?? l.Nota);
            prev = l;
        }
    }

    private void ExportExcel()
    {
        string cale = CitesteCale("Calea fișierului Excel de ieșire", "iesire/fisa_modificata.xlsx");
        ExcelService.Scrie(_fisa, cale);
        Console.WriteLine($"Fișa a fost exportată în '{Path.GetFullPath(cale)}'.");
    }

    private void GenereazaProcesVerbal()
    {
        if (_fisa.Linii.Count == 0) { Console.WriteLine("Fișa este goală."); return; }

        if (!VerificareCredite.EsteValida(_fisa.Linii))
        {
            Console.WriteLine("Atenție: există credite UPT neacoperite.");
            VerificaCredite();
            Console.Write("Generezi totuși procesul verbal? (d/n): ");
            if (!string.Equals(Console.ReadLine()?.Trim(), "d", StringComparison.OrdinalIgnoreCase))
                return;
        }

        string cale = CitesteCale("Calea fișierului .docx de ieșire", "iesire/proces_verbal_echivalare.docx");
        DocxService.Genereaza(_fisa, cale);
        Console.WriteLine($"Procesul verbal a fost generat în '{Path.GetFullPath(cale)}'.");
    }

    private void GenereazaExemplu()
    {
        string cale = CitesteCale("Calea fișierului de exemplu", "resurse/model_fisa_exemplu.xlsx");
        ExcelService.Scrie(DateExemplu.Creeaza(), cale);
        Console.WriteLine($"Fișier exemplu creat: '{Path.GetFullPath(cale)}'. Îl poți încărca cu opțiunea 1.");
    }

    // ------------------------------------------------------------ HELPERI CONSOLĂ
    private LinieEchivalare? AlegeLinie()
    {
        if (_fisa.Linii.Count == 0) { Console.WriteLine("Fișa este goală."); return null; }

        Afiseaza();
        Console.Write("\nNr. liniei: ");
        if (int.TryParse(Console.ReadLine(), out int nr) && nr >= 1 && nr <= _fisa.Linii.Count)
            return _fisa.Linii[nr - 1];

        Console.WriteLine("Număr de linie invalid.");
        return null;
    }

    private static string CitesteCale(string eticheta, string implicita)
    {
        Console.Write($"{eticheta} [{implicita}]: ");
        string s = (Console.ReadLine() ?? "").Trim().Trim('"');
        return s.Length == 0 ? implicita : s;
    }

    private static string CitesteText(string eticheta, string curent)
    {
        Console.Write(curent.Length > 0 ? $"{eticheta} [{curent}]: " : $"{eticheta}: ");
        string s = (Console.ReadLine() ?? "").Trim();
        if (s.Length == 0) return curent;
        return s == "-" ? "" : s;
    }

    private static decimal? CitesteNumar(string eticheta, decimal? curent)
    {
        while (true)
        {
            Console.Write($"{eticheta} [{(curent.HasValue ? Nr(curent) : "gol")}]: ");
            string s = (Console.ReadLine() ?? "").Trim();
            if (s.Length == 0) return curent;
            if (s == "-") return null;
            if (decimal.TryParse(s.Replace(',', '.'), NumberStyles.Number, CultureInfo.InvariantCulture, out var d) && d >= 0)
                return d;
            Console.WriteLine("Valoare invalidă. Introdu un număr (ex. 5 sau 2.5).");
        }
    }

    private static string Nr(decimal? v) => v.HasValue ? v.Value.ToString("0.##", CultureInfo.InvariantCulture) : "";

    private static string Trunchiaza(string s, int max) =>
        s.Length <= max ? s : s.Substring(0, max - 1) + "…";
}
