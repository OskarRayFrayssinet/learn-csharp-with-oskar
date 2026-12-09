# Git-hjälp: så hänger allt ihop, och så löser du problem

> **Har något gått snett med git? Dubbelklicka på `git-hjalp.cmd` i repomappen.**
> Den ritar upp hur din dator, din fork och lärarens repo är kopplade, letar
> efter problem och rättar dem när du svarar **J**. Inget av ditt arbete försvinner.
>
> Eller i PowerShell:
> ```powershell
> cd C:\github-repos\learn-csharp-with-oskar
> .\git-hjalp.cmd
> ```

Den här guiden förklarar vad Git-hjälpen gör, så att du förstår det och kan göra
det själv.

---

## Tre ställen där koden finns

```
   ┌──────────────────────────────┐
   │  LÄRARENS REPO               │  github.com/OskarRayFrayssinet/learn-csharp-with-oskar
   │  git kallar det: upstream    │  Här lägger läraren ut nya övningar.
   │                              │  Du kan INTE pusha hit.
   └──────────────┬───────────────┘
                  │
                  │ ① Fork: en gång, på GitHub            ④ hamta-nytt.cmd
                  ▼                                          hämtar lärarens nya
   ┌──────────────────────────────┐                          ändringar till datorn
   │  DIN FORK                    │  github.com/DITT-NAMN/learn-csharp-with-oskar
   │  git kallar det: origin      │  Din egen kopia på GitHub.             │
   │                              │  Läraren och autorättningen            │
   │                              │  läser HÄR.                            │
   └──────────┬───────────▲───────┘                                        │
              │           │                                                │
   ② Clone:   │           │ ③ git push: skickar dina commits               │
   en gång    ▼           │    från datorn till forken                     │
   ┌──────────────────────────────┐                                        │
   │  DIN DATOR                   │  C:\github-repos\learn-csharp-with-oskar
   │  grenen: main                │  Här skriver du koden.  ◀──────────────┘
   └──────────────────────────────┘
```

| Ställe | Git kallar det | Vem äger det | Vad du gör där |
|---|---|---|---|
| **Lärarens repo** på GitHub | `upstream` | Läraren | Hämtar nya övningar (`hamta-nytt.cmd`) |
| **Din fork** på GitHub | `origin` | Du | Pushar ditt arbete (`git push`). Läraren ser det här |
| **Din dator** | (din mapp) | Du | Skriver koden, kör programmet och testerna, committar |

**Det läraren ser är det som finns i din fork.** Har du gröna tester på datorn
men inte pushat dem, ser läraren dem inte.

### Kolla att kopplingen stämmer
```powershell
git remote -v
```
Så här ska det se ut, med **ditt** namn på `origin`-raderna:
```
origin    https://github.com/DITT-NAMN/learn-csharp-with-oskar.git (fetch)
origin    https://github.com/DITT-NAMN/learn-csharp-with-oskar.git (push)
upstream  https://github.com/OskarRayFrayssinet/learn-csharp-with-oskar.git (fetch)
upstream  https://github.com/OskarRayFrayssinet/learn-csharp-with-oskar.git (push)
```
Kursappens flik **Git** visar samma sak som en bild, med grönt och rött.

---

## Åt vilket håll går det?

| Du gör | Från | Till | När |
|---|---|---|---|
| `git push` | din dator | din fork (`origin`) | Efter varje uppgift som blir grön |
| `hamta-nytt.cmd` | lärarens repo (`upstream`) | din dator, och sedan din fork | När Kursappen säger att läraren har lagt ut något nytt |
| `git pull` | din fork (`origin`) | din dator | Bara om du har pushat från en annan dator, eller klickat **Sync fork** på GitHub |

`git pull` utan något mer hämtar alltså från **din fork**, inte från läraren.
Det vanligaste misstaget är att tro att `git pull` hämtar lärarens nya övningar.

---

## Branch (gren): vad är det?

En **gren** är en egen rad av commits. Tänk på det som en egen sparfil-serie i ett spel.
Repot kan ha flera grenar, men du står alltid på **en** av dem åt gången.

```
main:     ●───●───●───●───●   ← här jobbar du, hela kursen
                   \
test:               ●───●       ← en annan gren. Det du gör här hamnar inte i main
```

> **I den här kursen jobbar du alltid på grenen `main`.**
> Läraren och autorättningen läser bara `main` i din fork.

### Så ser du vilken gren du står på

| Var | Titta på |
|---|---|
| PowerShell | Första raden i `git status`: *On branch main* |
| Visual Studio | Nere till höger i fönstret står grenens namn. Det ska stå **main** |
| VS Code | Nere till vänster i fönstret |
| Kursappen | Fliken **Git** |

### Så hamnar man på fel gren (utan att mena det)

