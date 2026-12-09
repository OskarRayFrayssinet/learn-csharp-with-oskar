using System.Diagnostics;
using System.Text.Json;
using System.Text.RegularExpressions;

namespace Kursappen;

/// <summary>
/// Bevakar elevens filer och kör om bygget och testerna för den övning som ändrats.
/// Resultatet skickas direkt till webbsidan (hot-reload) och till lärarpanelen.
/// </summary>
public sealed class Testkorare : IDisposable
{
    private static readonly string[] Ignorera = { "bin", "obj", "labb", "min-dashboard", ".git", ".vs", ".vscode", ".idea", "TestResults", "verktyg", ".github" };
    private static readonly string[] Bevakade = { ".cs", ".csproj", ".txt", ".md", ".json", ".sln", ".props", ".editorconfig" };

    private readonly string rot;
    private readonly string cache;
    private readonly Handelser handelser;
    private readonly object las = new();
    private readonly HashSet<string> vantandeOvningar = new();
    private readonly HashSet<string> vantandeFiler = new();
    private readonly SemaphoreSlim signal = new(0);
    private readonly Dictionary<string, List<Test>> resultat = new();
    private readonly Dictionary<string, List<string>> byggfel = new();
    private readonly Dictionary<string, List<(string Fil, int Rad, string Kod)>> varningar = new();
    private FileSystemWatcher? bevakare;
    private Timer? provkorningSnart;
    private Timer? fordrojning;

    public Testkorare(string rot, Handelser handelser, Func<string> elevnamn)
    {
        this.rot = rot;
        this.handelser = handelser;
        Elevnamn = elevnamn;
        cache = Path.Combine(rot, "min-dashboard");
        Directory.CreateDirectory(cache);
        Ovningar = HittaOvningar();
        LasCache();
    }

    public Func<string> Elevnamn { get; }

    /// <summary>Övningsnummer → testprojekt, t.ex. "04" → ".../04-traning/Traning.Tests/Traning.Tests.csproj".</summary>
    public Dictionary<string, string> Ovningar { get; }

    public bool Kor { get; private set; }

    public string KorText { get; private set; } = "";

    public string Senast { get; private set; } = "";

    public List<(string Tid, int Godkanda, int Totalt)> Historik { get; } = new();

    /// <summary>Anropas efter varje färdig körning (används för att skicka till lärarpanelen).</summary>
    public event Action<object>? Klar;

    public void Starta()
    {
        bevakare = new FileSystemWatcher(rot)
        {
            IncludeSubdirectories = true,
            NotifyFilter = NotifyFilters.LastWrite | NotifyFilters.FileName | NotifyFilters.DirectoryName,
        };
        bevakare.Changed += (_, e) => Andrad(e.FullPath);
        bevakare.Created += (_, e) => Andrad(e.FullPath);
        bevakare.Deleted += (_, e) => Andrad(e.FullPath);
        bevakare.Renamed += (_, e) => Andrad(e.FullPath);
        bevakare.EnableRaisingEvents = true;

        // Vid start körs bara övningen som eleven jobbar med (den där en fil ändrades senast).
        // De andra visar sitt senaste resultat och körs först när eleven sparar en fil i dem.
        lock (las)
        {
            if (AktuellOvning() is { } aktuell)
            {
                vantandeOvningar.Add(aktuell);
            }
            vantandeFiler.Add("*");
        }
        _ = Task.Run(Arbeta);
        signal.Release();
    }

    /// <summary>Kör om alla övningar.</summary>
    public void KorAlla()
    {
        lock (las)
        {
            foreach (var nr in Ovningar.Keys)
            {
                vantandeOvningar.Add(nr);
            }
        }
        signal.Release();
    }

    /// <summary>Kör testerna för en övning (knappen "Kör testerna" på övningens kort).</summary>
    public void KorOvning(string nr)
    {
        if (!Ovningar.ContainsKey(nr))
        {
            return;
        }
        lock (las)
        {
            vantandeOvningar.Add(nr);
        }
        signal.Release();
    }

