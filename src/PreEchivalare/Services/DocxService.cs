 using System.Globalization;
using DocumentFormat.OpenXml;
using DocumentFormat.OpenXml.Packaging;
using DocumentFormat.OpenXml.Wordprocessing;
using PreEchivalare.Models;

namespace PreEchivalare.Services;

/// <summary>
/// Generează procesul verbal de echivalare în format .docx (DocumentFormat.OpenXml).
/// Structura documentului este o propunere – adaptați textele/coloanele după modelul oficial din folderul de resurse.
/// </summary>
public static class DocxService
{
    private const string Font = "Times New Roman";
    private static readonly CultureInfo Ro = CultureInfo.GetCultureInfo("ro-RO");

    // Pagină A4 landscape, margini 2 cm => lățime utilă 14570 DXA
    private static readonly int[] Latimi = { 600, 4200, 1100, 4600, 1100, 1300, 1670 };

    public static void Genereaza(FisaEchivalare fisa, string cale)
    {
        string? dir = Path.GetDirectoryName(Path.GetFullPath(cale));
        if (!string.IsNullOrEmpty(dir)) Directory.CreateDirectory(dir);

        using var doc = WordprocessingDocument.Create(cale, WordprocessingDocumentType.Document);
        var main = doc.AddMainDocumentPart();
        var body = new Body();
        main.Document = new Document(body);

        var s = fisa.Student;

        body.Append(Para("UNIVERSITATEA POLITEHNICA TIMIȘOARA", bold: true, align: JustificationValues.Center));
        body.Append(Para($"Facultatea de {Gol(s.Facultate)}", align: JustificationValues.Center));
        body.Append(Para("", spatiuDupa: 120));
        body.Append(Para("PROCES VERBAL DE ECHIVALARE", bold: true, size: 28, align: JustificationValues.Center, spatiuDupa: 240));

        body.Append(Para(
            $"Studentul {Gol(s.NumeStudent)}, specializarea {Gol(s.Specializare)}, anul de studiu {Gol(s.AnStudiu)}, " +
            $"a efectuat o perioadă de studii ({Gol(s.Perioada)}) în cadrul programului Erasmus+ la " +
            $"{Gol(s.UniversitateGazda)}, {Gol(s.Tara)}, în anul universitar {Gol(s.AnUniversitar)}.",
            align: JustificationValues.Both));
        body.Append(Para(
            "În baza fișei de pre-echivalare și a notelor obținute, se echivalează următoarele discipline:",
            align: JustificationValues.Both, spatiuDupa: 200));

        body.Append(CreeazaTabel(fisa));

        body.Append(Para("", spatiuDupa: 240));
        body.Append(Para($"Data: {DateTime.Today:dd.MM.yyyy}", spatiuDupa: 360));
        body.Append(CreeazaSemnaturi(s));

        body.Append(new SectionProperties(
            new PageSize { Width = 16838U, Height = 11906U, Orient = PageOrientationValues.Landscape },
            new PageMargin { Top = 1134, Right = 1134U, Bottom = 1134, Left = 1134U, Header = 708U, Footer = 708U, Gutter = 0U }));

        main.Document.Save();
    }

