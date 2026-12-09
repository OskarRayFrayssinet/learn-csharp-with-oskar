// =========================================================================
//  Git-hjälpen
//
//  git-hjalp.cmd   (läge "doktor") ritar hur allt är kopplat, letar efter
//                  problem och rättar dem när eleven säger ja.
//  hamta-nytt.cmd  (läge "hamta") gör samma sak utan att fråga, och hämtar
//                  nytt från läraren.
//
//  Inget arbete kastas: allt som ändras sparas först i en commit, och
//  grenar som flyttas till main finns kvar.
// =========================================================================

Console.OutputEncoding = System.Text.Encoding.UTF8;
// git-hjalp.cmd skickar "doktor" och mappen. hamta-nytt.cmd skickar bara mappen (läge "hamta").
// (hamta-nytt.cmd får inte ändras: den kan köras medan en hämtning skriver över filen.)
var harLage = args.Length > 0 && args[0] is "doktor" or "hamta";
var hamta = !harLage || args[0] == "hamta";
var mapp = harLage ? (args.Length > 1 ? args[1] : Directory.GetCurrentDirectory())
    : (args.Length > 0 ? args[0] : Directory.GetCurrentDirectory());

Git.Rot = mapp;
var topp = Git.Kor("rev-parse --show-toplevel");
if (topp.Kod != 0)
{
    return Fel($"Mappen {mapp} är inget git-repo.\n"
        + "  Kör skriptet i mappen learn-csharp-with-oskar, t.ex. C:\\github-repos\\learn-csharp-with-oskar.");
}
Git.Rot = topp.Ut.Trim().Replace('/', Path.DirectorySeparatorChar);

Console.WriteLine();
Console.ForegroundColor = ConsoleColor.Cyan;
Console.WriteLine(hamta ? "=== Hämtar nytt från läraren ===" : "=== Git-hjälpen ===");
Console.ResetColor();
Console.WriteLine("Kollar hur ditt repo är kopplat (hämtar läget från GitHub)...");

var dinaBehallna = new List<string>();
var andrasTagna = new List<string>();
var nummer = 0;

var fore = Lage.Las(hamta: true);
Bild.Rita(fore);

// Stegen körs i den här ordningen. Varje steg kollar läget på nytt innan det körs.
var stegen = new List<Steg>
{
    new("Tala om för git vem du är",
        l => string.IsNullOrEmpty(l.Namn) || string.IsNullOrEmpty(l.Epost),
        _ => StallInIdentitet()),
    new("Koppla datorn till DIN fork (origin)",
        l => l.Origin == null || l.OriginArLararens || !l.ForkNas,
        KopplaFork),
    new("Koppla datorn till lärarens repo (upstream)",
        l => !l.UpstreamOk,
        _ => KopplaUpstream()),
    new("Avbryt rebasen som har fastnat",
        l => l.Pagaende is "rebase" or "cherry-pick" or "revert",
        l => Git.KorSynligt($"{l.Pagaende} --abort").Kod == 0),
    new("Gör klart mergen som har fastnat (lös konflikterna)",
        l => l.Pagaende == "merge",
        _ => GorKlartMerge()),
    new("Ta bort repot inuti repot",
        l => l.InbaddadeRepon.Count > 0,
        TaBortInbaddade),
    new("Spara ditt arbete i en commit",
        l => l.AndradeFiler > 0 && !(l.AndradeFiler == l.InbaddadeRepon.Count),
        _ => SparaArbete()),
    new("Gå tillbaka till main (ditt arbete följer med)",
        l => l.Detached || l.Gren != "main",
        TillbakaTillMain),
    new("Koppla main till forkens main",
        l => !l.SparasMotOrigin && l.ForkNas && l.HarOriginMain && l.Gren == "main",
        _ => Git.Lyckas("branch -q -u origin/main main")),
    new("Hämta det som finns i forken men inte på datorn",
        l => l.ForkenFore > 0,
        _ => SlaIhop("origin/main", Git.Vinnare.Min, "forken")),
    new("Hämta nytt från läraren",
        l => l.NyttFranLararen > 0,
        _ => SlaIhop("upstream/main", Git.Vinnare.EfterAgare, "läraren")),
    new("Pusha till din fork",
        l => l.ForkNas && (l.EjPushade > 0 || !l.HarOriginMain),
        _ => Pusha()),
};

var attGora = stegen.Where(s => s.Behovs(fore))
    // En merge som har fastnat sparar arbetet och hämtar det nya när den görs klart
    // och en rebase som avbryts går tillbaka till hur det var innan
    .Where(s => fore.Pagaende.Length == 0 || !(s.Namn.StartsWith("Spara", StringComparison.Ordinal)
        || s.Namn.StartsWith("Gå tillbaka", StringComparison.Ordinal)
        || (fore.Pagaende == "merge" && s.Namn.StartsWith("Hämta nytt", StringComparison.Ordinal))))
    .ToList();
