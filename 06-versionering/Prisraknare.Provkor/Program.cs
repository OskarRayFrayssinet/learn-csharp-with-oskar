// =========================================================================
//  PROVKÖR – övning 06: ett program som ANVÄNDER Prisraknare
//  Det här är ett PROGRAM som kör DIN kod. Kör det efter varje uppgift!
// =========================================================================
//
//  Varför kan just det här projektet startas?
//    - Projektfilen Prisraknare.Provkor.csproj har raden  <OutputType>Exe</OutputType>
//    - Den här filen, Program.cs, har kod direkt i sig. Där börjar programmet.
//  Datorn börjar på första kodraden här nedanför och kör rad för rad nedåt.
//
//  Pris.cs (i projektet Prisraknare) är ett KLASSBIBLIOTEK: det har ingen startpunkt och kan inte
//  startas själv. Det här programmet ANROPAR dina metoder där och skriver ut svaren.
//
//  Så kör du programmet:
//    Visual Studio: högerklicka på Prisraknare.Provkor -> Set as Startup Project -> ▶ Start
//    Terminalen:    dotnet run --project 06-versionering/Prisraknare.Provkor
//
//  Varje rad visar vad din metod svarade, bredvid vad den ska svara:
//    RÄTT     ditt svar stämmer med exemplet i README
//    FEL      ditt svar är fel. Läs din kod igen, eller använd debuggern
//    –        uppgiften är inte gjord än (throw new NotImplementedException)
//    KRASCH   din kod kraschade. Felet står på raden
//
//  Får du RÄTT på dina rader: kör testerna för övningen. Högerklicka på Prisraknare.Tests -> Run Tests.
//  Testerna provar många fler värden, till exempel 0, negativa tal och tomma listor.
//
//  Den här filen rättas inte. Ändra fritt under "Prova själv" längst ner.
//  Läs mer: guider/testkora.md
// =========================================================================

using Prisraknare;

Rubrik("Övning 06: Prisraknare", "06");

// Det här programmet använder ditt bibliotek precis som Kim, Sara och Ali gör
// i sina program. Kör det efter varje ärende och se om det fortfarande fungerar.

Del("Från början (version 1.0.0)");
Prova(0, "MedMoms(100)", 125.0, () => Pris.MedMoms(100));

Del("Ärende 1: Rabatten blir konstig");
Prova(1, "Rabatt(200, 10)", 180.0, () => Pris.Rabatt(200, 10));
Prova(1, "Rabatt(80, 25)", 60.0, () => Pris.Rabatt(80, 25));

// Ärende 2: ta bort // framför de tre raderna när du har lagt till Avrunda.
// Del("Ärende 2: Avrunda till hela kronor");
// Prova(2, "Avrunda(99.5)", 100.0, () => Pris.Avrunda(99.5));
// Prova(2, "Avrunda(2.5)", 3.0, () => Pris.Avrunda(2.5));

// Ärende 3: ta bort // framför de tre raderna när du har lagt till MedMoms(pris, moms).
// Del("Ärende 3: Olika momssatser");
// Prova(3, "MedMoms(100, 6)", 106.0, () => Pris.MedMoms(100, 6));
// Prova(3, "MedMoms(200, 12)", 224.0, () => Pris.MedMoms(200, 12));

// Ärende 4: när Rabatt har bytt namn till MedRabatt går det här programmet INTE att bygga.
// Det är meningen! Byt Rabatt till MedRabatt här ovanför, så fungerar det igen.

// Ärende 5: ta bort // framför de tre raderna (efter ärende 4).
// Del("Ärende 5: Negativa priser");
// Prova(5, "MedRabatt(100, 150)", 0.0, () => Pris.MedRabatt(100, 150));
// Prova(5, "MedRabatt(100, 20)", 80.0, () => Pris.MedRabatt(100, 20));

// --- Prova själv: byt värden och lägg till egna rader ---------------------
Del("Prova själv (byt värden!)");
Visa("MedMoms(80)", () => Pris.MedMoms(80));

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
            Console.WriteLine("Högerklicka på Prisraknare.Tests -> Run Tests.");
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
