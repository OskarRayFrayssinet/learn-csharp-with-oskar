// =========================================================================
//  ✏️  HÄR SKRIVER DU DIN KOD – i metoderna i den här filen (Sortering.cs)
// =========================================================================
//  Den här filen kan INTE köras. ▶ Start, Run och Debug startar alltid ett
//  PROGRAM. Programmet som kör din kod i den här övningen är SorteraLista.Provkor.
//
//  Gör så här, en uppgift i taget:
//    1. SKRIV  Leta upp uppgiften längre ned. Byt ut raden
//                  throw new NotImplementedException();
//              mot din egen kod. Spara (Ctrl+S).
//    2. KÖR    Högerklicka på SorteraLista.Provkor i Solution Explorer
//              -> Set as Startup Project -> ▶ Start.
//              (Terminalen: dotnet run --project 02-sortera-lista/SorteraLista.Provkor)
//              Raden för uppgiften ska visa RÄTT.
//    3. TESTA  Högerklicka på SorteraLista.Tests -> Run Tests.
//              (Kursappen kör testerna av sig själv när du sparar.)
//    4. PUSHA  git add .
//              git commit -m "Löste uppgift 1"
//              git push
// =========================================================================

namespace SorteraLista;

/// <summary>
/// Här skriver du din kod. Ändra bara i den här filen.
///
/// REGEL: Du får INTE använda inbyggd sortering, till exempel
/// lista.Sort(), OrderBy(), Order() eller Array.Sort().
/// Du ska skriva sorteringen själv med loopar.
/// </summary>
public static class Sortering
{
    /// <summary>
    /// UPPGIFT 1 (uppvärmning)
    /// Returnera true om listan är sorterad i stigande ordning,
    /// annars false. En tom lista och en lista med ett tal räknas som sorterade.
    ///
    /// Exempel:
    ///   [1, 2, 2, 5]  ->  true
    ///   [3, 1, 2]     ->  false
    /// </summary>
    public static bool ArSorterad(List<int> lista)
    {
        // Skriv din kod här
        throw new NotImplementedException();
    }

    /// <summary>
    /// UPPGIFT 2
    /// Returnera en NY lista med samma tal sorterade i stigande ordning
    /// (minst först). Originallistan får inte ändras.
    ///
    /// Exempel:
    ///   [5, 3, 8, 1]  ->  [1, 3, 5, 8]
    ///
    /// Tips: Börja med att kopiera listan: var kopia = new List&lt;int&gt;(lista);
    /// Bubbelsortering är en bra algoritm att börja med.
    /// </summary>
    public static List<int> SorteraStigande(List<int> lista)
    {
        // Skriv din kod här
        throw new NotImplementedException();
    }

    /// <summary>
    /// UPPGIFT 3
    /// Returnera en NY lista med samma tal sorterade i fallande ordning
    /// (störst först). Originallistan får inte ändras.
    ///
    /// Exempel:
    ///   [5, 3, 8, 1]  ->  [8, 5, 3, 1]
    /// </summary>
    public static List<int> SorteraFallande(List<int> lista)
    {
        // Skriv din kod här
        throw new NotImplementedException();
    }
}