if (attGora.Count > 0 && attGora[^1].Namn != stegen[^1].Namn)
{
    attGora.Add(stegen[^1]); // allt som ändras ska också pushas
}
if (attGora.Count == 0)
{
    Console.ForegroundColor = ConsoleColor.Green;
    Console.WriteLine("Allt ser bra ut! Datorn, din fork och lärarens repo är i takt.");
    Console.ResetColor();
    return 0;
}

Console.WriteLine(attGora.Count == 1 ? "Det här behöver göras:" : "Det här behöver göras, i den här ordningen:");
for (var i = 0; i < attGora.Count; i++)
{
    Console.WriteLine($"  {i + 1}. {attGora[i].Namn}");
}
Console.WriteLine();
if (!hamta && !FragaJa("Ska jag göra det nu? Inget av ditt arbete försvinner. (J/N) "))
{
    Console.WriteLine("Okej, inget ändrades. Läs guider/git-hjalp.md om du vill göra det för hand.");
    return 0;
}

// Inställningar som gör git lättare i kursen: merge vid pull, och Anteckningar i stället för Vim
Git.Kor("config pull.rebase false");
if (OperatingSystem.IsWindows())
{
    Git.Kor("config core.editor notepad");
}

var hamtaIgen = false;
foreach (var steg in stegen)
{
    var nu = Lage.Las(hamta: hamtaIgen);
    hamtaIgen = false;
    if (!steg.Behovs(nu))
    {
        continue;
    }
    nummer++;
    Console.ForegroundColor = ConsoleColor.Cyan;
    Console.WriteLine($"→ {steg.Namn}");
    Console.ResetColor();
    hamtaIgen = steg.Namn.StartsWith("Koppla datorn", StringComparison.Ordinal);
    if (!steg.Gor(nu))
    {
        return Fel($"Det gick inte: {steg.Namn}.\n"
            + "  Ditt arbete finns kvar. Läs guider/git-hjalp.md eller visa läraren den här rutan.");
    }
}

var efter = Lage.Las(hamta: true);
Console.WriteLine();
Console.WriteLine("Så här ser det ut nu:");
Bild.Rita(efter);
Sammanfatta();
var kvar = stegen.Where(s => s.Behovs(efter)).Select(s => s.Namn).ToList();
if (kvar.Count > 0)
{
    return Fel("Det här är fortfarande inte löst: " + string.Join(", ", kvar) + ".\n  Visa läraren den här rutan.");
}
Console.ForegroundColor = ConsoleColor.Green;
Console.WriteLine("Klart! Datorn, din fork och lärarens repo är i takt, och läraren ser ditt arbete.");
Console.ResetColor();
return 0;

// =========================================================================
//  Stegen
// =========================================================================

bool StallInIdentitet()
{
    Console.WriteLine("    Git skriver ditt namn i varje commit. Använd samma e-post som på GitHub.");
    var namn = Fraga("    Ditt namn (Förnamn Efternamn): ");
    var epost = Fraga("    Din e-post: ");
    if (namn.Length == 0 || epost.Length == 0)
    {
        return false;
    }
    Git.Kor($"config --global user.name \"{namn}\"");
    Git.Kor($"config --global user.email \"{epost}\"");
    return true;
}

bool KopplaFork(Lage l)
{
    if (l.OriginArLararens)
    {
        Console.WriteLine("    origin pekar på lärarens repo. Dit får du inte pusha, och läraren ser inte ditt arbete.");
    }
    else if (l.Origin != null && !l.ForkNas)
    {
        Console.WriteLine($"    Hittar inte forken {l.Origin}.");
    }
    var namn = l.Origin != null && !l.OriginArLararens && l.ForkAgare != null && !l.ForkNas ? null : l.ForkAgare;
    for (var forsok = 0; forsok < 3; forsok++)
    {
        if (namn == null || string.Equals(namn, Git.Lararen, StringComparison.OrdinalIgnoreCase) || forsok > 0)
        {
            namn = Fraga("    Ditt användarnamn på GitHub (det som står uppe till höger på github.com): ").Trim().TrimStart('@');
        }
        if (namn.Length == 0)
        {
            return false;
        }
        var adress = $"https://github.com/{namn}/{Git.Reponamn}.git";
        if (!Git.Lyckas($"ls-remote -q --heads {adress}", utanInloggning: true))
        {
            Console.ForegroundColor = ConsoleColor.Yellow;
            Console.WriteLine($"    Hittar ingen fork på {adress.Replace(".git", "")}.");
            Console.WriteLine($"    Har du inte forkat än? Öppna github.com/{Git.Lararen}/{Git.Reponamn} och klicka Fork.");
            Console.ResetColor();
            namn = null;
            continue;
        }
        Git.Kor(l.Origin == null ? $"remote add origin {adress}" : $"remote set-url origin {adress}");
        Console.WriteLine($"    origin pekar nu på {adress}");
        return Git.Lyckas("fetch -q origin", utanInloggning: true);
    }
    return false;
}

