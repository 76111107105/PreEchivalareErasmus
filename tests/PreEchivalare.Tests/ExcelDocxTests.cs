using PreEchivalare.Models;
using PreEchivalare.Services;
using Xunit;

namespace PreEchivalare.Tests;

public class ExcelDocxTests
{
    [Fact]
    public void ExcelScriereApoiCitire_PastreazaDatele()
    {
        string cale = Path.Combine(Path.GetTempPath(), Guid.NewGuid() + ".xlsx");
        try
        {
            var initial = DateExemplu.Creeaza();
            ExcelService.Scrie(initial, cale);
            var citit = ExcelService.Citeste(cale);

            Assert.Equal(initial.Linii.Count, citit.Linii.Count);
            Assert.Equal("Popescu Ion", citit.Student.NumeStudent);
            Assert.Equal(initial.Linii[2].DisciplinaUpt, citit.Linii[2].DisciplinaUpt);
            Assert.Null(citit.Linii[2].CrediteGazda);     // linia de continuare rămâne fără credite
            Assert.Equal(9m, citit.Linii[1].CrediteGazda);
            Assert.Equal(8m, citit.Linii[1].Nota);
        }
        finally { if (File.Exists(cale)) File.Delete(cale); }
    }

    [Fact]
    public void Docx_SeGenereazaSiNuEGol()
    {
        string cale = Path.Combine(Path.GetTempPath(), Guid.NewGuid() + ".docx");
        try
        {
            DocxService.Genereaza(DateExemplu.Creeaza(), cale);
            Assert.True(File.Exists(cale));
            Assert.True(new FileInfo(cale).Length > 1000);
        }
        finally { if (File.Exists(cale)) File.Delete(cale); }
    }
}
