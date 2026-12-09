using System.Diagnostics;
using System.Text.RegularExpressions;

/// <summary>Kör git-kommandon och löser konflikter.</summary>
public static class Git
{
    public const string Lararen = "OskarRayFrayssinet";
    public const string Reponamn = "learn-csharp-with-oskar";
    public const string LararensRepo = $"https://github.com/{Lararen}/{Reponamn}.git";

    /// <summary>Repots rotmapp. Sätts i början av programmet.</summary>
    public static string Rot { get; set; } = ".";

    /// <summary>Kör git tyst. Ut är vanlig utdata, Fel är git:s meddelanden (även varningar).</summary>
    public static (int Kod, string Ut, string Fel) Kor(string argument, bool utanInloggning = false)
    {
        var start = new ProcessStartInfo("git", argument)
        {
            WorkingDirectory = Rot,
            RedirectStandardOutput = true,
            RedirectStandardError = true,
            StandardOutputEncoding = System.Text.Encoding.UTF8,
            StandardErrorEncoding = System.Text.Encoding.UTF8,
        };
        if (utanInloggning)
        {
            // Fråga aldrig efter inloggning (forks och lärarens repo är publika)
            start.Environment["GIT_TERMINAL_PROMPT"] = "0";
            start.Environment["GCM_INTERACTIVE"] = "never";
        }
        using var process = Process.Start(start)!;
        var ut = process.StandardOutput.ReadToEndAsync();
        var fel = process.StandardError.ReadToEndAsync();
        process.WaitForExit();
        return (process.ExitCode, ut.Result, fel.Result);
    }

    /// <summary>Utdata från git, utan mellanslag och radbrytningar i kanterna.</summary>
    public static string Text(string argument, bool utanInloggning = false) => Kor(argument, utanInloggning).Ut.Trim();

    /// <summary>Ett tal från git, t.ex. rev-list --count. 0 om det inte gick.</summary>
    public static int Tal(string argument) => int.TryParse(Text(argument), out var tal) ? tal : 0;

    public static bool Lyckas(string argument, bool utanInloggning = false) => Kor(argument, utanInloggning).Kod == 0;

    /// <summary>Kör git och visar vad git skriver, indraget.</summary>
    public static (int Kod, string Ut, string Fel) KorSynligt(string argument)
    {
        var resultat = Kor(argument);
        foreach (var rad in Rader(resultat.Ut + "\n" + resultat.Fel))
        {
            if (!rad.Contains("in the working copy of", StringComparison.Ordinal) && !rad.StartsWith("hint:", StringComparison.Ordinal))
            {
                Console.WriteLine("      " + rad);
            }
        }
        return resultat;
    }

    public static List<string> Rader(string text) =>
        text.Split('\n').Select(r => r.TrimEnd('\r')).Where(r => r.Trim().Length > 0).ToList();

    public static string GitMapp => Path.GetFullPath(Path.Combine(Rot, Text("rev-parse --git-dir")));

    /// <summary>GitHub-kontot i en adress, t.ex. "kalle" i https://github.com/kalle/learn-csharp-with-oskar.git</summary>
    public static string? Agare(string? adress)
    {
        var traff = Regex.Match(adress ?? "", @"github\.com[/:]([^/]+)/", RegexOptions.IgnoreCase);
        return traff.Success ? traff.Groups[1].Value : null;
    }

    // -------------------------------------------------------------------------
    // Konflikter
    // -------------------------------------------------------------------------

    /// <summary>Vem som vinner när två versioner har ändrat samma rader.</summary>
    public enum Vinnare
    {
        /// <summary>Elevens filer: elevens version. Lärarens filer: lärarens version. (Vid hämtning från läraren.)</summary>
        EfterAgare,
        /// <summary>Versionen som redan finns på datorn.</summary>
        Min,
        /// <summary>Versionen som slås ihop in.</summary>
        Inkommande,
    }

