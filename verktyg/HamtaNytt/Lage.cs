/// <summary>Hur elevens repo är kopplat och vad som pågår just nu.</summary>
public sealed class Lage
{
    public string? Namn { get; init; }
    public string? Epost { get; init; }

    public string? Origin { get; init; }
    public string? ForkAgare { get; init; }
    public bool OriginArLararens { get; init; }
    /// <summary>Gick det att läsa från forken på GitHub?</summary>
    public bool ForkNas { get; init; }

    public string? Upstream { get; init; }
    public bool UpstreamOk { get; init; }
    public bool UpstreamNas { get; init; }

    /// <summary>Grenen eleven står på, eller "" om HEAD är lös (detached).</summary>
    public string Gren { get; init; } = "";
    public bool Detached => Gren.Length == 0;
    public bool HarMain { get; init; }
    /// <summary>Finns det commits i den lösa HEAD eller den andra grenen som inte finns i main?</summary>
    public int CommitsUtanforMain { get; init; }

    /// <summary>"merge", "rebase", "cherry-pick", "revert" eller "".</summary>
    public string Pagaende { get; init; } = "";
    public int Konflikter { get; init; }

    public int AndradeFiler { get; init; }
    public List<string> InbaddadeRepon { get; init; } = [];

    public bool SparasMotOrigin { get; init; }
    public bool HarOriginMain { get; init; }

    // Om forken och lärarens repo gick att nå senast det hämtades (så att varje steg inte behöver hämta igen)
    private static string? senastOrigin;
    private static bool senastForkNas;
    private static bool senastUpstreamNas;
    /// <summary>Commits på datorns main som inte finns i forken.</summary>
    public int EjPushade { get; init; }
    /// <summary>Commits i forken som inte finns på datorn (pushat från en annan dator, eller ändrat på GitHub).</summary>
    public int ForkenFore { get; init; }
    /// <summary>Commits från läraren som inte är hämtade.</summary>
    public int NyttFranLararen { get; init; }

    /// <summary>Läser av läget. hamta = hämta först från GitHub, så att jämförelserna stämmer.</summary>
    public static Lage Las(bool hamta)
    {
        var origin = Git.Kor("config --get remote.origin.url").Kod == 0 ? Git.Text("config --get remote.origin.url") : null;
        var upstream = Git.Kor("config --get remote.upstream.url").Kod == 0 ? Git.Text("config --get remote.upstream.url") : null;
        var forkAgare = Git.Agare(origin);
        var originArLararens = string.Equals(forkAgare, Git.Lararen, StringComparison.OrdinalIgnoreCase);
        var upstreamOk = string.Equals(Git.Agare(upstream), Git.Lararen, StringComparison.OrdinalIgnoreCase);

        var forkNas = origin != null && !originArLararens && origin == senastOrigin && senastForkNas;
        var upstreamNas = upstreamOk && senastUpstreamNas;
        if (hamta)
        {
            forkNas = origin != null && !originArLararens && Git.Lyckas("fetch -q origin", utanInloggning: true);
            upstreamNas = upstreamOk && Git.Lyckas("fetch -q upstream", utanInloggning: true);
            senastOrigin = origin;
            senastForkNas = forkNas;
            senastUpstreamNas = upstreamNas;
        }

        var gren = Git.Kor("symbolic-ref -q --short HEAD").Kod == 0 ? Git.Text("symbolic-ref -q --short HEAD") : "";
        var harMain = Git.Lyckas("rev-parse -q --verify refs/heads/main");
        var utanfor = gren != "main" && harMain ? Git.Tal("rev-list --count main..HEAD") : 0;

        var gitmapp = Git.GitMapp;
        var pagaende =
            Directory.Exists(Path.Combine(gitmapp, "rebase-merge")) || Directory.Exists(Path.Combine(gitmapp, "rebase-apply")) ? "rebase"
            : File.Exists(Path.Combine(gitmapp, "MERGE_HEAD")) ? "merge"
            : File.Exists(Path.Combine(gitmapp, "CHERRY_PICK_HEAD")) ? "cherry-pick"
            : File.Exists(Path.Combine(gitmapp, "REVERT_HEAD")) ? "revert"
            : "";

        // Inbäddade repon: mappar med en egen .git, som git bara sparar som en tom länk
        var inbaddade = Git.Rader(Git.Kor("ls-files -s").Ut)
            .Where(r => r.StartsWith("160000 ", StringComparison.Ordinal))
            .Select(r => r.Split('\t').Last())
            .ToList();
        foreach (var rad in Git.Rader(Git.Kor("status --porcelain").Ut))
        {
            var sokvag = rad.Length > 3 ? rad[3..].Trim('"').TrimEnd('/') : "";
            if (rad.StartsWith("??", StringComparison.Ordinal) && sokvag.Length > 0
                && Directory.Exists(Path.Combine(Git.Rot, sokvag, ".git")) && !inbaddade.Contains(sokvag))
            {
                inbaddade.Add(sokvag);
            }
        }

        var sparas = Git.Text("rev-parse --abbrev-ref main@{upstream}") == "origin/main";
        var harOriginMain = Git.Lyckas("rev-parse -q --verify refs/remotes/origin/main");
        var harUpstreamMain = Git.Lyckas("rev-parse -q --verify refs/remotes/upstream/main");
        var bas = harMain ? "main" : "HEAD";

        return new Lage
        {
            Namn = Git.Text("config user.name"),
            Epost = Git.Text("config user.email"),
            Origin = origin,
            ForkAgare = forkAgare,
            OriginArLararens = originArLararens,
            ForkNas = forkNas,
            Upstream = upstream,
            UpstreamOk = upstreamOk,
            UpstreamNas = upstreamNas,
            Gren = gren,
            HarMain = harMain,
            CommitsUtanforMain = utanfor,
            Pagaende = pagaende,
            Konflikter = Git.Rader(Git.Kor("diff --name-only --diff-filter=U").Ut).Count,
            AndradeFiler = Git.Rader(Git.Kor("status --porcelain").Ut).Count,
            InbaddadeRepon = inbaddade,
            SparasMotOrigin = sparas,
            HarOriginMain = harOriginMain,
            EjPushade = harOriginMain && !originArLararens ? Git.Tal($"rev-list --count origin/main..{bas}") : 0,
            ForkenFore = harOriginMain && !originArLararens ? Git.Tal($"rev-list --count {bas}..origin/main") : 0,
            NyttFranLararen = harUpstreamMain ? Git.Tal($"rev-list --count {bas}..upstream/main") : 0,
        };
    }
}
