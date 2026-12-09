# Lär dig C# med Oskar

Övningar i C# som rättas automatiskt. Du skriver koden, pushar till GitHub
och får direkt veta vilka tester som är godkända.

## 🚀 Kom igång – steg för steg

Gör stegen **i ordning**, en gång. Det tar ungefär 20 minuter. Bocka av
efter hand. Fastnar du, se [Om något strular](#om-något-strular) längst ner
i det här avsnittet.

**Så här hänger det ihop.** Koden finns på tre ställen:

```
 LÄRARENS REPO (upstream) ──① Fork──▶ DIN FORK (origin) ──② Clone──▶ DIN DATOR (grenen main)
        │                                    ▲                            │
        │                                    └───────── ③ git push ───────┤  efter varje uppgift
        └──────────────────── ④ hamta-nytt.cmd ──────────────────────────▶┘  när läraren lagt ut nytt
```
Läraren ser det som finns i **din fork**. Mer i [Git-hjälp: så hänger allt ihop](guider/git-hjalp.md).

### Steg 0: Det här behöver du

| Program | Hämta här | Kontrollera i PowerShell |
|---|---|---|
| Ett **GitHub-konto** | github.com → *Sign up* | – |
| **Git** | git-scm.com/downloads | `git --version` |
| **.NET 10 SDK** | dotnet.microsoft.com/download | `dotnet --version` ska börja med `10.` |
| **Visual Studio 2026 Community** (kryssa i *.NET desktop development*) eller **VS Code** med tillägget *C# Dev Kit* | visualstudio.microsoft.com | – |

Öppna **PowerShell**: tryck på Windows-tangenten, skriv `powershell` och tryck Enter.

### Steg 1: Forka repot
Klicka på **Fork** uppe till höger på den här sidan och sedan på **Create fork**.
Nu har du en egen kopia. Kontrollera att det står **ditt-namn / learn-csharp-with-oskar** överst.

### Steg 2: Slå på autorättningen
I **din fork**: gå till fliken **Actions** och klicka på den gröna knappen
**I understand my workflows, go ahead and enable them**.
*(Hoppar du över det här rättas ingenting när du pushar.)*

### Steg 3: Klona din fork till datorn

> ⚠ **Klona din fork, inte lärarens repo.** Adressen ska innehålla **ditt** GitHub-namn,
> inte `OskarRayFrayssinet`. Klonar du lärarens repo går det inte att pusha, och
> läraren ser inte hur långt du har kommit.

Byt `DITT-NAMN` mot **ditt eget** GitHub-namn:
```powershell
mkdir C:\github-repos
cd C:\github-repos
git clone https://github.com/DITT-NAMN/learn-csharp-with-oskar.git
cd learn-csharp-with-oskar
```

### Steg 4: Koppla till lärarens repo
Då kan du hämta nya övningar när läraren lägger ut dem:
```powershell
git remote add upstream https://github.com/OskarRayFrayssinet/learn-csharp-with-oskar.git
git remote -v
```
Kontrollera att `origin` har **ditt** namn och `upstream` har lärarens:
```
origin    https://github.com/DITT-NAMN/learn-csharp-with-oskar.git (fetch)
origin    https://github.com/DITT-NAMN/learn-csharp-with-oskar.git (push)
upstream  https://github.com/OskarRayFrayssinet/learn-csharp-with-oskar.git (fetch)
upstream  https://github.com/OskarRayFrayssinet/learn-csharp-with-oskar.git (push)
```
Står det `OskarRayFrayssinet` på raderna med `origin`? Då har du klonat lärarens repo.
Se [Om något strular](#om-något-strular). Kursappen varnar också med en röd ruta.

### Steg 5: Tala om vem du är för git
Använd samma e-post som på GitHub:
```powershell
git config --global user.name "Förnamn Efternamn"
git config --global user.email "din-epost@exempel.se"
git config --global pull.rebase false
```
*(Sista raden gör att `git pull` slår ihop med en merge. Det är så kursen fungerar.)*

### Steg 6: Installera Kursappen
Dubbelklicka på **`installera.cmd`** i repomappen (eller skriv `.\installera.cmd`
i PowerShell). Då får du programmet **Kursappen** i Start-menyn och på skrivbordet.

Kursappen visar hur långt du har kommit och **uppdateras av sig själv när du
sparar**. Den har också en uppslagsbok och tar emot lärarens exit tickets. Låt
den vara igång under lektionen.

### Steg 7: Öppna övningarna
```powershell
start learn-csharp-with-oskar.sln
```
Visual Studio öppnas med alla övningar. *(VS Code: skriv `code .` i stället.)*

### Steg 8: Sätt igång
1. Läs **[Så jobbar du i kursen](guider/sa-jobbar-du.md)**. Den förklarar hur allt hänger ihop.
2. Öppna **[övning 01](01-grunder)** och börja med uppgift 1.
3. **Kör programmet** för övning 01 innan du skriver någon kod: högerklicka på
   `Grunder.Provkor` → **Set as Startup Project** → **▶ Start**. Du ska se en lista
   där varje rad slutar med *(inte gjord än)*. Det betyder att allt fungerar.
4. Vill du prova egen kod eller anropa dina metoder med egna värden? Använd
   **[Main](Main)**, se [nedan](#main--kör-din-egen-kod).

✅ **Du är klar med uppstarten när:** Kursappen visar ditt namn och övningarna,
och Visual Studio visar projekten i Solution Explorer.

### Om något strular

> **Något med git, push, pull eller grenar? Dubbelklicka på `git-hjalp.cmd` i repomappen.**
> Den visar hur allt är kopplat, hittar felet och rättar det. Inget av ditt arbete försvinner.
> Alla felmeddelanden och vad de betyder: [Git-hjälp](guider/git-hjalp.md#felmeddelanden-och-vad-du-gör).

| Problem | Lösning |
|---|---|
| `git` eller `dotnet` känns inte igen | Installera programmet (steg 0) och **starta om PowerShell** |
| `git push` ger `403` eller *Permission … denied*, eller Kursappen visar en röd ruta om lärarens repo | Du har klonat lärarens repo i stället för din fork. Ditt arbete finns kvar. Kör **`git-hjalp.cmd`**, eller koppla om för hand (byt `DITT-NAMN`):<br>`git remote set-url origin https://github.com/DITT-NAMN/learn-csharp-with-oskar.git`<br>`git remote add upstream https://github.com/OskarRayFrayssinet/learn-csharp-with-oskar.git`<br>`git push -u origin main`<br>Har du ingen fork än: klicka **Fork** på lärarens repo först |
| `git push` nämner `workflow` och `scope` | Logga in på GitHub igen: `cmdkey /delete:git:https://github.com` och sedan `git push`. Välj inloggning i webbläsaren |
| Testerna står som *Not Run* i Visual Studio | Windows-skyddet *Smart App Control* stoppar testerna. Visa läraren |
| ▶ ger felet *class library cannot be started* | Högerklicka på **Main** eller ett `Provkor`-projekt → **Set as Startup Project** |
| `git pull` ger `CONFLICT`, eller *Your local changes would be overwritten by merge* | Kör `.\hamta-nytt.cmd`. Det sparar ditt arbete och löser konflikten |
| Du står på fel gren, eller *detached HEAD* | Kör `git-hjalp.cmd`. Den flyttar ditt arbete till `main` |
| `git push` ger *rejected* eller *fetch first* | Kör `git-hjalp.cmd`, eller `git pull --no-rebase --no-edit` och sedan `git push` |
| Kursappen hittar inte lärarpanelen | Klicka på lärarstatusen i Kursappen och skriv in adressen som läraren visar |
| Annat | Läs [Så jobbar du i kursen](guider/sa-jobbar-du.md#när-något-går-fel), fråga en kompis, räck upp handen |

---

## Varje lektion

```
 Starta       Hämta nytt  →  ┌─▶ Läs  →  Skriv kod  →  KÖR PROGRAMMET  →  Testa  →  Commit + PUSH ─┐
 Kursappen    från läraren   │   uppgift              (▶, ska visa     (Kursappen  (efter VARJE    │
                             │                         RÄTT)            visar live)  uppgift)       │
                             └──────────────────────────── nästa uppgift ◀──────────────────────────┘
```

```powershell
cd C:\github-repos\learn-csharp-with-oskar
.\hamta-nytt.cmd                                # 1. hämta nytt från läraren (om Kursappen säger det)
start learn-csharp-with-oskar.sln               # 2. öppna övningarna
# ... jobba med EN uppgift, Kursappen visar dina resultat medan du sparar ...
git add .                                       # 3. välj alla ändringar
git commit -m "Löste uppgift 3"                 # 4. spara en version
git push                                        # 5. skicka in, rättningen startar
# ... och så igen för nästa uppgift
```

> **📤 Pusha efter varje uppgift som blir grön, inte bara i slutet av lektionen.**
> Läraren ser bara det du har pushat. Gröna tester i Kursappen eller Visual Studio
> syns inte för läraren förrän du pushar. Pushen är också en säkerhetskopia om datorn
> krånglar. Kursappen visar en gul ruta när du har något som inte är pushat, och den
> blir röd efter 20 minuter.

## Main – kör din egen kod

Projektet **[Main](Main)** är din lekplats. Där kan du skriva vilken kod du vill och
**anropa dina metoder från övningarna**, till exempel `Ovningar.StorstAvTva(3, 8)`.
Main rättas inte.

- **Kör:** högerklicka på **Main** → **Set as Startup Project** → **▶ Start**, eller
  `dotnet run --project Main`.
- **`Main/Program.cs`** är där programmet börjar. Där finns exempel på hur man anropar
  en metod i en **annan fil** (`MinaMetoder.cs`) och i ett **annat projekt** (`using Grunder;`).
- Läs mer i [Main/README.md](Main/README.md).

## Användbara kommandon

Kör kommandona i PowerShell i repots rotmapp
(`cd C:\github-repos\learn-csharp-with-oskar`). Behöver du slå upp
något annat, använd **[Uppslagsboken](uppslagsbok.html)**.

### Kursappen
| Kommando | Gör |
|---|---|
| Ikonen **Kursappen** | Starta din dashboard (efter `installera.cmd`) |
| `.\dashboard.cmd` | Starta Kursappen utan att installera den |
| `.\installera.cmd` | Installera, eller uppdatera efter att du har hämtat nytt från läraren |
| `.\avinstallera.cmd` | Ta bort Kursappen (din kod påverkas inte) |

### Git
| Kommando | Gör |
|---|---|
| `git status` | Vad har ändrats? Vad är nästa steg? **Kör den ofta.** |
| `git log --oneline --graph` | Visa historiken |
| `git diff` | Visa exakt vilka rader du har ändrat |
| `git restore <fil>` | Ångra ändringar i en fil som inte är committade |
| `git commit --amend --no-edit` | Lägg till glömda ändringar i senaste commit (före push) |
| `git merge --abort` | Avbryt en merge med konflikter |
| `git remote -v` | Visa vart `origin` och `upstream` pekar |
| `.\git-hjalp.cmd` | **Visa hur allt är kopplat och rätta problem** |
| `.\hamta-nytt.cmd` | Hämta nytt från läraren, lös konflikter och pusha |

### .NET
| Kommando | Gör |
|---|---|
| `dotnet build` | Bygg allt och visa fel |
| `dotnet test 01-grunder/Grunder.Tests` | Kör testerna för **en** övning (här 01). Det räcker |
| `dotnet test` | Kör alla tester i alla övningar (tar längre tid) |
| `dotnet run --project 04-traning/Traning.Provkor` | **Kör programmet** för en övning (här 04). Gör det före testerna |
| `dotnet run --project Main` | Kör **Main**, din egen kod |
| `dotnet format 01-grunder/Grunder` | Rätta formatering och kodstil automatiskt |

### Labbarna
| Kommando | Gör |
|---|---|
| `dotnet run --project 05-konflikter/Konfliktlabb` | Öva på merge-konflikter (meny) |
| `dotnet run --project 07-historik/Historiklabb` | Öva på att rätta gammal historik (meny) |
| `.\kontrollera.cmd` | Kontrollera ditt scenario (i scenariots mapp) |

### Visual Studio
| Tangent | Gör |
|---|---|
| **Ctrl+Shift+B** | Bygg |
| **F5** / **Ctrl+F5** | Kör med / utan debugger |
| Högerklicka på `Grunder.Tests` → **Run Tests** | Kör testerna för en övning (här 01) |
| **F9** | Brytpunkt |
| **Ctrl+K, Ctrl+D** | Formatera filen |
| **Ctrl+.** | Snabbfix (glödlampan) |

## Övningar

| Nr | Övning | Läs först |
|---|---|---|
| 01 | [Grunder – villkor, loopar och arrayer](01-grunder) | [Variabler](guider/variabler-och-datatyper.md), [Villkor och loopar](guider/villkor-och-loopar.md), [Metoder](guider/metoder.md) |
| 02 | [Sortera en lista](02-sortera-lista) | [Villkor och loopar](guider/villkor-och-loopar.md), [Testkör](guider/testkora.md) |
| 03 | [Filstrukturen i C#](03-filstruktur) | [Filstrukturen](guider/filstruktur.md), [Recept: skapa projekt](guider/skapa-projekt.md) |
| 04 | [Träning – 40 små uppgifter](04-traning) | [Variabler](guider/variabler-och-datatyper.md), [Villkor och loopar](guider/villkor-och-loopar.md) |
| 05 | [Merge-konflikter](05-konflikter) | [Merge-konflikter](guider/merge-konflikter.md), [Git och GitHub](guider/git-och-github.md) |
| 06 | [Versionering](06-versionering) | [Versionering](guider/versionering.md) |
| 07 | [Rätta gammal historik](07-historik) | [Ändra och ångra historik](guider/andra-historik.md) |

## Guider

Alla guider finns i **[guider/](guider/README.md)**. Läs de fem första innan du börjar:

| Guide | Handlar om |
|---|---|
| [Så jobbar du i kursen](guider/sa-jobbar-du.md) | Arbetsgången, reglerna, när något går fel |
| [Git och GitHub](guider/git-och-github.md) | Commit, push, pull, fork och vad allt betyder |
| [Git-hjälp: så hänger allt ihop](guider/git-hjalp.md) | Upstream, origin, grenar, och vad du gör vid varje felmeddelande |
| [Så fungerar C#](guider/sa-fungerar-csharp.md) | Från kod till program, tre sorters fel |
| [Tester och autorättning](guider/tester-och-autorattning.md) | Vad som händer när du pushar |
| [Visual Studio och VS Code](guider/visual-studio-och-vscode.md) | Fönstren, kortkommandon, köra och debugga |
| [Variabler och datatyper](guider/variabler-och-datatyper.md) | `int`, `double`, `string`, att räkna |
| [Villkor, loopar och arrayer](guider/villkor-och-loopar.md) | `if`, `for`, `while`, arrayer |
| [Metoder](guider/metoder.md) | Parametrar och returvärden |
| [Testkör din kod själv](guider/testkora.md) | Provkör, debuggern, läsa testfel |
| [Filstrukturen i C#](guider/filstruktur.md) | Solution, projekt, program eller bibliotek |
| [Recept: skapa projekt](guider/skapa-projekt.md) | Bygga eget program och bibliotek |
| [Kodstandard och automatiska tips](guider/kodstandard.md) | Namn, klamrar, formatering och tipsen du får |
| [Merge-konflikter](guider/merge-konflikter.md) | Varför konflikter uppstår och hur du löser dem |
| [Versionering](guider/versionering.md) | MAJOR.MINOR.PATCH, ändringslogg och taggar |
| [Ändra och ångra historik](guider/andra-historik.md) | amend, revert, rebase -i, cherry-pick, bisect, reflog |

## Så jobbar du med en övning

1. Öppna övningens mapp och läs dess README.
2. **Skriv din kod** i den fil som README:n anger. **Ändra inte i testfilerna.**
3. **Kör programmet.** Högerklicka på övningens `Provkor`-projekt → **Set as Startup Project** → **▶ Start**
   (eller `dotnet run --project 01-grunder/Grunder.Provkor`). Programmet kör din kod och visar
   *ditt svar* bredvid vad det *ska bli*. Raden för uppgiften ska visa `RÄTT`.
4. **Kör testerna för övningen** först när programmet visar `RÄTT`: högerklicka på övningens
   `Tests`-projekt i Solution Explorer (t.ex. `Grunder.Tests`) → **Run Tests**. Kör inte alla
   tester i alla övningar, det tar längre tid och visar en massa rött från övningar du inte har börjat på.
   Testerna provar fler värden än programmet, till exempel 0 och tomma listor.
   *(Kursappen kör testerna för övningen av sig själv varje gång du sparar.)*
5. Spara, committa och pusha:
   ```bash
   git add .
   git commit -m "Löste uppgift 1"
   git push
   ```
6. Gå till fliken **Actions** i din fork och klicka på den senaste körningen.
   Där ser du en tabell med alla tester:
   - ✅ = godkänt
   - ❌ = inte godkänt än

   På forkens startsida syns resultatet också som en grön bock ✓ eller ett rött kryss ✗
   bredvid din senaste commit.

### Varför köra programmet, och inte bara testerna?

| | ▶ Kör programmet | 🧪 Kör testerna |
|---|---|---|
| Vad händer? | Din kod körs på riktigt, och du **ser** vad den gör | Testerna kör din kod i bakgrunden och svarar rätt eller fel |
| Vad ser du? | *Ditt svar* bredvid vad det *ska bli*, rad för rad | Grönt eller rött |
| Vem väljer värdena? | Du (ändra under *Prova själv*) | Läraren |
| När? | **Först**, efter varje uppgift | **Sedan**, när programmet visar `RÄTT` |

Ett riktigt program är det man bygger. Testerna finns för att kontrollera det.
Kör du bara testerna lär du dig gissa tills det blir grönt, i stället för att
förstå vad koden gör. **Kursappen visar när du senast körde programmet för varje övning.**

### Vad gör att ett program kan köras?

Bara ett **program** kan startas med ▶. I varje övning är det `Provkor`-projektet:

- Projektfilen (`.csproj`) har raden `<OutputType>Exe</OutputType>`.
- Det har en **startpunkt**: filen `Program.cs`. Där börjar datorn, på första kodraden, och kör rad för rad nedåt.

Projektet där du skriver dina lösningar är ett **klassbibliotek**. Det har ingen startpunkt
och kan inte köras själv. Programmet *anropar* metoderna i det. Läs mer i
[guiden om filstrukturen](guider/filstruktur.md).

Du kan pusha hur många gånger du vill. Varje push rättas på nytt.

### Testa på din egen dator (valfritt)
Har du .NET 10 SDK installerat kan du köra testerna innan du pushar:
```bash
dotnet test
```

---

## Nya övningar från läraren

Läraren lägger till nya övningar och rättelser i sitt repo. De kommer
**inte** automatiskt till din fork, så du hämtar dem själv.

### Kolla om det finns uppdateringar

Inget av sätten nedan ändrar något i dina filer.

**På GitHub (enklast):** öppna din fork. Ovanför fillistan står något av följande:

| Det står | Betyder |
|---|---|
| *This branch is up to date with …* | Inga uppdateringar |
| *This branch is **3 commits behind** …* | Det finns 3 nya ändringar från läraren |
| *This branch is 2 commits ahead of …* | Bara dina egna ändringar, inget nytt från läraren |
| *… ahead of, 3 commits behind …* | Både och. Det finns uppdateringar att hämta |

Klicka på länken **"3 commits behind"** för att se vad läraren har ändrat.

**I PowerShell:**
```bash
git fetch upstream
git log --oneline HEAD..upstream/main
```
- `git fetch upstream` kollar vad som finns hos läraren, men ändrar ingenting i dina filer.
- `git log …` listar ändringarna som du inte har hämtat än, till exempel:
  ```
  a1b2c3d Ny övning: 04-strängar
  ```
- **Skrivs ingenting ut** finns det inga uppdateringar.

Vill du också se vilka filer som har ändrats:
```bash
git diff --stat HEAD...upstream/main
```

### Hämta uppdateringarna

Kursappen visar en blå ruta när läraren har lagt ut något nytt. Dubbelklicka då på
**`hamta-nytt.cmd`** i repomappen, eller kör i PowerShell:
```powershell
cd C:\github-repos\learn-csharp-with-oskar
.\hamta-nytt.cmd
```
Skriptet gör allt i ordning:
1. **Sparar ditt arbete** i en commit.
2. **Hämtar** lärarens nya version och slår ihop den med din.
3. **Löser konflikter** av sig själv. I **dina** filer (din kod, `Provkor`, `Main`, `svar.txt`)
   vinner din version där du och läraren har ändrat samma rader. I **lärarens** filer
   (README, guider, tester, verktyg) används lärarens version.
4. **Pushar**, så att läraren ser att du har det nya.

Har du redan kört `git pull` och fått `CONFLICT`? Kör `.\hamta-nytt.cmd` ändå. Det löser
konflikten som pågår. Står det något i rött: läs vad det står, och räck upp handen om du fastnar.

<details>
<summary>Utan skriptet (samma sak för hand)</summary>

```bash
git add .
git commit -m "Mitt arbete"
git pull --no-rebase --no-edit upstream main
git push
```
Står det `CONFLICT`: kör `.\hamta-nytt.cmd`, eller läs [Merge-konflikter](guider/merge-konflikter.md).
</details>
