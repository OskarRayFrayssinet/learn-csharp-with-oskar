// =========================================================================
//  PROVKÖR – övning 04: Träning
//  Det här är ett PROGRAM som kör DIN kod. Kör det efter varje uppgift!
// =========================================================================
//
//  Varför kan just det här projektet startas?
//    - Projektfilen Traning.Provkor.csproj har raden  <OutputType>Exe</OutputType>
//    - Den här filen, Program.cs, har kod direkt i sig. Där börjar programmet.
//  Datorn börjar på första kodraden här nedanför och kör rad för rad nedåt.
//
//  Mappen Traning (Rakna.cs, Text.cs ...) är ett KLASSBIBLIOTEK: det har ingen startpunkt och kan inte
//  startas själv. Det här programmet ANROPAR dina metoder där och skriver ut svaren.
//
//  Så kör du programmet:
//    Visual Studio: högerklicka på Traning.Provkor -> Set as Startup Project -> ▶ Start
//    Terminalen:    dotnet run --project 04-traning/Traning.Provkor
//
//  Varje rad visar vad din metod svarade, bredvid vad den ska svara:
//    RÄTT     ditt svar stämmer med exemplet i README
//    FEL      ditt svar är fel. Läs din kod igen, eller använd debuggern
//    –        uppgiften är inte gjord än (throw new NotImplementedException)
//    KRASCH   din kod kraschade. Felet står på raden
//
//  Får du RÄTT på dina rader: kör testerna för övningen. Högerklicka på Traning.Tests -> Run Tests.
//  Testerna provar många fler värden, till exempel 0, negativa tal och tomma listor.
//
//  Den här filen rättas inte. Ändra fritt under "Prova själv" längst ner.
//  Läs mer: guider/testkora.md
// =========================================================================

using Traning;

Rubrik("Övning 04: Träning", "04");

Del("Del 1: Räkna (Rakna.cs)");
Prova(1, "Dubbla(4)", 8, () => Rakna.Dubbla(4));
Prova(1, "Dubbla(-3)", -6, () => Rakna.Dubbla(-3));
Prova(2, "Kvadrat(5)", 25, () => Rakna.Kvadrat(5));
Prova(2, "Kvadrat(-4)", 16, () => Rakna.Kvadrat(-4));
Prova(3, "Medel(3, 4)", 3.5, () => Rakna.Medel(3, 4));
Prova(3, "Medel(10, 20)", 15.0, () => Rakna.Medel(10, 20));
Prova(4, "Rest(17, 5)", 2, () => Rakna.Rest(17, 5));
Prova(4, "Rest(10, 2)", 0, () => Rakna.Rest(10, 2));
Prova(5, "HelaMinuter(130)", 2, () => Rakna.HelaMinuter(130));
Prova(5, "HelaMinuter(59)", 0, () => Rakna.HelaMinuter(59));
Prova(6, "CelsiusTillFahrenheit(100)", 212.0, () => Rakna.CelsiusTillFahrenheit(100));
Prova(6, "CelsiusTillFahrenheit(37.5)", 99.5, () => Rakna.CelsiusTillFahrenheit(37.5));
Prova(7, "Rektangelarea(3, 4)", 12.0, () => Rakna.Rektangelarea(3, 4));
Prova(7, "Rektangelarea(2.5, 2)", 5.0, () => Rakna.Rektangelarea(2.5, 2));
Prova(8, "MedMoms(100)", 125.0, () => Rakna.MedMoms(100));
Prova(8, "MedMoms(80)", 100.0, () => Rakna.MedMoms(80));

Del("Del 2: Text (Text.cs)");
Prova(9, "Halsa(\"Ali\")", "Hej, Ali!", () => Text.Halsa("Ali"));
Prova(10, "AntalTecken(\"hej då\")", 6, () => Text.AntalTecken("hej då"));
Prova(10, "AntalTecken(\"\")", 0, () => Text.AntalTecken(""));
Prova(11, "ForstaTecknet(\"Sara\")", 'S', () => Text.ForstaTecknet("Sara"));
Prova(12, "Versaler(\"Hej Då 2\")", "HEJ DÅ 2", () => Text.Versaler("Hej Då 2"));
Prova(13, "Presentera(\"Sara\", 16)", "Jag heter Sara och är 16 år.", () => Text.Presentera("Sara", 16));
Prova(14, "AntalA(\"banan\")", 2, () => Text.AntalA("banan"));
Prova(14, "AntalA(\"Anna\")", 1, () => Text.AntalA("Anna"));
Prova(15, "Baklanges(\"abc\")", "cba", () => Text.Baklanges("abc"));
Prova(15, "Baklanges(\"\")", "", () => Text.Baklanges(""));
Prova(16, "ArPalindrom(\"kajak\")", true, () => Text.ArPalindrom("kajak"));
Prova(16, "ArPalindrom(\"bil\")", false, () => Text.ArPalindrom("bil"));

