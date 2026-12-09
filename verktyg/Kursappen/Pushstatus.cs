using System.Diagnostics;

namespace Kursappen;

/// <summary>
/// Håller koll på hur mycket av elevens arbete som INTE är pushat till GitHub.
/// Läraren och autorättningen ser bara det som är pushat, så Kursappen påminner eleven
/// att pusha efter varje uppgift som blir grön.
/// </summary>
public sealed class Pushbevakare(string? rot)
{
    /// <summary>Efter så här lång tid med opushat arbete blir påminnelsen röd.</summary>
    public const int VarnaEfterMinuter = 20;

    private readonly object las = new();
    private Pushstatus? senast;
    private DateTime lastTid;

    /// <summary>När eleven började ha opushat arbete (sedan Kursappen startade). Null när allt är pushat.</summary>
    private DateTime? opushatSedan;

    /// <summary>När Kursappen senast frågade lärarens repo om det finns något nytt.</summary>
    private DateTime fragatLararen = DateTime.MinValue;

    public Pushstatus Status()
    {
        lock (las)
        {
            if (senast != null && DateTime.Now - lastTid < TimeSpan.FromSeconds(5))
            {
                return senast;
            }
            senast = Las();
            lastTid = DateTime.Now;
            return senast;
        }
    }

    private Pushstatus Las()
    {
        if (rot == null || Git("rev-parse --is-inside-work-tree").Trim() != "true")
        {
            return new Pushstatus { KanKolla = false };
        }

        // Ändrade filer som inte är committade (bin, obj och liknande står i .gitignore och räknas inte)
        var andrade = Rader(Git("status --porcelain"));
        // Commits som inte finns på GitHub (på någon gren i origin)
        int.TryParse(Git("rev-list --count HEAD --not --remotes=origin"), out var ejPushade);
        var gren = Git("rev-parse --abbrev-ref HEAD").Trim();

        if (andrade.Count == 0 && ejPushade == 0)
        {
            opushatSedan = null;
        }
        else
        {
            // Hur länge har arbetet legat opushat? Den äldsta opushade commiten, eller när Kursappen
            // först såg en ändring. Är Kursappen nystartad gissar vi med när filerna ändrades.
            var start = opushatSedan ?? DateTime.Now;
            var aldstaCommit = Rader(Git("log --format=%ct HEAD --not --remotes=origin")).LastOrDefault();
            if (long.TryParse(aldstaCommit?.Trim(), out var sekunder))
            {
                start = Min(start, DateTimeOffset.FromUnixTimeSeconds(sekunder).LocalDateTime);
            }
            if (opushatSedan == null)
            {
                foreach (var rad in andrade)
                {
                    var fil = Path.Combine(rot, rad.Length > 3 ? rad[3..].Trim('"') : rad);
                    if (File.Exists(fil))
                    {
                        start = Min(start, File.GetLastWriteTime(fil));
                    }
                }
            }
            opushatSedan = start;
        }

        // Har läraren lagt ut något nytt? Fråga GitHub var tionde minut, i bakgrunden.
        if (DateTime.Now - fragatLararen > TimeSpan.FromMinutes(10))
        {
            fragatLararen = DateTime.Now;
            _ = Task.Run(() =>
            {
                Git("fetch upstream --quiet");
                Git("fetch origin --quiet");
            });
        }
        int.TryParse(Git("rev-list --count HEAD..upstream/main"), out var nytt);
        int.TryParse(Git("rev-list --count HEAD..origin/main"), out var forkenFore);
        var gitmapp = Git("rev-parse --git-dir").Trim();
        gitmapp = Path.IsPathRooted(gitmapp) ? gitmapp : Path.Combine(rot, gitmapp);
        var pagaende =
            Directory.Exists(Path.Combine(gitmapp, "rebase-merge")) || Directory.Exists(Path.Combine(gitmapp, "rebase-apply")) ? "rebase"
            : File.Exists(Path.Combine(gitmapp, "MERGE_HEAD")) ? "merge"
            : File.Exists(Path.Combine(gitmapp, "CHERRY_PICK_HEAD")) ? "cherry-pick"
            : File.Exists(Path.Combine(gitmapp, "REVERT_HEAD")) ? "revert"
            : "";

        var minuter = opushatSedan == null ? 0 : (int)(DateTime.Now - opushatSedan.Value).TotalMinutes;
        return new Pushstatus
        {
            KanKolla = true,
            Gren = gren,
            AndradeFiler = andrade.Count,
            EjPushade = ejPushade,
            SenastePush = SenastePush(gren),
            MinuterOpushat = minuter,
            NyttFranLararen = nytt,
            ForkenFore = forkenFore,
            Pagaende = pagaende,
            Origin = Git("config --get remote.origin.url").Trim(),
            Upstream = Git("config --get remote.upstream.url").Trim(),
            Niva = andrade.Count == 0 && ejPushade == 0 ? "ok" : minuter >= VarnaEfterMinuter ? "varning" : "info",
        };
    }