bool KopplaUpstream()
{
    Git.Kor(Git.Kor("config --get remote.upstream.url").Kod == 0
        ? $"remote set-url upstream {Git.LararensRepo}"
        : $"remote add upstream {Git.LararensRepo}");
    return Git.Lyckas("fetch -q upstream", utanInloggning: true);
}

bool GorKlartMerge()
{
    // Varifrån kommer mergen? Från läraren: lärarens filer får lärarens version. Annars: datorns version vinner.
    var mergeHead = File.ReadAllText(Path.Combine(Git.GitMapp, "MERGE_HEAD")).Trim();
    var franLararen = Git.Lyckas($"merge-base --is-ancestor {mergeHead} upstream/main");
    return Git.LosKonflikter(franLararen ? Git.Vinnare.EfterAgare : Git.Vinnare.Min, dinaBehallna, andrasTagna);
}

bool TaBortInbaddade(Lage l)
{
    foreach (var sokvag in l.InbaddadeRepon)
    {
        // Mappens egen .git flyttas in i det stora repots .git-mapp (där git aldrig sparar något),
        // så att git sparar filerna i stället för en tom länk. Inget raderas.
        var inre = Path.Combine(Git.Rot, sokvag, ".git");
        if (Directory.Exists(inre) || File.Exists(inre))
        {
            var forvaring = Path.Combine(Git.GitMapp, "borttagna-inre-repon");
            Directory.CreateDirectory(forvaring);
            var nytt = Path.Combine(forvaring, sokvag.Replace('/', '_').Replace('\\', '_') + "-" + DateTime.Now.ToString("yyyyMMdd-HHmmss"));
            if (Directory.Exists(inre))
            {
                Directory.Move(inre, nytt);
            }
            else
            {
                File.Move(inre, nytt);
            }
        }
        Git.Kor($"rm -q --cached \"{sokvag}\"");
        Git.Kor($"add -- \"{sokvag}\"");
        Console.WriteLine($"    {sokvag}: filerna sparas nu i ditt repo.");
    }
    return Git.Lyckas("commit -q -m \"Git-hjälpen: sparar filerna i mappar som var egna repon\"") || Git.Rader(Git.Kor("status --porcelain").Ut).Count == 0;
}

bool SparaArbete()
{
    Git.Kor("add -A");
    var commit = Git.KorSynligt("commit -q -m \"Sparar mitt arbete (git-hjälpen)\"");
    return commit.Kod == 0 || Git.Rader(Git.Kor("status --porcelain").Ut).Count == 0;
}

bool TillbakaTillMain(Lage l)
{
    var varit = l.Detached ? "" : l.Gren;
    if (l.Detached)
    {
        if (l.CommitsUtanforMain > 0 || !l.HarMain)
        {
            // Arbetet i den lösa HEAD får en egen gren, så att det inte tappas bort
            varit = "raddat-" + DateTime.Now.ToString("yyyyMMdd-HHmm");
            Git.Kor($"branch {varit}");
            Console.WriteLine($"    Arbetet du gjorde utan gren sparas i grenen {varit}.");
        }
    }
    if (!l.HarMain)
    {
        // Ingen main på datorn: skapa den från forken (eller från grenen eleven står på)
        var fran = Git.Lyckas("rev-parse -q --verify refs/remotes/origin/main") ? "origin/main" : "HEAD";
        return Git.KorSynligt($"switch -c main {fran}").Kod == 0
            && (varit.Length == 0 || fran == "HEAD" || SlaIhop(varit, Git.Vinnare.Inkommande, $"grenen {varit}"));
    }
    if (Git.KorSynligt("switch main").Kod != 0)
    {
        return false;
    }
    if (varit.Length > 0 && Git.Tal($"rev-list --count main..{varit}") > 0)
    {
        Console.WriteLine($"    Flyttar över arbetet från {varit} till main. Grenen {varit} finns kvar.");
        return SlaIhop(varit, Git.Vinnare.Inkommande, $"grenen {varit}");
    }
    return true;
}