    /// <summary>Övningen där eleven senast ändrade en fil, t.ex. "02". Null om ingen fil har ändrats.</summary>
    private string? AktuellOvning()
    {
        string? basta = null;
        var senast = DateTime.MinValue;
        foreach (var (nr, testprojekt) in Ovningar)
        {
            var ovning = Path.GetDirectoryName(Path.GetDirectoryName(testprojekt))!;
            var filer = Directory.EnumerateFiles(ovning, "*", SearchOption.AllDirectories)
                .Where(f => Bevakade.Any(f.EndsWith) && !Path.GetFileName(f).Equals("README.md", StringComparison.OrdinalIgnoreCase))
                .Where(f => !Path.GetRelativePath(ovning, f).Replace('\\', '/').Split('/')
                    .Any(d => Ignorera.Contains(d) || d.EndsWith(".Tests", StringComparison.Ordinal)));
            foreach (var fil in filer)
            {
                var tid = File.GetLastWriteTimeUtc(fil);
                if (tid > senast)
                {
                    senast = tid;
                    basta = nr;
                }
            }
        }
        // Inget ändrat än: börja med den första övningen som inte har något resultat.
        return basta ?? Ovningar.Keys.OrderBy(n => n).FirstOrDefault(n => !resultat.ContainsKey(n));
    }

    private void Andrad(string sokvag)
    {
        var relativ = Path.GetRelativePath(rot, sokvag).Replace('\\', '/');
        var delar = relativ.Split('/');
        if (relativ.StartsWith("min-dashboard/provkorningar/", StringComparison.Ordinal))
        {
            // Eleven har kört ett Provkör-program: visa det direkt, utan att köra testerna.
            provkorningSnart?.Dispose();
            provkorningSnart = new Timer(_ => handelser.Skicka("status", Status()), null, 400, Timeout.Infinite);
            return;
        }
        if (delar.Any(d => Ignorera.Contains(d)) || relativ.StartsWith(".."))
        {
            return;
        }
        var filnamn = delar[^1];
        if (!Bevakade.Any(filnamn.EndsWith) && filnamn != ".editorconfig")
        {
            return;
        }
        if (filnamn.Equals("README.md", StringComparison.OrdinalIgnoreCase))
        {
            return; // instruktionerna påverkar inte testerna
        }

        lock (las)
        {
            var nr = Regex.Match(delar[0], @"^(\d\d)-").Groups[1].Value;
            if (nr.Length > 0 && Ovningar.ContainsKey(nr))
            {
                vantandeOvningar.Add(nr);
            }
            else if (delar.Length == 1 && (filnamn.EndsWith(".props") || filnamn == ".editorconfig"))
            {
                // Gäller alla övningar, men det räcker att köra den som eleven jobbar med.
                if (AktuellOvning() is { } aktuell)
                {
                    vantandeOvningar.Add(aktuell);
                }
            }
            vantandeFiler.Add(relativ);
        }

        // Vänta tills eleven har slutat spara en stund innan testerna körs.
        fordrojning?.Dispose();
        fordrojning = new Timer(_ => signal.Release(), null, 1200, Timeout.Infinite);
    }

    private async Task Arbeta()
    {
        while (true)
        {
            await signal.WaitAsync();
            List<string> ovningar;
            HashSet<string> filer;
            lock (las)
            {
                ovningar = vantandeOvningar.OrderBy(n => n).ToList();
                filer = new HashSet<string>(vantandeFiler);
                vantandeOvningar.Clear();
                vantandeFiler.Clear();
            }
            if (ovningar.Count == 0)
            {
                continue;
            }

            var heltNytt = filer.Contains("*");
            Kor = true;
            foreach (var nr in ovningar)
            {
                KorText = $"Kör testerna för {nr} {Testresultat.Ovningsnamn.GetValueOrDefault(nr, "")}";
                handelser.Skicka("korning", new { kor = true, text = KorText });
                try
                {
                    await KorOvning(nr, heltNytt, filer);
                }
                catch (Exception fel)
                {
                    // Ett oväntat fel får inte stoppa appen. Visa det och fortsätt med nästa övning.
                    Console.WriteLine($"Fel när övning {nr} kördes: {fel.Message}");
                    byggfel[nr] = new() { $"Kursappen kunde inte köra testerna: {fel.Message}" };
                }
            }
            Kor = false;
            KorText = "";
            Senast = DateTime.Now.ToString("HH:mm:ss");

            var status = Status();
            if (status.Byggt)
            {
                Historik.Add((DateTime.Now.ToString("yyyy-MM-dd HH:mm"), status.Godkanda, status.Totalt));
                if (Historik.Count > 300)
                {
                    Historik.RemoveAt(0);
                }
            }
            SparaCache();
            var data = Status();
            handelser.Skicka("status", data);
            Klar?.Invoke(data);
        }
    }

