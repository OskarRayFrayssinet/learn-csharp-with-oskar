// =========================================================================
//  MAIN – här börjar programmet
// =========================================================================
//
//  Det här är din lekplats. Här kör du din egen kod och anropar dina
//  metoder, både från andra filer och från andra projekt i repot.
//  Filen rättas inte. Ändra fritt!
//
//  Så kör du programmet:
//    Visual Studio: högerklicka på Main i Solution Explorer
//                   -> Set as Startup Project -> ▶ Start (eller Ctrl+F5)
//    VS Code:       öppna den här filen och tryck F5. Välj C# om VS Code frågar
//    Terminalen:    dotnet run --project Main
//
//  Datorn börjar på första kodraden här nedanför och kör rad för rad nedåt.
//  När sista raden är körd är programmet slut.
//
//  Läs mer: Main/README.md
// =========================================================================

// "using" säger vilka ANDRA PROJEKT du vill använda i den här filen.
// Projekten är inkopplade i Main.csproj med <ProjectReference>.
// En using som du inte använder än är grå. Det gör inget.
using Grunder;      // 01-grunder/Grunder          klassen Ovningar
using SorteraLista; // 02-sortera-lista/SorteraLista klassen Sortering
using Verktyg;      // 03-filstruktur/Verktyg       klassen Halsning
using Traning;      // 04-traning/Traning           Rakna, Villkor, Loopar, Text, Arrayer
using Prisraknare;  // 06-versionering/Prisraknare  klassen Pris

Console.WriteLine("Hej från Main!");
Console.WriteLine("(Det här är Main, din lekplats. Vill du provköra en övning? Högerklicka på t.ex.");
Console.WriteLine(" Grunder.Provkor i Solution Explorer -> Set as Startup Project -> ▶ Start.)");

// --- 1. Kod direkt här ---------------------------------------------------
Console.WriteLine(MinaMetoder.Rubrik("1. Kod direkt här"));
int antalElever = 28;
int antalGrupper = 4;
Console.WriteLine($"{antalElever} elever i {antalGrupper} grupper blir {antalElever / antalGrupper} per grupp.");

// --- 2. En metod i en ANNAN FIL i samma projekt --------------------------
//  Rubrik finns i MinaMetoder.cs, bredvid den här filen.
//  Samma projekt: ingen using behövs. Skriv Klassnamn.Metod(...).
Console.WriteLine(MinaMetoder.Rubrik("2. Metod i en annan fil"));
string rubrik = MinaMetoder.Rubrik("Hej");
Console.WriteLine($"MinaMetoder.Rubrik(\"Hej\") gav: {rubrik}");

// --- 3. En metod i ett ANNAT PROJEKT ------------------------------------
//  Halsning.Skapa finns i 03-filstruktur/Verktyg/Halsning.cs. Den är redan klar.
//  Prova: sätt en brytpunkt på raden nedanför (F9), starta med F5 och tryck F11.
//  Då hoppar Visual Studio in i metoden i det andra projektet.
Console.WriteLine(MinaMetoder.Rubrik("3. Metod i ett annat projekt"));
string halsning = Halsning.Skapa("klassen");
Console.WriteLine($"Halsning.Skapa(\"klassen\") gav: {halsning}");

// --- 4. Dina metoder från övningarna -------------------------------------
//  Ta bort // i början av en rad när du har gjort uppgiften, och kör igen.
//  NotImplementedException betyder att du inte har skrivit metoden än.
Console.WriteLine(MinaMetoder.Rubrik("4. Dina metoder från övningarna"));
// Console.WriteLine(Ovningar.StorstAvTva(3, 8));                                 // 01 uppgift 1, ska bli 8
// Console.WriteLine(string.Join(", ", Ovningar.Vand([1, 2, 3])));                // 01 uppgift 11, ska bli 3, 2, 1
// Console.WriteLine(string.Join(", ", Sortering.SorteraStigande([5, 1, 3])));    // 02, ska bli 1, 3, 5
// Console.WriteLine(Rakna.Dubbla(21));                                           // 04, ska bli 42
// Console.WriteLine(Text.Baklanges("hej"));                                      // 04, ska bli jeh
// Console.WriteLine(Pris.MedMoms(100));                                          // 06, ska bli 125

// --- 5. Din egen kod -----------------------------------------------------
//  Skriv vad du vill här nedanför. Anropa dina metoder med egna värden!
Console.WriteLine(MinaMetoder.Rubrik("5. Din egen kod"));

Console.WriteLine();
Console.WriteLine("Programmet är slut.");