bool SlaIhop(string fran, Git.Vinnare regel, string beskrivning)
{
    var antal = Git.Tal($"rev-list --count HEAD..{fran}");
    Console.WriteLine($"    Slår ihop {antal} {Bild.Plural(antal, "commit", "commits")} från {beskrivning} med ditt arbete.");
    var merge = Git.Kor($"merge --no-edit {fran}");
    if (merge.Kod == 0)
    {
        return true;
    }
    if (!File.Exists(Path.Combine(Git.GitMapp, "MERGE_HEAD")))
    {
        Console.WriteLine("      " + string.Join("\n      ", Git.Rader(merge.Fel)));
        return false;
    }
    Console.WriteLine("    Det blev konflikter. Jag löser dem:");
    return Git.LosKonflikter(regel, dinaBehallna, andrasTagna);
}

bool Pusha()
{
    for (var forsok = 0; forsok < 2; forsok++)
    {
        var push = Git.KorSynligt("push -u origin main");
        if (push.Kod == 0)
        {
            return true;
        }
        var text = push.Ut + push.Fel;
        if (text.Contains("rejected", StringComparison.OrdinalIgnoreCase) || text.Contains("fetch first", StringComparison.OrdinalIgnoreCase))
        {
            Console.WriteLine("    Forken har något som datorn saknar. Hämtar det först.");
            Git.Kor("fetch -q origin", utanInloggning: true);
            if (!SlaIhop("origin/main", Git.Vinnare.Min, "forken"))
            {
                return false;
            }
            continue;
        }
        if (text.Contains("403", StringComparison.Ordinal) || text.Contains("denied", StringComparison.OrdinalIgnoreCase)
            || text.Contains("workflow", StringComparison.OrdinalIgnoreCase) || text.Contains("Authentication failed", StringComparison.OrdinalIgnoreCase))
        {
            Console.ForegroundColor = ConsoleColor.Yellow;
            Console.WriteLine("    GitHub nekade pushen. Datorn är troligen inloggad som någon annan, eller med en gammal inloggning.");
            Console.ResetColor();
            if (OperatingSystem.IsWindows() && forsok == 0 && FragaJa("    Ska jag logga ut git från GitHub, så att du kan logga in igen i webbläsaren? (J/N) "))
            {
                using var cmdkey = System.Diagnostics.Process.Start("cmdkey", "/delete:git:https://github.com");
                cmdkey?.WaitForExit();
                Console.WriteLine("    Utloggad. Nu kommer en inloggning till GitHub. Logga in med DITT konto.");
                continue;
            }
            return false;
        }
        if (text.Contains("Could not resolve host", StringComparison.OrdinalIgnoreCase))
        {
            Console.WriteLine("    Datorn når inte GitHub. Är den ansluten till internet?");
        }
        return false;
    }
    return false;
}

// =========================================================================
//  Hjälpfunktioner
// =========================================================================

void Sammanfatta()
{
    if (dinaBehallna.Count > 0)
    {
        Console.WriteLine("Där samma rader var ändrade på två ställen behölls DIN version i:");
        dinaBehallna.Distinct().ToList().ForEach(f => Console.WriteLine("  " + f));
        Console.WriteLine();
    }
    if (andrasTagna.Count > 0)
    {
        Console.WriteLine("De här filerna fick den nya versionen (lärarens, eller den du flyttade till main):");
        andrasTagna.Distinct().ToList().ForEach(f => Console.WriteLine("  " + f));
        Console.WriteLine();
    }
    if (Git.Kor("diff --name-only HEAD@{1} HEAD").Ut.Contains("verktyg/Kursappen/", StringComparison.Ordinal) && nummer > 0)
    {
        Console.ForegroundColor = ConsoleColor.Yellow;
        Console.WriteLine("Kursappen har uppdaterats. Stäng Kursappen och dubbelklicka på installera.cmd.");
        Console.ResetColor();
        Console.WriteLine();
    }
}

static string Fraga(string fraga)
{
    Console.Write(fraga);
    return (Console.ReadLine() ?? "").Trim();
}

static bool FragaJa(string fraga) => Fraga(fraga).StartsWith("j", StringComparison.OrdinalIgnoreCase);

static int Fel(string text)
{
    Console.WriteLine();
    Console.ForegroundColor = ConsoleColor.Red;
    Console.WriteLine("✗ " + text);
    Console.ResetColor();
    return 1;
}


/// <summary>Ett steg: namn, när det behövs, och vad det gör. Gor returnerar false om det inte gick.</summary>
internal sealed record Steg(string Namn, Func<Lage, bool> Behovs, Func<Lage, bool> Gor);
