using System.Diagnostics;
using System.Text.Json;

namespace Kursappen;

/// <summary>
/// Elevens inställningar. Sparas i %APPDATA%\Kursappen\installningar.json
/// (på Mac/Linux i ~/.config/Kursappen).
/// </summary>
public sealed class Installningar
{
    public string Id { get; set; } = Guid.NewGuid().ToString("N")[..12];
    public string? Namn { get; set; }
    public string? Repo { get; set; }

    /// <summary>Lärarpanelens adress. Tomt = hitta den automatiskt i nätverket.</summary>
    public string? Lararpanel { get; set; }

    private static string Mapp
    {
        get
        {
            var bas = Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData, Environment.SpecialFolderOption.Create);
            if (string.IsNullOrEmpty(bas))
            {
                bas = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.UserProfile), ".config");
            }
            return Path.Combine(bas, "Kursappen");
        }
    }

    private static string Fil => Path.Combine(Mapp, "installningar.json");

    public static Installningar Las()
    {
        try
        {
            if (File.Exists(Fil))
            {
                return JsonSerializer.Deserialize<Installningar>(File.ReadAllText(Fil)) ?? new Installningar();
            }
        }
        catch (JsonException)
        {
            // trasig fil: börja om
        }
        var ny = new Installningar();
        ny.Spara();
        return ny;
    }

    public void Spara()
    {
        Directory.CreateDirectory(Mapp);
        File.WriteAllText(Fil, JsonSerializer.Serialize(this, new JsonSerializerOptions { WriteIndented = true }));
    }

    /// <summary>Elevens namn: det man har skrivit i appen, annars git-namnet, annars Windows-användaren.</summary>
    public string VisningsNamn(string rot)
    {
        if (!string.IsNullOrWhiteSpace(Namn))
        {
            return Namn.Trim();
        }
        try
        {
            var start = new ProcessStartInfo("git", "config user.name") { WorkingDirectory = rot, RedirectStandardOutput = true };
            using var process = Process.Start(start)!;
            var namn = process.StandardOutput.ReadToEnd().Trim();
            process.WaitForExit();
            if (namn.Length > 0)
            {
                return namn;
            }
        }
        catch (System.ComponentModel.Win32Exception)
        {
            // git saknas
        }
        return Environment.UserName;
    }

    /// <summary>Lärarens GitHub-konto, där kursrepot ligger. Ingen elev får ha det som origin.</summary>
    public const string Lararen = "OskarRayFrayssinet";

    private GitKoppling? koppling;
    private DateTime koppladLast;

    /// <summary>
    /// Elevens GitHub-namn, taget från adressen till forken (git remote origin),
    /// t.ex. "kalle99" ur https://github.com/kalle99/learn-csharp-with-oskar.git.
    /// Läraren använder det för att koppla ihop Kursappen med elevens fork.
    /// Pekar origin på lärarens repo blir det tomt (det är inte elevens namn).
    /// </summary>
    public string GithubNamn(string? rot) => Git(rot).OriginFel ? "" : Git(rot).Origin;

    /// <summary>Hur repot är kopplat till GitHub. Läses om högst var 20:e sekund.</summary>
    public GitKoppling Git(string? rot)
    {
        if (koppling != null && DateTime.Now - koppladLast < TimeSpan.FromSeconds(20))
        {
            return koppling;
        }
        var origin = Agare(rot, "origin");
        var upstream = Agare(rot, "upstream");
        var originFel = origin.Length > 0
            && (string.Equals(origin, Lararen, StringComparison.OrdinalIgnoreCase)
                || string.Equals(origin, upstream, StringComparison.OrdinalIgnoreCase));
        koppling = new GitKoppling(origin, upstream, originFel, upstream.Length == 0);
        koppladLast = DateTime.Now;
        return koppling;
    }

    /// <summary>Ägaren i adressen till en remote, t.ex. "kalle99". Tom om remoten saknas.</summary>
    private static string Agare(string? rot, string remote)
    {
        if (rot == null)
        {
            return "";
        }
        try
        {
            var start = new ProcessStartInfo("git", $"config --get remote.{remote}.url")
            {
                WorkingDirectory = rot,
                RedirectStandardOutput = true,
                RedirectStandardError = true,
            };
            using var process = Process.Start(start)!;
            var adress = process.StandardOutput.ReadToEnd().Trim();
            process.WaitForExit();
            var traff = System.Text.RegularExpressions.Regex.Match(adress, @"github\.com[:/]([A-Za-z0-9-]+)/");
            return traff.Success ? traff.Groups[1].Value : "";
        }
        catch (System.ComponentModel.Win32Exception)
        {
            return ""; // git saknas
        }
    }

    /// <summary>Hittar repots rotmapp: från --repo, från inställningarna eller genom att gå uppåt från programmet.</summary>
    public static string? HittaRepo(string? franArgument, string? sparat)
    {
        foreach (var kandidat in new[] { franArgument, sparat })
        {
            if (kandidat != null && File.Exists(Path.Combine(kandidat, "learn-csharp-with-oskar.sln")))
            {
                return Path.GetFullPath(kandidat);
            }
        }
        var mapp = new DirectoryInfo(AppContext.BaseDirectory);
        while (mapp != null)
        {
            if (File.Exists(Path.Combine(mapp.FullName, "learn-csharp-with-oskar.sln")))
            {
                return mapp.FullName;
            }
            mapp = mapp.Parent;
        }
        return null;
    }
}

/// <summary>Repots koppling till GitHub: vem som äger origin och upstream, och om något är fel.</summary>
public sealed record GitKoppling(string Origin, string Upstream, bool OriginFel, bool UpstreamSaknas);