    private async Task KorOvning(string nr, bool heltNytt, HashSet<string> andradeFiler)
    {
        var projekt = Ovningar[nr];
        var bygg = new List<string> { "build", projekt, "-nologo", "-v", "q" };
        if (heltNytt)
        {
            bygg.Add("--no-incremental");
        }

        var (kod, utdata) = await Dotnet(bygg.ToArray());
        if (kod != 0 && utdata.Contains("being used by another process"))
        {
            await Task.Delay(2000); // Visual Studio bygger samtidigt, försök igen
            (kod, utdata) = await Dotnet(bygg.ToArray());
        }

        UppdateraVarningar(nr, utdata, heltNytt, andradeFiler);

        if (kod != 0)
        {
            byggfel[nr] = utdata.Split('\n')
                .Where(r => r.Contains(": error "))
                .Select(r => r.Trim().Replace(rot + Path.DirectorySeparatorChar, "").Replace('\\', '/'))
                .Select(r => r.Contains(" [") ? r[..r.LastIndexOf(" [")] : r)
                .Distinct().Take(10).ToList();
            if (byggfel[nr].Count == 0)
            {
                byggfel[nr] = new() { "Bygget misslyckades. Bygg i Visual Studio (Ctrl+Shift+B) för att se felet." };
            }
            return;
        }

        byggfel.Remove(nr);
        Directory.CreateDirectory(Path.Combine(cache, "testresultat"));
        var trx = Path.Combine(cache, "testresultat", $"{nr}.trx");
        File.Delete(trx);
        await Dotnet("test", projekt, "--no-build", "-nologo", "--logger", $"trx;LogFileName={nr}.trx",
            "--results-directory", Path.Combine(cache, "testresultat"));
        if (File.Exists(trx))
        {
            resultat[nr] = Testresultat.LasFil(trx);
        }
    }

    private void UppdateraVarningar(string nr, string utdata, bool heltNytt, HashSet<string> andradeFiler)
    {
        var nya = Kodgranskning.Varningar(rot, utdata);
        var mapp = Path.GetFileName(Path.GetDirectoryName(Path.GetDirectoryName(Ovningar[nr]))!) + "/";

        // Filer som har ändrats (eller allt i övningen första gången) får sina varningar ersatta.
        foreach (var fil in varningar.Keys.ToList())
        {
            if ((heltNytt && fil.StartsWith(mapp)) || andradeFiler.Contains(fil))
            {
                varningar.Remove(fil);
            }
        }
        foreach (var grupp in nya.GroupBy(v => v.Fil))
        {
            varningar[grupp.Key] = grupp.ToList();
        }
    }

    /// <summary>Allt som webbsidan och lärarpanelen behöver veta.</summary>
    public StatusData Status()
    {
        var tester = Testresultat.Sortera(resultat.Values.SelectMany(t => t));
        var ovningar = Ovningar.Keys.OrderBy(n => n).Select(nr =>
        {
            var lista = resultat.GetValueOrDefault(nr) ?? new List<Test>();
            return new OvningData(nr, Testresultat.Ovningsnamn.GetValueOrDefault(nr, $"Övning {nr}"),
                lista.Count(t => t.Ok), lista.Count, byggfel.GetValueOrDefault(nr) ?? new List<string>())
            {
                Program = Ovningar.TryGetValue(nr, out var test) && HittaProgram(test) is { } program
                    ? Path.GetRelativePath(rot, Path.GetDirectoryName(program)!).Replace('\\', '/')
                    : null,
                Provkorning = LasProvkorning(nr),
                Kord = resultat.ContainsKey(nr) || byggfel.ContainsKey(nr),
            };
        }).ToList();

        var kodtips = Kodgranskning.Forklara(varningar.Values.SelectMany(v => v).Concat(Kodgranskning.EgnaKontroller(rot)));
        var nasta = tester.FirstOrDefault(t => !t.Ok);

        return new StatusData
        {
            Elev = Elevnamn(),
            Tid = Senast,
            Kor = Kor,
            KorText = KorText,
            Byggt = tester.Count > 0,
            Godkanda = tester.Count(t => t.Ok),
            Totalt = tester.Count,
            Nasta = nasta == null ? null : new
            {
                namn = nasta.Namn,
                meddelande = nasta.Meddelande,
                nr = nasta.Nr,
                kod = HittaUppgift(nasta.Nr, nasta.Namn),
                tester = Ovningar.TryGetValue(nasta.Nr, out var tp) ? Path.GetFileNameWithoutExtension(tp) : null,
            },
            Ovningar = ovningar,
            Tester = tester.Select(t => new { namn = t.Namn, nr = t.Nr, ok = t.Ok, meddelande = t.Meddelande }).ToList<object>(),
            Historik = Historik.Select(h => new { tid = h.Tid, godkanda = h.Godkanda, totalt = h.Totalt }).ToList<object>(),
            Kodtips = kodtips.Select(k => new { fil = k.Fil, rad = k.Rad, kod = k.Kod, problem = k.Problem, losning = k.Losning }).ToList<object>(),
        };
    }