    /// <summary>
    /// Löser alla konflikter i en pågående merge och committar.
    /// Bara raderna som krockar avgörs av regeln. Övriga ändringar från båda sidor kommer med.
    /// </summary>
    public static bool LosKonflikter(Vinnare regel, List<string> dina, List<string> andras)
    {
        foreach (var fil in Rader(Kor("-c core.quotepath=false diff --name-only --diff-filter=U").Ut))
        {
            var minVinner = regel switch
            {
                Vinnare.Min => true,
                Vinnare.Inkommande => false,
                _ => ArElevensFil(fil),
            };
            var steg = Rader(Kor($"ls-files -u -- \"{fil}\"").Ut)
                .Select(r => r.Split('\t')[0].Split(' ').Last())
                .ToHashSet();
            if (steg.SetEquals(["1", "2", "3"]) && SlaIhopRadForRad(fil, minVinner))
            {
                Kor($"add -- \"{fil}\"");
            }
            else if (steg.Contains(minVinner ? "2" : "3"))
            {
                Kor($"checkout {(minVinner ? "--ours" : "--theirs")} -- \"{fil}\"");
                Kor($"add -- \"{fil}\"");
            }
            else
            {
                Kor($"rm -q -- \"{fil}\""); // den versionen hade tagit bort filen
            }
            (minVinner ? dina : andras).Add(fil);
        }
        if (Rader(Kor("diff --name-only --diff-filter=U").Ut).Count > 0)
        {
            return false;
        }
        return Kor("commit -q --no-edit").Kod == 0;
    }

    /// <summary>Slår ihop filen rad för rad med git merge-file. Där båda har ändrat samma rader vinner en sida.</summary>
    private static bool SlaIhopRadForRad(string fil, bool minVinner)
    {
        var temp = Kor($"checkout-index --stage=all --temp -- \"{fil}\"");
        var filer = temp.Ut.Split('\t')[0].Trim().Split(' ');
        if (temp.Kod != 0 || filer.Length != 3 || filer.Contains("."))
        {
            return false;
        }
        try
        {
            // git merge-file <min> <gemensam> <inkommande>: resultatet hamnar i <min>
            var ihop = Kor($"merge-file {(minVinner ? "--ours" : "--theirs")} \"{filer[1]}\" \"{filer[0]}\" \"{filer[2]}\"");
            if (ihop.Kod is < 0 or >= 128)
            {
                return false;
            }
            File.Copy(Path.Combine(Rot, filer[1]), Path.Combine(Rot, fil), overwrite: true);
            return true;
        }
        finally
        {
            foreach (var temporar in filer)
            {
                File.Delete(Path.Combine(Rot, temporar));
            }
        }
    }

    /// <summary>
    /// Elevens filer: koden i övningarnas bibliotek, Provkör-programmen, Main, svar och egna projekt i 03.
    /// Allt annat (README, guider, tester, labbar, verktyg, solution) är lärarens.
    /// </summary>
    public static bool ArElevensFil(string fil)
    {
        fil = fil.Replace('\\', '/');
        if (fil.StartsWith("Main/", StringComparison.Ordinal)
            || fil.EndsWith("/svar.txt", StringComparison.Ordinal)
            || fil == "06-versionering/CHANGELOG.md"
            || Regex.IsMatch(fil, @"\.Provkor/Program\.cs$"))
        {
            return true;
        }
        if (Regex.IsMatch(fil, @"^03-filstruktur/(?!Verktyg/|Filstruktur\.Tests/|README\.md$)"))
        {
            return true; // HejApp, Kalkylator, RaknaApp och elevens egna solutions
        }
        var traff = Regex.Match(fil, @"^\d\d-[^/]+/([^/]+)/[^/]+\.cs$");
        return traff.Success
            && !traff.Groups[1].Value.EndsWith(".Tests", StringComparison.Ordinal)
            && traff.Groups[1].Value is not ("Konfliktlabb" or "Historiklabb" or "Verktyg");
    }
}
