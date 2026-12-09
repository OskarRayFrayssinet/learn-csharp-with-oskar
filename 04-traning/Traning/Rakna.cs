// =========================================================================
//  ✏️  HÄR SKRIVER DU DIN KOD – i metoderna i den här filen (Rakna.cs)
// =========================================================================
//  Den här filen kan INTE köras. ▶ Start, Run och Debug startar alltid ett
//  PROGRAM. Programmet som kör din kod i den här övningen är Traning.Provkor.
//
//  Gör så här, en uppgift i taget:
//    1. SKRIV  Leta upp uppgiften längre ned. Byt ut raden
//                  throw new NotImplementedException();
//              mot din egen kod. Spara (Ctrl+S).
//    2. KÖR    Högerklicka på Traning.Provkor i Solution Explorer
//              -> Set as Startup Project -> ▶ Start.
//              (Terminalen: dotnet run --project 04-traning/Traning.Provkor)
//              Raden för uppgiften ska visa RÄTT.
//    3. TESTA  Högerklicka på Traning.Tests -> Run Tests.
//              (Kursappen kör testerna av sig själv när du sparar.)
//    4. PUSHA  git add .
//              git commit -m "Löste uppgift 1"
//              git push
// =========================================================================

namespace Traning;

// =========================================================================
//  DEL 1: RÄKNA OCH VARIABLER  (uppgift 1–8)
//  Läs först: guider/variabler-och-datatyper.md
//
//  Byt ut  throw new NotImplementedException();  mot din egen kod.
// =========================================================================
public static class Rakna
{
    /// <summary>
    /// UPPGIFT 1: Returnera talet gånger två.
    ///   Dubbla(4)   ->  8
    ///   Dubbla(-3)  ->  -6
    /// </summary>
    public static int Dubbla(int tal)
    {
        throw new NotImplementedException();
    }

    /// <summary>
    /// UPPGIFT 2: Returnera talet i kvadrat (talet gånger sig självt).
    ///   Kvadrat(5)   ->  25
    ///   Kvadrat(-4)  ->  16
    /// </summary>
    public static int Kvadrat(int tal)
    {
        throw new NotImplementedException();
    }

    /// <summary>
    /// UPPGIFT 3: Returnera medelvärdet av två heltal, som decimaltal.
    ///   Medel(3, 4)   ->  3.5
    ///   Medel(10, 20) ->  15.0
    /// Se upp med heltalsdivision!
    /// </summary>
    public static double Medel(int a, int b)
    {
        throw new NotImplementedException();
    }

    /// <summary>
    /// UPPGIFT 4: Returnera resten när a delas med b.
    ///   Rest(17, 5)  ->  2
    ///   Rest(10, 2)  ->  0
    /// Tips: operatorn %
    /// </summary>
    public static int Rest(int a, int b)
    {
        throw new NotImplementedException();
    }

    /// <summary>
    /// UPPGIFT 5: Gör om sekunder till HELA minuter (resten skippas).
    ///   HelaMinuter(130)  ->  2
    ///   HelaMinuter(59)   ->  0
    /// </summary>
    public static int HelaMinuter(int sekunder)
    {
        throw new NotImplementedException();
    }

    /// <summary>
    /// UPPGIFT 6: Gör om grader Celsius till Fahrenheit.
    /// Formel:  F = C * 9 / 5 + 32
    ///   CelsiusTillFahrenheit(100)  ->  212.0
    ///   CelsiusTillFahrenheit(0)    ->  32.0
    ///   CelsiusTillFahrenheit(37.5) ->  99.5
    /// </summary>
    public static double CelsiusTillFahrenheit(double celsius)
    {
        throw new NotImplementedException();
    }

    /// <summary>
    /// UPPGIFT 7: Returnera arean av en rektangel (bredd gånger höjd).
    ///   Rektangelarea(3, 4)      ->  12.0
    ///   Rektangelarea(2.5, 2)    ->  5.0
    /// </summary>
    public static double Rektangelarea(double bredd, double hojd)
    {
        throw new NotImplementedException();
    }

    /// <summary>
    /// UPPGIFT 8: Returnera priset med 25 % moms pålagt.
    ///   MedMoms(100)  ->  125.0
    ///   MedMoms(80)   ->  100.0
    /// </summary>
    public static double MedMoms(double pris)
    {
        throw new NotImplementedException();
    }
}