    /// <summary>
    /// Var eleven ska skriva koden för ett test, t.ex. "01 · Uppgift 1: StorstAvTva – ..." ger
    /// filen 01-grunder/Grunder/Grunder.cs, metoden StorstAvTva och raden där metoden börjar.
    /// </summary>
    private object? HittaUppgift(string nr, string testnamn)
    {
        var traff = Regex.Match(testnamn, @":\s*([A-ZÅÄÖ][A-Za-zÅÄÖåäö0-9]*)");
        if (!traff.Success || !Ovningar.TryGetValue(nr, out var testprojekt))
        {
            return null;
        }
        var metod = traff.Groups[1].Value;
        var ovning = Path.GetDirectoryName(Path.GetDirectoryName(testprojekt))!;
        var monster = new Regex($@"public\s+static\s+[^(=]*\b{Regex.Escape(metod)}\s*\(");
        foreach (var fil in Directory.EnumerateFiles(ovning, "*.cs", SearchOption.AllDirectories).Order())
        {
            var relativ = Path.GetRelativePath(rot, fil).Replace('\\', '/');
            if (relativ.Split('/').Any(d => Ignorera.Contains(d) || d.EndsWith(".Tests") || d.EndsWith(".Provkor")))
            {
                continue;
            }
            var rader = File.ReadAllLines(fil);
            for (var i = 0; i < rader.Length; i++)
            {
                if (monster.IsMatch(rader[i]))
                {
                    return new { fil = relativ, filnamn = Path.GetFileName(fil), metod, rad = i + 1 };
                }
            }
        }
        return null;
    }

    /// <summary>Provkör-projektet i samma övning som testprojektet, eller null.</summary>
    private static string? HittaProgram(string testprojekt)
    {
        var ovning = Path.GetDirectoryName(Path.GetDirectoryName(testprojekt))!;
        return Directory.EnumerateFiles(ovning, "*.Provkor.csproj", SearchOption.AllDirectories).FirstOrDefault();
    }

    private Provkorning? LasProvkorning(string nr)
    {
        var fil = Path.Combine(rot, "min-dashboard", "provkorningar", nr + ".json");
        try
        {
            if (!File.Exists(fil))
            {
                return null;
            }
            var korning = JsonSerializer.Deserialize<Provkorning>(File.ReadAllText(fil), Handelser.Json);
            if (korning == null || !Ovningar.TryGetValue(nr, out var test))
            {
                return korning;
            }
            // Har eleven ändrat sin kod (inte testerna eller programmet) efter körningen?
            var ovning = Path.GetDirectoryName(Path.GetDirectoryName(test))!;
            var senastAndrad = Directory.EnumerateFiles(ovning, "*.cs", SearchOption.AllDirectories)
                .Where(f => !f.Contains(".Tests") && !f.Contains(".Provkor")
                    && !f.Contains($"{Path.DirectorySeparatorChar}bin{Path.DirectorySeparatorChar}")
                    && !f.Contains($"{Path.DirectorySeparatorChar}obj{Path.DirectorySeparatorChar}"))
                .Select(File.GetLastWriteTime)
                .DefaultIfEmpty(DateTime.MinValue)
                .Max();
            return korning with { KodAndradSedan = senastAndrad > korning.Tid.AddSeconds(2) };
        }
        catch (Exception fel) when (fel is IOException or JsonException or UnauthorizedAccessException)
        {
            return null;
        }
    }

