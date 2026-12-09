/// <summary>Ritar hur lärarens repo, elevens dator och elevens fork hänger ihop, med läget för varje del.</summary>
public static class Bild
{
    public static void Rita(Lage l)
    {
        Console.WriteLine();
        Ruta("LÄRARENS REPO", "upstream", $"github.com/{Git.Lararen}/{Git.Reponamn}",
        [
            !l.UpstreamOk ? Fel(l.Upstream == null ? "inte kopplat till datorn" : $"fel adress: {l.Upstream}")
                : !l.UpstreamNas ? Varning("kopplat, men gick inte att nå just nu (internet?)")
                : Bra("kopplat"),
            l.NyttFranLararen > 0 ? Varning($"{l.NyttFranLararen} {Plural(l.NyttFranLararen, "ny ändring", "nya ändringar")} från läraren att hämta") : null,
        ]);
        Pil("hämta nytt till datorn:  hamta-nytt.cmd");

        Ruta("DIN DATOR", "", Git.Rot,
        [
            l.Pagaende.Length > 0 ? Fel($"en {l.Pagaende} har fastnat halvvägs" + (l.Konflikter > 0 ? $" ({l.Konflikter} {Plural(l.Konflikter, "fil", "filer")} med konflikt)" : ""))
                : l.Detached ? Fel("ingen gren (detached HEAD). Du tittar på en gammal version")
                : l.Gren != "main" ? Fel($"du står på grenen \"{l.Gren}\", men ska stå på main")
                : Bra("gren: main"),
            string.IsNullOrEmpty(l.Namn) || string.IsNullOrEmpty(l.Epost) ? Fel("git vet inte vem du är (namn och e-post)") : Bra($"du är {l.Namn}"),
            l.AndradeFiler > 0 ? Varning($"{l.AndradeFiler} {Plural(l.AndradeFiler, "ändrad fil som inte är committad", "ändrade filer som inte är committade")}") : null,
            l.InbaddadeRepon.Count > 0 ? Fel($"repo inuti repot: {string.Join(", ", l.InbaddadeRepon)}") : null,
        ]);
        Pil("skicka till forken:  git add .  →  git commit  →  git push");

        Ruta("DIN FORK", "origin", l.ForkAgare != null ? $"github.com/{l.ForkAgare}/{Git.Reponamn}" : "(okänd)",
        [
            l.Origin == null ? Fel("datorn är inte kopplad till någon fork")
                : l.OriginArLararens ? Fel("origin pekar på LÄRARENS repo, inte på din fork. Du kan inte pusha")
                : !l.ForkNas ? Fel("hittar inte forken på GitHub. Har du forkat? Stämmer namnet?")
                : Bra("finns på GitHub"),
            l.EjPushade > 0 ? Varning($"{l.EjPushade} {Plural(l.EjPushade, "commit på datorn som inte är pushad", "commits på datorn som inte är pushade")}") : null,
            l.ForkenFore > 0 ? Varning($"forken har {l.ForkenFore} {Plural(l.ForkenFore, "commit", "commits")} som datorn saknar") : null,
            l.ForkNas && l.EjPushade == 0 && l.ForkenFore == 0 && l.AndradeFiler == 0 && l.Pagaende.Length == 0
                ? Bra("allt är pushat") : null,
        ]);
        Pil("läraren läser din fork");

        Console.WriteLine("    LÄRARENS DASHBOARD  visar det som finns i din fork: hur många tester som är gröna.");
        Console.WriteLine("                        Det som bara finns på datorn ser läraren inte.");
        Console.WriteLine();
    }

    private static void Ruta(string rubrik, string remote, string adress, (ConsoleColor, string)?[] rader)
    {
        Console.Write("  ┃ ");
        Console.ForegroundColor = ConsoleColor.Cyan;
        Console.Write(rubrik);
        Console.ResetColor();
        Console.WriteLine(remote.Length > 0 ? $"   ({remote})" : "");
        Console.WriteLine($"  ┃ {adress}");
        foreach (var rad in rader)
        {
            if (rad is var (farg, text))
            {
                Console.Write("  ┃ ");
                Console.ForegroundColor = farg;
                Console.WriteLine(text);
                Console.ResetColor();
            }
        }
    }

    private static void Pil(string text)
    {
        Console.WriteLine("        │");
        Console.ForegroundColor = ConsoleColor.DarkGray;
        Console.WriteLine($"        │  {text}");
        Console.ResetColor();
        Console.WriteLine("        ▼");
    }

    private static (ConsoleColor, string) Bra(string text) => (ConsoleColor.Green, "✓ " + text);
    private static (ConsoleColor, string) Varning(string text) => (ConsoleColor.Yellow, "! " + text);
    private static (ConsoleColor, string) Fel(string text) => (ConsoleColor.Red, "✗ " + text);
    public static string Plural(int antal, string en, string flera) => antal == 1 ? en : flera;
}
