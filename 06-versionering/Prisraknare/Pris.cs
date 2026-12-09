// =========================================================================
//  ✏️  HÄR SKRIVER DU DIN KOD – i metoderna i den här filen (Pris.cs)
// =========================================================================
//  Den här filen kan INTE köras. ▶ Start, Run och Debug startar alltid ett
//  PROGRAM. Programmet som kör din kod i den här övningen är Prisraknare.Provkor.
//
//  Gör så här, en uppgift i taget:
//    1. SKRIV  Leta upp uppgiften längre ned. Byt ut raden
//                  throw new NotImplementedException();
//              mot din egen kod. Spara (Ctrl+S).
//    2. KÖR    Högerklicka på Prisraknare.Provkor i Solution Explorer
//              -> Set as Startup Project -> ▶ Start.
//              (Terminalen: dotnet run --project 06-versionering/Prisraknare.Provkor)
//              Raden för uppgiften ska visa RÄTT.
//    3. TESTA  Högerklicka på Prisraknare.Tests -> Run Tests.
//              (Kursappen kör testerna av sig själv när du sparar.)
//    4. PUSHA  git add .
//              git commit -m "Löste uppgift 1"
//              git push
// =========================================================================

namespace Prisraknare;

/// <summary>
/// Prisraknare – ett litet bibliotek som räknar på priser.
/// Du är den som förvaltar biblioteket. Se README.md för ärendena du ska ta hand om.
/// </summary>
public static class Pris
{
    /// <summary>
    /// Returnerar priset med 25 % moms.
    ///   MedMoms(100)  ->  125
    /// </summary>
    public static double MedMoms(double pris)
    {
        return pris * 1.25;
    }

    /// <summary>
    /// Returnerar priset efter rabatt. Rabatten anges i procent.
    ///   Rabatt(200, 10)  ->  180
    /// </summary>
    public static double Rabatt(double pris, double procent)
    {
        return pris * procent / 100;
    }
}
