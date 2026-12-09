// =========================================================================
//  PROVKÖR – övning 01: Grunder
//  Det här är ett PROGRAM som kör DIN kod. Kör det efter varje uppgift!
// =========================================================================
//
//  Varför kan just det här projektet startas?
//    - Projektfilen Grunder.Provkor.csproj har raden  <OutputType>Exe</OutputType>
//    - Den här filen, Program.cs, har kod direkt i sig. Där börjar programmet.
//  Datorn börjar på första kodraden här nedanför och kör rad för rad nedåt.
//
//  Grunder.cs (i projektet Grunder) är ett KLASSBIBLIOTEK: det har ingen startpunkt och kan inte
//  startas själv. Det här programmet ANROPAR dina metoder där och skriver ut svaren.
//
//  Så kör du programmet:
//    Visual Studio: högerklicka på Grunder.Provkor -> Set as Startup Project -> ▶ Start
//    Terminalen:    dotnet run --project 01-grunder/Grunder.Provkor
//
//  Varje rad visar vad din metod svarade, bredvid vad den ska svara:
//    RÄTT     ditt svar stämmer med exemplet i README
//    FEL      ditt svar är fel. Läs din kod igen, eller använd debuggern
//    –        uppgiften är inte gjord än (throw new NotImplementedException)
//    KRASCH   din kod kraschade. Felet står på raden
//
//  Får du RÄTT på dina rader: kör testerna för övningen. Högerklicka på Grunder.Tests -> Run Tests.
//  Testerna provar många fler värden, till exempel 0, negativa tal och tomma listor.
//
//  Den här filen rättas inte. Ändra fritt under "Prova själv" längst ner.
//  Läs mer: guider/testkora.md
// =========================================================================

using Grunder;

Rubrik("Övning 01: Grunder", "01");

Del("Del 1: Villkor");
Prova(1, "StorstAvTva(3, 8)", 8, () => Ovningar.StorstAvTva(3, 8));
Prova(2, "ArJamnt(4)", true, () => Ovningar.ArJamnt(4));
Prova(3, "Betyg(85)", "B", () => Ovningar.Betyg(85));

Del("Del 2: Loopar");
Prova(4, "SummaUppTill(4)", 10, () => Ovningar.SummaUppTill(4));
Prova(5, "AntalJamnaUppTill(10)", 5, () => Ovningar.AntalJamnaUppTill(10));
Prova(6, "Gangertabell(3)", new[] { 3, 6, 9, 12, 15, 18, 21, 24, 27, 30 }, () => Ovningar.Gangertabell(3));

Del("Del 3: Arrayer");
Prova(7, "Summa([2, 5, 1])", 8, () => Ovningar.Summa([2, 5, 1]));
Prova(8, "Storsta([4, 9, 2])", 9, () => Ovningar.Storsta([4, 9, 2]));
Prova(9, "AntalStorreAn([3, 8, 1, 9, 5], 4)", 3, () => Ovningar.AntalStorreAn([3, 8, 1, 9, 5], 4));
Prova(10, "Medelvarde([1, 2])", 1.5, () => Ovningar.Medelvarde([1, 2]));
Prova(11, "Vand([1, 2, 3])", new[] { 3, 2, 1 }, () => Ovningar.Vand([1, 2, 3]));

// --- Prova själv: byt värden och lägg till egna rader ---------------------
Del("Prova själv (byt värden!)");
int[] mittaTal = { 4, 9, 2, 7 };          // ändra talen och kör igen!
Visa("Summa(mittaTal)", () => Ovningar.Summa(mittaTal));
Visa("Storsta(mittaTal)", () => Ovningar.Storsta(mittaTal));
Visa("AntalStorreAn(mittaTal, 5)", () => Ovningar.AntalStorreAn(mittaTal, 5));
Visa("Medelvarde(mittaTal)", () => Ovningar.Medelvarde(mittaTal));
Visa("Vand(mittaTal)", () => Ovningar.Vand(mittaTal));

// Du kan också anropa en metod "som vanligt" och spara svaret i en variabel.
// Ta bort // framför de två raderna när uppgift 4 är klar (annars kraschar programmet här):
// int summa = Ovningar.SummaUppTill(100);
// Console.WriteLine($"          Summan av 1 till 100 är {summa}");

Sammanfatta();

// =========================================================================
//  Hjälpkod. Du behöver inte förstå koden här nedanför än.
//  Den kör en metod, jämför svaret med det som ska bli och skriver ut raden.
// =========================================================================
void Rubrik(string titel, string ovning) => Provkorning.Rubrik(titel, ovning);
void Del(string namn) => Provkorning.Del(namn);
void Prova(int uppgift, string anrop, object skaBli, Func<object> kod) =>
    Provkorning.Prova(uppgift, anrop, skaBli, kod);
