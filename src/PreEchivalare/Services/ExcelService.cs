using System.Globalization;
using System.Text;
using ClosedXML.Excel;
using PreEchivalare.Models;

namespace PreEchivalare.Services;

/// <summary>Citirea și scrierea fișei de pre-echivalare în format Excel (.xlsx) cu ClosedXML.</summary>
public static class ExcelService
{
    private const string FoaieFisa = "Fisa pre-echivalare";
    private const string FoaieStudent = "Date student";

    private sealed record Coloane(int RandAntet, int UptNume, int UptCredite,
                                  int GazdaNume, int GazdaCredite, int Nota, int NotaEchivalata);

    // ------------------------------------------------------------ CITIRE
    public static FisaEchivalare Citeste(string cale)
    {
        if (!File.Exists(cale))
            throw new FileNotFoundException("Fișierul Excel nu există.", cale);

        using var wb = new XLWorkbook(cale);
        var ws = wb.TryGetWorksheet(FoaieFisa, out var gasita) ? gasita : wb.Worksheet(1);

        var col = DetecteazaColoane(ws);
        int ultim = ws.LastRowUsed()?.RowNumber() ?? col.RandAntet;

        var fisa = new FisaEchivalare();
        for (int r = col.RandAntet + 1; r <= ultim; r++)
        {
            var linie = new LinieEchivalare
            {
                DisciplinaUpt = Text(ws.Cell(r, col.UptNume)),
                CrediteUpt = Numar(ws.Cell(r, col.UptCredite)),
                DisciplinaGazda = Text(ws.Cell(r, col.GazdaNume)),
                CrediteGazda = Numar(ws.Cell(r, col.GazdaCredite)),
                Nota = col.Nota > 0 ? Numar(ws.Cell(r, col.Nota)) : null,
                NotaEchivalata = col.NotaEchivalata > 0 ? Numar(ws.Cell(r, col.NotaEchivalata)) : null
            };
            if (!linie.EsteGoala)
                fisa.Linii.Add(linie);
        }
        fisa.Renumeroteaza();

        if (wb.TryGetWorksheet(FoaieStudent, out var wsStudent))
        {
            foreach (var row in wsStudent.RowsUsed())
                fisa.Student.Set(row.Cell(1).GetString().Trim(), row.Cell(2).GetString().Trim());
        }
        return fisa;
    }

    /// <summary>
    /// Caută rândul de antet (primul rând cu cel puțin două celule care conțin "credit").
    /// Coloana cu denumirea disciplinei este presupusă imediat în stânga coloanei de credite.
    /// Dacă antetul nu este găsit se folosește aranjamentul implicit: B, C, D, E (antet pe rândul 1).
    /// </summary>
    private static Coloane DetecteazaColoane(IXLWorksheet ws)
    {
        int ultim = ws.LastRowUsed()?.RowNumber() ?? 1;
        for (int r = 1; r <= Math.Min(ultim, 30); r++)
        {
            var credite = new List<int>();
            int nota = 0, notaEch = 0;
            foreach (var cell in ws.Row(r).CellsUsed())
            {
                string t = Normalizeaza(cell.GetString());
                int c = cell.Address.ColumnNumber;
                if (t.Contains("credit")) credite.Add(c);
                else if (t.Contains("nota") && t.Contains("echiv")) notaEch = c;
                else if (t.Contains("nota") && nota == 0) nota = c;
            }
            if (credite.Count >= 2)
                return new Coloane(r, Math.Max(1, credite[0] - 1), credite[0],
                                   Math.Max(1, credite[1] - 1), credite[1], nota, notaEch);
        }
        return new Coloane(1, 2, 3, 4, 5, 0, 0);
    }

    private static string Text(IXLCell cell) => cell.IsEmpty() ? "" : cell.GetString().Trim();

    private static decimal? Numar(IXLCell cell)
    {
        if (cell.IsEmpty()) return null;
        if (cell.DataType == XLDataType.Number) return (decimal)cell.GetDouble();
        string s = cell.GetString().Trim().Replace(',', '.');
        return decimal.TryParse(s, NumberStyles.Number, CultureInfo.InvariantCulture, out var d) ? d : null;
    }

    private static string Normalizeaza(string s)
    {
        var sb = new StringBuilder();
        foreach (char ch in s.Normalize(NormalizationForm.FormD))
            if (CharUnicodeInfo.GetUnicodeCategory(ch) != UnicodeCategory.NonSpacingMark)
                sb.Append(char.ToLowerInvariant(ch));
        return sb.ToString();
    }

    // ------------------------------------------------------------ SCRIERE
    public static void Scrie(FisaEchivalare fisa, string cale)
    {
        string? dir = Path.GetDirectoryName(Path.GetFullPath(cale));
        if (!string.IsNullOrEmpty(dir)) Directory.CreateDirectory(dir);

        using var wb = new XLWorkbook();
        var ws = wb.Worksheets.Add(FoaieFisa);

        string[] antet =
        {
            "Nr. crt.", "Disciplina UPT", "Credite UPT",
            "Disciplina universitate gazdă", "Credite gazdă",
            "Notă obținută", "Notă echivalată"
        };
        for (int c = 0; c < antet.Length; c++)
            ws.Cell(1, c + 1).Value = antet[c];

        int rand = 2;
        foreach (var l in fisa.Linii)
        {
            ws.Cell(rand, 1).Value = l.Nr;
            ws.Cell(rand, 2).Value = l.DisciplinaUpt;
            if (l.CrediteUpt.HasValue) ws.Cell(rand, 3).Value = l.CrediteUpt.Value;
            ws.Cell(rand, 4).Value = l.DisciplinaGazda;
            if (l.CrediteGazda.HasValue) ws.Cell(rand, 5).Value = l.CrediteGazda.Value;
            if (l.Nota.HasValue) ws.Cell(rand, 6).Value = l.Nota.Value;
            if (l.NotaEchivalata.HasValue) ws.Cell(rand, 7).Value = l.NotaEchivalata.Value;
            rand++;
        }

        var antetRange = ws.Range(1, 1, 1, antet.Length);
        antetRange.Style.Font.Bold = true;
        antetRange.Style.Fill.BackgroundColor = XLColor.LightGray;
        antetRange.Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;

        var tot = ws.Range(1, 1, Math.Max(rand - 1, 1), antet.Length);
        tot.Style.Border.OutsideBorder = XLBorderStyleValues.Thin;
        tot.Style.Border.InsideBorder = XLBorderStyleValues.Thin;
        tot.Style.Alignment.WrapText = true;
        tot.Style.Alignment.Vertical = XLAlignmentVerticalValues.Center;

        ws.Column(1).Width = 9;
        ws.Column(2).Width = 42;
        ws.Column(3).Width = 12;
        ws.Column(4).Width = 42;
        ws.Column(5).Width = 12;
        ws.Column(6).Width = 14;
        ws.Column(7).Width = 16;
        ws.SheetView.FreezeRows(1);

        var wsS = wb.Worksheets.Add(FoaieStudent);
        int r = 1;
        foreach (var eticheta in StudentInfo.Etichete)
        {
            wsS.Cell(r, 1).Value = eticheta;
            wsS.Cell(r, 2).Value = fisa.Student.Get(eticheta);
            r++;
        }
        wsS.Column(1).Width = 24;
        wsS.Column(2).Width = 50;
        wsS.Column(1).Style.Font.Bold = true;

        wb.SaveAs(cale);
    }
}