    /// <summary>När eleven senast pushade från den här datorn, t.ex. "i dag 10:05", eller null.</summary>
    private string? SenastePush(string gren)
    {
        // Git sparar varje ändring av origin/main i en logg. "update by push" är när eleven har pushat.
        foreach (var rad in Rader(Git($"reflog show --date=unix --format=%gd%x09%gs refs/remotes/origin/{gren}")))
        {
            if (!rad.Contains("update by push"))
            {
                continue;
            }
            var start = rad.IndexOf("@{", StringComparison.Ordinal);
            var slut = rad.IndexOf('}', start + 2);
            if (start >= 0 && slut > start && long.TryParse(rad[(start + 2)..slut], out var sekunder))
            {
                var tid = DateTimeOffset.FromUnixTimeSeconds(sekunder).LocalDateTime;
                return tid.Date == DateTime.Today ? $"i dag {tid:HH:mm}"
                    : tid.Date == DateTime.Today.AddDays(-1) ? $"i går {tid:HH:mm}"
                    : tid.ToString("d MMM HH:mm", new System.Globalization.CultureInfo("sv-SE"));
            }
        }
        return null;
    }

    private static DateTime Min(DateTime a, DateTime b) => a < b ? a : b;

    private static List<string> Rader(string text) =>
        text.Split('\n', StringSplitOptions.RemoveEmptyEntries).Select(r => r.TrimEnd('\r')).Where(r => r.Trim().Length > 0).ToList();

    private string Git(string argument)
    {
        try
        {
            var start = new ProcessStartInfo("git", argument)
            {
                WorkingDirectory = rot!,
                RedirectStandardOutput = true,
                RedirectStandardError = true,
            };
            using var process = Process.Start(start)!;
            var utdata = process.StandardOutput.ReadToEnd();
            process.StandardError.ReadToEnd();
            process.WaitForExit();
            return process.ExitCode == 0 ? utdata : ""; // inte Trim: git status börjar ibland med ett mellanslag
        }
        catch (System.ComponentModel.Win32Exception)
        {
            return ""; // git saknas
        }
    }
}

/// <summary>Hur mycket som inte är pushat. Visas som en påminnelse i Kursappen.</summary>
public sealed class Pushstatus
{
    /// <summary>False om mappen inte är ett git-repo eller git saknas.</summary>
    public bool KanKolla { get; init; }
    public string Gren { get; init; } = "";
    public int AndradeFiler { get; init; }
    public int EjPushade { get; init; }
    public string? SenastePush { get; init; }
    public int MinuterOpushat { get; init; }

    /// <summary>Antal commits i lärarens repo som eleven inte har hämtat än.</summary>
    public int NyttFranLararen { get; init; }

    /// <summary>Antal commits i forken som datorn saknar (pushat från annan dator, eller Sync fork på GitHub).</summary>
    public int ForkenFore { get; init; }

    /// <summary>"merge", "rebase", "cherry-pick", "revert" om något har fastnat halvvägs, annars "".</summary>
    public string Pagaende { get; init; } = "";

    /// <summary>Står eleven på en annan gren än main, eller utan gren (detached HEAD)?</summary>
    public bool FelGren => KanKolla && Gren != "main";

    public string Origin { get; init; } = "";
    public string Upstream { get; init; } = "";

    /// <summary>"ok" = allt är pushat, "info" = något är inte pushat, "varning" = inte pushat på länge.</summary>
    public string Niva { get; init; } = "ok";
}