| Det här hände | Då står du |
|---|---|
| Du klickade **New Branch** i Visual Studio | på en ny gren |
| Du dubbelklickade på en gammal commit i **Git History** och valde *Checkout* | utan gren: **detached HEAD** |
| Du körde kommandon från historiklabbet (övning 07) i fel mapp | på en ny gren, eller utan gren |
| Du skrev `git checkout <något>` eller `git switch <något>` | på en annan gren |

**Lösning:** kör `git-hjalp.cmd`. Den flyttar över det du har gjort till `main`
och byter tillbaka. Den andra grenen finns kvar, så inget försvinner.

För hand:
```powershell
git add .
git commit -m "Sparar innan jag byter gren"
git switch main
git merge --no-edit DEN-ANDRA-GRENEN      # tar med det du gjorde där
git push
```
Står du utan gren (*detached HEAD*), börja med `git switch -c raddat` så att
det du har gjort får en gren. Byt sedan till `main` och kör `git merge --no-edit raddat`.

---

## Varje lektion, i ordning

```
 1. Kursappen säger "Läraren har lagt ut något nytt"?   →  hamta-nytt.cmd
 2. Skriv kod → kör programmet → testa
 3. Testet är grönt?                                    →  git add .  /  git commit -m "..."  /  git push
 4. Nästa uppgift. Tillbaka till 2.
 5. Innan du går: Kursappen ska visa "Allt är pushat"
```

---

## Felmeddelanden, och vad du gör

Läs felmeddelandet. Leta upp några ord ur det i tabellen. Är du osäker:
kör `git-hjalp.cmd`, den klarar alla rader där det står **Git-hjälpen**.

### När du pushar

| Git säger | Det betyder | Gör så här |
|---|---|---|
| `Permission to OskarRayFrayssinet/learn-csharp-with-oskar.git denied` eller `403` | Du har klonat **lärarens** repo, inte din fork. `origin` pekar fel | **Git-hjälpen.** Den frågar efter ditt GitHub-namn och kopplar om. Ditt arbete finns kvar |
| `Permission to DITT-NAMN/... denied to NÅGON-ANNAN` | Datorn är inloggad på GitHub som någon annan | **Git-hjälpen**, eller: `cmdkey /delete:git:https://github.com` och sedan `git push`. Logga in med ditt konto |
| `refusing to allow an OAuth App to create or update workflow` | Inloggningen saknar rätt att ändra `.github` | `cmdkey /delete:git:https://github.com` och sedan `git push` |
| `Updates were rejected because the remote contains work that you do not have locally` eller `fetch first` | Forken har commits som datorn saknar. Du har pushat från en annan dator, eller klickat *Sync fork* | **Git-hjälpen**, eller: `git pull --no-rebase --no-edit` och sedan `git push` |
| `Updates were rejected because the tip of your current branch is behind` | Samma sak som raden ovanför | Samma som ovanför |
| `The current branch main has no upstream branch` | `main` är inte kopplad till forken än | `git push -u origin main` |
| `src refspec main does not match any` | Du har inga commits än, eller grenen heter något annat | `git status`. Committa först. Heter grenen `master`: `git branch -M main` |
| `Everything up-to-date`, men läraren ser inget | Allt är pushat. Läraren ser det efter rättningen, några minuter senare | Kolla fliken **Actions** i din fork. Är den avstängd: slå på den (steg 2 i README) |
| `Could not resolve host: github.com` | Datorn når inte internet | Kolla wifi |

### När du hämtar från läraren

| Git säger | Det betyder | Gör så här |
|---|---|---|
| `CONFLICT (content): Merge conflict in ...` | Du och läraren har ändrat samma rader | **Git-hjälpen** eller `hamta-nytt.cmd`. I dina filer vinner din version, i lärarens filer lärarens. Se också [Merge-konflikter](merge-konflikter.md) |
| `Your local changes to the following files would be overwritten by merge` | Du har ändringar som inte är committade | **`hamta-nytt.cmd`** (den committar först), eller: `git add .` och `git commit -m "Mitt arbete"` först |
| `You have divergent branches and need to specify how to reconcile them` | Git vill veta hur två historiker ska slås ihop | Lägg till `--no-rebase`: `git pull --no-rebase --no-edit upstream main`. Git-hjälpen ställer in det åt dig |
| `fatal: 'upstream' does not appear to be a git repository` | Datorn är inte kopplad till lärarens repo | **Git-hjälpen**, eller steg 4 i README |
| `error: remote upstream already exists` | Den är redan kopplad | Inget fel. Kolla med `git remote -v` |
| `You have not concluded your merge (MERGE_HEAD exists)` | En tidigare hämtning fastnade halvvägs | **Git-hjälpen** gör klart den |
| Ett svart fönster med text och `~` längst ned (Vim) | Git vill ha ett meddelande till en merge | Skriv `:wq` och tryck Enter. Git-hjälpen ställer in Anteckningar i stället för Vim |

