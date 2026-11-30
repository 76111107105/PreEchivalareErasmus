namespace PreEchivalare.Models;

/// <summary>Datele de antet folosite în procesul verbal de echivalare.</summary>
public class StudentInfo
{
    public static readonly string[] Etichete =
    {
        "Nume student", "Facultate", "Specializare", "An de studiu",
        "Universitate gazdă", "Țara", "An universitar", "Perioada stagiului"
    };

    public string NumeStudent { get; set; } = "";
    public string Facultate { get; set; } = "";
    public string Specializare { get; set; } = "";
    public string AnStudiu { get; set; } = "";
    public string UniversitateGazda { get; set; } = "";
    public string Tara { get; set; } = "";
    public string AnUniversitar { get; set; } = "";
    public string Perioada { get; set; } = "";

    public string Get(string eticheta) => eticheta switch
    {
        "Nume student" => NumeStudent,
        "Facultate" => Facultate,
        "Specializare" => Specializare,
        "An de studiu" => AnStudiu,
        "Universitate gazdă" => UniversitateGazda,
        "Țara" => Tara,
        "An universitar" => AnUniversitar,
        "Perioada stagiului" => Perioada,
        _ => ""
    };

    public void Set(string eticheta, string valoare)
    {
        switch (eticheta)
        {
            case "Nume student": NumeStudent = valoare; break;
            case "Facultate": Facultate = valoare; break;
            case "Specializare": Specializare = valoare; break;
            case "An de studiu": AnStudiu = valoare; break;
            case "Universitate gazdă": UniversitateGazda = valoare; break;
            case "Țara": Tara = valoare; break;
            case "An universitar": AnUniversitar = valoare; break;
            case "Perioada stagiului": Perioada = valoare; break;
        }
    }
}