Del("Del 3: Villkor (Villkor.cs)");
Prova(17, "ArPositivt(5)", true, () => Villkor.ArPositivt(5));
Prova(17, "ArPositivt(0)", false, () => Villkor.ArPositivt(0));
Prova(18, "ArMyndig(18)", true, () => Villkor.ArMyndig(18));
Prova(18, "ArMyndig(17)", false, () => Villkor.ArMyndig(17));
Prova(19, "MinstAvTre(4, 2, 9)", 2, () => Villkor.MinstAvTre(4, 2, 9));
Prova(19, "MinstAvTre(-1, 0, -5)", -5, () => Villkor.MinstAvTre(-1, 0, -5));
Prova(20, "Tecken(5)", "positivt", () => Villkor.Tecken(5));
Prova(20, "Tecken(-3)", "negativt", () => Villkor.Tecken(-3));
Prova(20, "Tecken(0)", "noll", () => Villkor.Tecken(0));
Prova(21, "Biljettpris(8)", 50, () => Villkor.Biljettpris(8));
Prova(21, "Biljettpris(12)", 100, () => Villkor.Biljettpris(12));
Prova(21, "Biljettpris(65)", 70, () => Villkor.Biljettpris(65));
Prova(22, "Veckodag(1)", "måndag", () => Villkor.Veckodag(1));
Prova(22, "Veckodag(7)", "söndag", () => Villkor.Veckodag(7));
Prova(22, "Veckodag(9)", "ogiltig", () => Villkor.Veckodag(9));
Prova(23, "FizzBuzz(9)", "Fizz", () => Villkor.FizzBuzz(9));
Prova(23, "FizzBuzz(10)", "Buzz", () => Villkor.FizzBuzz(10));
Prova(23, "FizzBuzz(15)", "FizzBuzz", () => Villkor.FizzBuzz(15));
Prova(23, "FizzBuzz(7)", "7", () => Villkor.FizzBuzz(7));
Prova(24, "ArSkottar(2024)", true, () => Villkor.ArSkottar(2024));
Prova(24, "ArSkottar(1900)", false, () => Villkor.ArSkottar(1900));
Prova(24, "ArSkottar(2000)", true, () => Villkor.ArSkottar(2000));

Del("Del 4: Loopar (Loopar.cs)");
Prova(25, "Stjarnor(5)", "*****", () => Loopar.Stjarnor(5));
Prova(25, "Stjarnor(0)", "", () => Loopar.Stjarnor(0));
Prova(26, "RaknaTill(5)", "1 2 3 4 5", () => Loopar.RaknaTill(5));
Prova(27, "Nedrakning(3)", "3 2 1 Start!", () => Loopar.Nedrakning(3));
Prova(28, "SummaJamna(10)", 30, () => Loopar.SummaJamna(10));
Prova(28, "SummaJamna(5)", 6, () => Loopar.SummaJamna(5));
Prova(29, "Fakultet(5)", 120, () => Loopar.Fakultet(5));
Prova(29, "Fakultet(0)", 1, () => Loopar.Fakultet(0));
Prova(30, "Potens(2, 3)", 8, () => Loopar.Potens(2, 3));
Prova(30, "Potens(7, 0)", 1, () => Loopar.Potens(7, 0));
Prova(31, "AntalSiffror(12345)", 5, () => Loopar.AntalSiffror(12345));
Prova(31, "AntalSiffror(0)", 1, () => Loopar.AntalSiffror(0));
Prova(32, "Siffersumma(1234)", 10, () => Loopar.Siffersumma(1234));
Prova(32, "Siffersumma(99)", 18, () => Loopar.Siffersumma(99));

Del("Del 5: Arrayer (Arrayer.cs)");
Prova(33, "Forsta([4, 8, 1])", 4, () => Arrayer.Forsta([4, 8, 1]));
Prova(34, "Sista([4, 8, 1])", 1, () => Arrayer.Sista([4, 8, 1]));
Prova(35, "Minsta([4, 8, 1, 6])", 1, () => Arrayer.Minsta([4, 8, 1, 6]));
Prova(35, "Minsta([-2, -9, 0])", -9, () => Arrayer.Minsta([-2, -9, 0]));
Prova(36, "Innehaller([4, 8, 1], 8)", true, () => Arrayer.Innehaller([4, 8, 1], 8));
Prova(36, "Innehaller([4, 8, 1], 5)", false, () => Arrayer.Innehaller([4, 8, 1], 5));
Prova(37, "AntalNegativa([3, -1, 0, -7])", 2, () => Arrayer.AntalNegativa([3, -1, 0, -7]));
Prova(38, "IndexAv([4, 8, 1, 8], 8)", 1, () => Arrayer.IndexAv([4, 8, 1, 8], 8));
Prova(38, "IndexAv([4, 8, 1], 5)", -1, () => Arrayer.IndexAv([4, 8, 1], 5));
Prova(39, "Dubblera([1, 2, 3])", new[] { 2, 4, 6 }, () => Arrayer.Dubblera([1, 2, 3]));
Prova(40, "BaraJamna([1, 2, 3, 4, 6])", new[] { 2, 4, 6 }, () => Arrayer.BaraJamna([1, 2, 3, 4, 6]));
Prova(40, "BaraJamna([1, 3])", Array.Empty<int>(), () => Arrayer.BaraJamna([1, 3]));

// --- Prova själv: byt värden och lägg till egna rader ---------------------
Del("Prova själv (byt värden!)");
int[] mittaTal = { 4, 8, -1, 6, -3 };      // ändra talen och kör igen!
Visa("Minsta(mittaTal)", () => Arrayer.Minsta(mittaTal));
Visa("AntalNegativa(mittaTal)", () => Arrayer.AntalNegativa(mittaTal));
Visa("Dubblera(mittaTal)", () => Arrayer.Dubblera(mittaTal));
Visa("Presentera(\"Kim\", 17)", () => Text.Presentera("Kim", 17));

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
            Console.WriteLine("Högerklicka på Traning.Tests -> Run Tests.");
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