### Grenar och läget

| Git säger | Det betyder | Gör så här |
|---|---|---|
| `You are in 'detached HEAD' state` eller `HEAD detached at ...` | Du tittar på en gammal version och står inte på någon gren | **Git-hjälpen.** Det du har gjort sparas och flyttas till `main` |
| `On branch test` (eller något annat än main) | Du står på fel gren | **Git-hjälpen**, eller se [Branch](#branch-gren-vad-är-det) ovanför |
| `interactive rebase in progress` eller `You are currently rebasing` | En rebase har fastnat | **Git-hjälpen** (den avbryter rebasen), eller `git rebase --abort` |
| `warning: adding embedded git repository` | En mapp i repot har en egen `.git`. Det händer om man kör `git init` i en undermapp | **Git-hjälpen.** Annars sparas bara en tom länk, inte dina filer |
| `fatal: not a git repository` | Du står i fel mapp | `cd C:\github-repos\learn-csharp-with-oskar` |
| `Please tell me who you are` | Git vet inte ditt namn och din e-post | **Git-hjälpen**, eller steg 5 i README |
| `LF will be replaced by CRLF` | Bara information om radslut | Inget fel. Strunta i det |
| `nothing to commit, working tree clean` | Allt är redan committat | Inget fel. Kör `git push` om du inte har gjort det |

---

## I Visual Studio

| Knapp eller ställe | Vad den gör | Tänk på |
|---|---|---|
| Grenens namn nere till höger | Visar vilken gren du står på | Ska stå **main**. Klicka inte på *New Branch* |
| **Git Changes** → **Commit All** | Samma som `git add .` + `git commit` | Skriv ett meddelande först |
| **Git Changes** → **↑ Push** | `git push` till din fork | |
| **Git Changes** → **↓ Pull** | `git pull` från **din fork** | Hämtar **inte** lärarens nya övningar. Använd `hamta-nytt.cmd` |
| **Sync** (↓↑) | Pull från forken och sedan push | Hämtar inte heller från läraren |
| **Git History** → dubbelklick → *Checkout* | Byter till en gammal version (detached HEAD) | Gör inte det. Hände det ändå: kör `git-hjalp.cmd` |

---

## Om allt är trassligt (sista utvägen)

Hjälper inte Git-hjälpen? Då kan du börja om med en ny klon av din fork och ta
med dina filer. Gör det tillsammans med läraren.

```powershell
cd C:\github-repos
Rename-Item learn-csharp-with-oskar learn-csharp-with-oskar-gammal
git clone https://github.com/DITT-NAMN/learn-csharp-with-oskar.git
cd learn-csharp-with-oskar
git remote add upstream https://github.com/OskarRayFrayssinet/learn-csharp-with-oskar.git
```
Kopiera sedan **dina** filer från den gamla mappen till den nya. Det är filerna där du har
skrivit kod, till exempel `01-grunder\Grunder\Grunder.cs`, `04-traning\Traning\*.cs`
och `03-filstruktur\svar.txt`. Committa och pusha. Ta bort den gamla mappen när
allt fungerar.

---

## Vad Git-hjälpen gör, steg för steg

Allt Git-hjälpen gör är vanliga git-kommandon. Så här ser de ut:

| Git-hjälpen säger | Kommandot den kör |
|---|---|
| Tala om för git vem du är | `git config --global user.name "..."` och `user.email` |
| Koppla datorn till DIN fork | `git remote set-url origin https://github.com/DITT-NAMN/learn-csharp-with-oskar.git` |
| Koppla datorn till lärarens repo | `git remote add upstream https://github.com/OskarRayFrayssinet/learn-csharp-with-oskar.git` |
| Avbryt rebasen som har fastnat | `git rebase --abort` |
| Gör klart mergen som har fastnat | löser varje konflikt, sedan `git commit --no-edit` |
| Ta bort repot inuti repot | flyttar undermappens `.git` åt sidan, `git rm --cached` och `git add` |
| Spara ditt arbete i en commit | `git add -A` och `git commit` |
| Gå tillbaka till main | `git switch main` och `git merge --no-edit <grenen du stod på>` |
| Hämta det som finns i forken | `git fetch origin` och `git merge --no-edit origin/main` |
| Hämta nytt från läraren | `git fetch upstream` och `git merge --no-edit upstream/main` |
| Pusha till din fork | `git push -u origin main` |

**Konflikter** löser den så här: bara raderna som krockar avgörs, allt annat från
båda sidor kommer med.
- I **dina** filer (koden i övningarna, `Provkor`, `Main`, `svar.txt`) vinner din version.
- I **lärarens** filer (README, guider, tester, verktyg) vinner lärarens version.
- När den flyttar arbete från en annan gren till `main` vinner det du flyttar.