    private Dictionary<string, string> HittaOvningar()
    {
        var hittade = new Dictionary<string, string>();
        foreach (var mapp in Directory.EnumerateDirectories(rot))
        {
            var traff = Regex.Match(Path.GetFileName(mapp), @"^(\d\d)-");
            if (!traff.Success)
            {
                continue;
            }
            var projekt = Directory.EnumerateFiles(mapp, "*.Tests.csproj", SearchOption.AllDirectories)
                .FirstOrDefault(p => !p.Contains($"{Path.DirectorySeparatorChar}bin{Path.DirectorySeparatorChar}"));
            if (projekt != null)
            {
                hittade[traff.Groups[1].Value] = projekt;
            }
        }
        return hittade;
    }

    private async Task<(int Kod, string Utdata)> Dotnet(params string[] argument)
    {
        // För att kunna testa appen utan riktiga övningar: KURSAPPEN_DOTNET pekar ut ett eget kommando.
        var program = Environment.GetEnvironmentVariable("KURSAPPEN_DOTNET") ?? "dotnet";
        var start = new ProcessStartInfo(program)
        {
            WorkingDirectory = rot,
            RedirectStandardOutput = true,
            RedirectStandardError = true,
        };
        foreach (var a in argument)
        {
            start.ArgumentList.Add(a);
        }
        start.Environment["DOTNET_NOLOGO"] = "1";
        start.Environment["DOTNET_CLI_TELEMETRY_OPTOUT"] = "1";

        using var process = Process.Start(start)!;
        var ut = process.StandardOutput.ReadToEndAsync();
        var fel = process.StandardError.ReadToEndAsync();
        await process.WaitForExitAsync();
        return (process.ExitCode, await ut + await fel);
    }

    // ---- Spara mellan körningar, så att sidan inte är tom när appen startar --------------------

    private sealed record Cache(Dictionary<string, List<Test>> Resultat, List<string[]> Historik);

    private string CacheFil => Path.Combine(cache, "kursappen-cache.json");

    private void SparaCache()
    {
        var data = new Cache(resultat, Historik.Select(h => new[] { h.Tid, h.Godkanda.ToString(), h.Totalt.ToString() }).ToList());
        File.WriteAllText(CacheFil, JsonSerializer.Serialize(data));
    }

    private void LasCache()
    {
        try
        {
            if (!File.Exists(CacheFil))
            {
                return;
            }
            var data = JsonSerializer.Deserialize<Cache>(File.ReadAllText(CacheFil));
            if (data == null)
            {
                return;
            }
            foreach (var (nr, lista) in data.Resultat)
            {
                resultat[nr] = lista;
            }
            Historik.AddRange(data.Historik.Select(h => (h[0], int.Parse(h[1]), int.Parse(h[2]))));
        }
        catch (Exception fel) when (fel is JsonException or IOException or FormatException)
        {
            // trasig cache: börja om
        }
    }

    public void Dispose()
    {
        bevakare?.Dispose();
        fordrojning?.Dispose();
    }
}

public sealed record OvningData(string Nr, string Namn, int Godkanda, int Totalt, List<string> Byggfel)
{
    /// <summary>Provkör-programmet som eleven ska köra, t.ex. "01-grunder/Grunder.Provkor", eller null.</summary>
    public string? Program { get; init; }

    /// <summary>Senaste gången eleven körde programmet, eller null.</summary>
    public Provkorning? Provkorning { get; init; }

    /// <summary>Testerna har körts minst en gång. Annars visas kortet med knappen "Kör testerna".</summary>
    public bool Kord { get; init; }
}

/// <summary>Skrivs av Provkör-programmet till min-dashboard/provkorningar/NN.json när eleven kör det.</summary>
public sealed record Provkorning(DateTime Tid, int Ratt, int Fel, int EjGjorda, int Totalt)
{
    /// <summary>Elevens kod har ändrats efter att programmet kördes.</summary>
    public bool KodAndradSedan { get; init; }
}

public sealed class StatusData
{
    public string Elev { get; init; } = "";
    public string Tid { get; init; } = "";
    public bool Kor { get; init; }
    public string KorText { get; init; } = "";
    public bool Byggt { get; init; }
    public int Godkanda { get; init; }
    public int Totalt { get; init; }
    public object? Nasta { get; init; }
    public List<OvningData> Ovningar { get; init; } = new();
    public List<object> Tester { get; init; } = new();
    public List<object> Historik { get; init; } = new();
    public List<object> Kodtips { get; init; } = new();
}