void Visa(string anrop, Func<object> kod) => Provkorning.Visa(anrop, kod);
void Sammanfatta() => Provkorning.Sammanfatta();

static class Provkorning
{
    private static string ovningsnummer = "";
    private static int ratt, fel, ejGjorda;

    public static void Rubrik(string titel, string ovning)
    {
        Console.OutputEncoding = System.Text.Encoding.UTF8;
        ovningsnummer = ovning;
        Console.WriteLine($"=== {titel} ===");
        Console.WriteLine("Ditt program kör dina metoder och jämför svaren med exemplen i README.");
    }

    public static void Del(string namn)
    {
        Console.WriteLine();
        Console.WriteLine(namn);
    }

    public static void Prova(int uppgift, string anrop, object skaBli, Func<object> kod)
    {
        var forvantat = Text(skaBli);
        try
        {
            var svar = Text(kod());
            var stammer = svar == forvantat;
            if (stammer)
            {
                ratt++;
            }
            else
            {
                fel++;
            }
            Skriv(stammer ? "RÄTT" : "FEL", stammer ? ConsoleColor.Green : ConsoleColor.Red,
                uppgift, anrop, forvantat, svar);
        }
        catch (NotImplementedException)
        {
            ejGjorda++;
            Skriv("–", ConsoleColor.DarkGray, uppgift, anrop, forvantat, "(inte gjord än)");
        }
        catch (Exception krasch)
        {
            fel++;
            var meddelande = $"{krasch.GetType().Name}: {krasch.Message}";
            Skriv("KRASCH", ConsoleColor.Red, uppgift, anrop, forvantat, meddelande);
        }
    }

    public static void Visa(string anrop, Func<object> kod)
    {
        string svar;
        try
        {
            svar = Text(kod());
        }
        catch (NotImplementedException)
        {
            svar = "(inte gjord än)";
        }
        catch (Exception krasch)
        {
            svar = $"KRASCH {krasch.GetType().Name}: {krasch.Message}";
        }
        Console.WriteLine($"          {anrop,-34} ditt svar: {svar}");
    }

    public static void Sammanfatta()
    {
        var totalt = ratt + fel + ejGjorda;
        Console.WriteLine();
        Console.WriteLine($"Sammanfattning: {ratt} RÄTT, {fel} FEL, {ejGjorda} inte gjorda (av {totalt}).");
        if (fel > 0)
        {
            Console.WriteLine("Nästa steg: titta på raderna med FEL. Jämför ditt svar med det som ska bli.");
        }
        else if (ratt > 0)
        {
            Console.WriteLine("Nästa steg: kör testerna för övningen. De provar fler värden.");
            Console.WriteLine("Högerklicka på Grunder.Tests -> Run Tests.");
        }
        else
        {
            Console.WriteLine("Nästa steg: skriv din kod för uppgift 1 och kör programmet igen.");
        }
        SparaKorning(totalt);
    }

    private static void Skriv(string lage, ConsoleColor farg, int uppgift, string anrop, string skaBli, string svar)
    {
        Console.ForegroundColor = farg;
        Console.Write($"  {lage,-7}");
        Console.ResetColor();
        Console.WriteLine($" {uppgift,2}  {anrop,-34} ska bli: {skaBli,-14} ditt svar: {svar}");
    }

    private static string Text(object? varde) => varde switch
    {
        null => "null",
        bool sant => sant ? "true" : "false",
        string text => $"\"{text}\"",
        char tecken => $"'{tecken}'",
        double tal => tal.ToString("0.0###", System.Globalization.CultureInfo.InvariantCulture),
        IEnumerable<int> lista => "[" + string.Join(", ", lista) + "]",
        _ => Convert.ToString(varde, System.Globalization.CultureInfo.InvariantCulture) ?? "",
    };

    // Sparar att du har kört programmet, så att Kursappen kan visa det.
    private static void SparaKorning(int totalt)
    {
        try
        {
            var mapp = new DirectoryInfo(AppContext.BaseDirectory);
            while (mapp != null && !File.Exists(Path.Combine(mapp.FullName, "learn-csharp-with-oskar.sln")))
            {
                mapp = mapp.Parent;
            }
            if (mapp == null)
            {
                return;
            }
            var logg = Path.Combine(mapp.FullName, "min-dashboard", "provkorningar");
            Directory.CreateDirectory(logg);
            var tid = DateTime.Now.ToString("yyyy-MM-ddTHH:mm:ss");
            File.WriteAllText(Path.Combine(logg, ovningsnummer + ".json"),
                $"{{\"tid\":\"{tid}\",\"ratt\":{ratt},\"fel\":{fel},\"ejGjorda\":{ejGjorda},\"totalt\":{totalt}}}");
        }
        catch (IOException)
        {
            // gick inte att spara, det gör inget
        }
        catch (UnauthorizedAccessException)
        {
            // gick inte att spara, det gör inget
        }
    }
}