    // ------------------------------------------------------------ TABEL
    private static Table CreeazaTabel(FisaEchivalare fisa)
    {
        var tabel = new Table();
        tabel.Append(new TableProperties(
            new TableWidth { Type = TableWidthUnitValues.Dxa, Width = Latimi.Sum().ToString() },
            new TableBorders(
                new TopBorder { Val = BorderValues.Single, Size = 4 },
                new LeftBorder { Val = BorderValues.Single, Size = 4 },
                new BottomBorder { Val = BorderValues.Single, Size = 4 },
                new RightBorder { Val = BorderValues.Single, Size = 4 },
                new InsideHorizontalBorder { Val = BorderValues.Single, Size = 4 },
                new InsideVerticalBorder { Val = BorderValues.Single, Size = 4 }),
            new TableLayout { Type = TableLayoutValues.Fixed }));

        var grid = new TableGrid();
        foreach (int w in Latimi) grid.Append(new GridColumn { Width = w.ToString() });
        tabel.Append(grid);

        string[] antet =
        {
            "Nr. crt.", "Disciplina UPT", "Credite UPT",
            "Disciplina universitatea gazdă", "Credite gazdă",
            "Nota obținută", "Nota echivalată"
        };
        var rAntet = new TableRow(new TableRowProperties(new TableHeader()));
        for (int i = 0; i < antet.Length; i++)
            rAntet.Append(Celula(antet[i], Latimi[i], bold: true, align: JustificationValues.Center, fill: "D9D9D9"));
        tabel.Append(rAntet);

        foreach (var l in fisa.Linii)
        {
            var r = new TableRow();
            r.Append(Celula(l.Nr.ToString(), Latimi[0], align: JustificationValues.Center));
            r.Append(Celula(l.DisciplinaUpt, Latimi[1]));
            r.Append(Celula(Nr(l.CrediteUpt), Latimi[2], align: JustificationValues.Center));
            r.Append(Celula(l.DisciplinaGazda, Latimi[3]));
            r.Append(Celula(Nr(l.CrediteGazda), Latimi[4], align: JustificationValues.Center));
            r.Append(Celula(Nr(l.Nota), Latimi[5], align: JustificationValues.Center));
            r.Append(Celula(Nr(l.NotaEchivalata ?? l.Nota), Latimi[6], align: JustificationValues.Center));
            tabel.Append(r);
        }

        decimal totUpt = fisa.Linii.Sum(l => l.CrediteUpt ?? 0m);
        decimal totGazda = fisa.Linii.Sum(l => l.CrediteGazda ?? 0m);
        var rTotal = new TableRow();
        rTotal.Append(Celula("", Latimi[0]));
        rTotal.Append(Celula("TOTAL", Latimi[1], bold: true, align: JustificationValues.Right));
        rTotal.Append(Celula(Nr(totUpt), Latimi[2], bold: true, align: JustificationValues.Center));
        rTotal.Append(Celula("", Latimi[3]));
        rTotal.Append(Celula(Nr(totGazda), Latimi[4], bold: true, align: JustificationValues.Center));
        rTotal.Append(Celula("", Latimi[5]));
        rTotal.Append(Celula("", Latimi[6]));
        tabel.Append(rTotal);

        return tabel;
    }

    private static Table CreeazaSemnaturi(StudentInfo s)
    {
        int[] w = { 4856, 4857, 4857 };
        var t = new Table();
        t.Append(new TableProperties(
            new TableWidth { Type = TableWidthUnitValues.Dxa, Width = w.Sum().ToString() },
            new TableLayout { Type = TableLayoutValues.Fixed }));
        var grid = new TableGrid();
        foreach (int x in w) grid.Append(new GridColumn { Width = x.ToString() });
        t.Append(grid);

        string[] titluri = { "Student", "Coordonator Erasmus", "Decan / Prodecan" };
        string[] nume = { s.NumeStudent, "", "" };

        var r1 = new TableRow();
        for (int i = 0; i < 3; i++)
            r1.Append(Celula(titluri[i], w[i], bold: true, align: JustificationValues.Center, size: 24));
        t.Append(r1);

        var r2 = new TableRow();
        for (int i = 0; i < 3; i++)
            r2.Append(Celula(nume[i], w[i], align: JustificationValues.Center, size: 24));
        t.Append(r2);

        var r3 = new TableRow();
        for (int i = 0; i < 3; i++)
            r3.Append(Celula("(semnătura)", w[i], align: JustificationValues.Center, size: 20));
        t.Append(r3);
        return t;
    }

    // ------------------------------------------------------------ HELPERI
    private static TableCell Celula(string text, int latime, bool bold = false,
        JustificationValues? align = null, int size = 20, string? fill = null)
    {
        var tcp = new TableCellProperties(
            new TableCellWidth { Type = TableWidthUnitValues.Dxa, Width = latime.ToString() });
        if (fill is not null)
            tcp.Append(new Shading { Val = ShadingPatternValues.Clear, Color = "auto", Fill = fill });
        tcp.Append(new TableCellVerticalAlignment { Val = TableVerticalAlignmentValues.Center });

        return new TableCell(tcp, Para(text, bold, align, size, 40));
    }

    private static Paragraph Para(string text, bool bold = false, JustificationValues? align = null,
        int size = 24, int spatiuDupa = 120)
    {
        var rp = new RunProperties();
        rp.Append(new RunFonts { Ascii = Font, HighAnsi = Font, ComplexScript = Font });
        if (bold) rp.Append(new Bold());
        rp.Append(new FontSize { Val = size.ToString() });

        var pp = new ParagraphProperties();
        pp.Append(new SpacingBetweenLines { Before = "0", After = spatiuDupa.ToString() });
        if (align.HasValue) pp.Append(new Justification { Val = align.Value });

        return new Paragraph(pp, new Run(rp, new Text(text) { Space = SpaceProcessingModeValues.Preserve }));
    }

    private static string Nr(decimal? v) => v.HasValue ? v.Value.ToString("0.##", Ro) : "";
    private static string Gol(string v) => string.IsNullOrWhiteSpace(v) ? "………………" : v;
}
