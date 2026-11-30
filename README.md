# Pre-echivalare Erasmus (UPT)

Aplicație de consolă în **C# / .NET 8** pentru pregătirea fișei de pre-echivalare a unui student care pleacă în stagiu Erasmus
și pentru generarea procesului verbal de echivalare la finalul stagiului.

## Funcționalități

| # | Cerință | Implementare |
|---|---------|--------------|
| 1 | Citirea unui fișier Excel cu discipline | `ExcelService.Citeste` (ClosedXML) |
| 2 | Editarea prin program a disciplinelor | meniu: adaugă / modifică / șterge linie, date student, note |
| 3 | Verificarea creditelor (UPT ≤ gazdă) | `VerificareCredite.Verifica` |
| 4 | Export Excel al tabelului modificat | `ExcelService.Scrie` |
| 5 | Generarea tabelului de echivalare final `.docx` | `DocxService.Genereaza` (DocumentFormat.OpenXml) |

### Regula de verificare a creditelor
Fiecare disciplină UPT se echivalează cu cea de la universitatea gazdă **pe aceeași linie**.
Dacă universitatea gazdă are mai puține discipline, aceeași disciplină gazdă poate apărea pe încă o linie,
**fără credite** (nu se copiază numărul de credite). Liniile fără credite pe una dintre părți sunt tratate ca
*continuare* a grupului anterior; pentru un grup se compară **suma creditelor UPT** cu **suma creditelor gazdă**:

```
Σ credite UPT  <=  Σ credite gazdă      =>  OK
```

## Structura proiectului

```
PreEchivalareErasmus.sln
├── src/PreEchivalare/            aplicația de consolă
│   ├── Models/                   LinieEchivalare, FisaEchivalare, StudentInfo, DateExemplu
│   ├── Services/                 ExcelService, VerificareCredite, DocxService
│   ├── Meniu.cs                  interfața de consolă
│   └── Program.cs
├── tests/PreEchivalare.Tests/    teste xUnit
├── resurse/                      modelele Excel / Word primite
└── .github/workflows/dotnet.yml  build + teste automate pe GitHub
```

## Cerințe
- Visual Studio 2022 (workload „.NET desktop development”) și .NET 8 SDK
- Nu este nevoie de Microsoft Excel / Word instalat

## Rulare
1. Deschide `PreEchivalareErasmus.sln` în Visual Studio (pachetele NuGet se restaurează automat).
2. Setează `PreEchivalare` ca Startup Project și apasă **F5**.
3. Din meniu: `11` creează un fișier Excel de exemplu → `1` îl încarcă → `6` verifică creditele → `8` introdu notele →
   `9` exportă Excel → `10` generează procesul verbal.

Sau din linia de comandă:
```bash
dotnet run --project src/PreEchivalare
dotnet test
```

## Formatul Excel așteptat
Aplicația caută automat rândul de antet (primele 30 de rânduri) – primul rând cu cel puțin două celule care conțin „credit”.
Coloana cu denumirea disciplinei se presupune **imediat în stânga** fiecărei coloane de credite:

| Nr. crt. | Disciplina UPT | Credite UPT | Disciplina universitate gazdă | Credite gazdă | Notă obținută | Notă echivalată |
|---|---|---|---|---|---|---|

Coloanele „Notă” sunt opționale. Dacă antetul nu este găsit, se folosește aranjamentul B, C, D, E cu antet pe rândul 1.
Dacă modelul oficial are altă structură, ajustează metoda `DetecteazaColoane` din `ExcelService.cs`.

## Adaptarea procesului verbal
Textele și coloanele din `DocxService.cs` sunt o propunere; aliniază-le cu modelul `.docx` din `resurse/`
(antet, formulări, semnături, coloane).

## Publicare pe GitHub
```bash
cd PreEchivalareErasmus
git init -b main
git add .
git commit -m "Initial commit: aplicatie pre-echivalare Erasmus"
# varianta 1 - GitHub CLI
gh repo create PreEchivalareErasmus --public --source=. --push
# varianta 2 - repo creat manual pe github.com
git remote add origin https://github.com/<utilizator>/PreEchivalareErasmus.git
git push -u origin main
```
În Visual Studio: **Git → Create Git Repository…** → *Push to GitHub*.

## Licență
MIT – vezi `LICENSE` (înlocuiește `<Numele tău>`).
