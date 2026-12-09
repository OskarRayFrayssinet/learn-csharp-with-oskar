# Så jobbar du i kursen

Den här guiden beskriver **hur det är tänkt att du ska arbeta**, från första
lektionen till sista. Läs den först och kom tillbaka hit när du är osäker på
vad nästa steg är.

---

## Helheten

Det finns **tre platser** där koden finns. Det är viktigt att förstå
skillnaden:

```
 ┌─────────────────────────┐
 │  LÄRARENS REPO          │   Här lägger läraren ut nya övningar.
 │  (på GitHub)            │   Du kan läsa, men inte ändra.
 └───────────┬─────────────┘
             │  1. Fork (en gång)
             │  5. Hämta uppdateringar (ibland)
             ▼
 ┌─────────────────────────┐
 │  DIN FORK               │   Din egen kopia. Här rättas ditt arbete
 │  (på GitHub)            │   automatiskt, och läraren kan se den.
 └───────────┬─────────────┘
       ▲     │  2. Clone (en gång)
       │     ▼
       │ ┌─────────────────────────┐
       │ │  DIN DATOR              │   Här skriver du koden i Visual Studio.
       │ │  (lokal klon)           │
       │ └───────────┬─────────────┘
       │             │  3. Commit (spara en version)
       └─────────────┘  4. Push (skicka upp till din fork)
```

| Plats | Vem äger den | Vad du gör där |
|---|---|---|
| Lärarens repo | Läraren | Ingenting. Den är källan för nya övningar |
| Din fork | Du | Tittar på rättningen under **Actions** |
| Din dator | Du | Skriver kod, provkör, kör tester, committar |

Mer om varför det ser ut så här: [Git och GitHub](git-och-github.md).

---

## Första gången (görs en gång)

Instruktionerna finns i [README-filen i repots rot](../README.md#kom-igång-görs-en-gång):

1. Forka lärarens repo på GitHub.
2. Slå på **Actions** i din fork.
3. Klona **din fork** till datorn.
4. Koppla till lärarens repo med `git remote add upstream …`.

---

## Varje lektion

### I början av lektionen
1. Öppna PowerShell i repomappen: `cd C:\github-repos\learn-csharp-with-oskar`
2. **Har läraren lagt ut något nytt?** Kursappen visar då en blå ruta. Kör
   `.\hamta-nytt.cmd`. Det sparar ditt arbete, hämtar det nya, löser eventuella
   konflikter och pushar. Se [Nya övningar från läraren](../README.md#nya-övningar-från-läraren).
3. Öppna solutionen: `start learn-csharp-with-oskar.sln`

### Under lektionen: jobba i små steg

```
   ┌──────────────┐
   │ 1. Läs       │  uppgiften i övningens README och guiden som hör till
   └──────┬───────┘
          ▼
   ┌──────────────┐
   │ 2. Skriv     │  kod för EN uppgift i taget
   └──────┬───────┘
          ▼
   ┌──────────────┐
   │ 3. Kör       │  programmet (▶ i Provkör-projektet). Visar raden RÄTT?
   └──────┬───────┘
          ▼
   ┌──────────────┐        nej
   │ 4. Rätt?     │──────────────▶ tillbaka till 2 (använd gärna debuggern)
   └──────┬───────┘
          │ ja
          ▼
   ┌──────────────┐
   │ 5. Testa     │  övningens tester: högerklicka på t.ex. Grunder.Tests → Run Tests
   └──────┬───────┘
          ▼
   ┌──────────────┐
   │ 6. Commit    │  spara en version med ett tydligt meddelande
   └──────┬───────┘
          ▼
   ┌──────────────┐
   │ 7. Push      │  skicka upp till din fork. Nu ser läraren det
   └──────┬───────┘
          ▼
      nästa uppgift
```

**Pusha efter varje uppgift som blir grön.** Läraren ser bara det du har
pushat, inte det som är grönt i Kursappen eller i Visual Studio. Varje push
startar också rättningen på GitHub och är en säkerhetskopia av ditt arbete.
Kursappen visar en gul ruta när du har något som inte är pushat:

```powershell
git add .
git commit -m "Löste uppgift 3 i övning 01"
git push
```

Vill du prova din kod med egna värden? Kör **[Main](../Main/README.md)**.
Där kan du anropa dina metoder från alla övningar.

### I slutet av lektionen
Kolla att Kursappen visar **Allt är pushat**. Annars:
```powershell
git add .
git commit -m "Uppgift 4 i övning 01"
git push
```
Gå sedan till din fork på GitHub och öppna fliken **Actions** för att se
rättningen. På din egen dator ser du progressionen i **Kursappen** (ikonen
i Start-menyn), även utan internet. Den uppdateras av sig själv när du sparar.

> **Pusha alltid innan du går.** Det du inte har pushat finns bara på
> datorn. Läraren kan inte se det, och det rättas inte.

---

## Reglerna

| Gör | Gör inte |
|---|---|
| ✅ Skriv kod i filerna som README:n anger | ❌ Ändra i testfilerna (`*.Tests`) |
| ✅ Ändra fritt i Provkör-projekten och i **Main** | ❌ Ändra i lärarens filer, som `README.md` och `.github` |
| ✅ Committa ofta, med tydliga meddelanden | ❌ Klicka på **Discard commits** på GitHub |
| ✅ Pusha efter varje uppgift som blir grön | ❌ Klona lärarens repo i stället för din fork |
| ✅ Hämta lärarens uppdateringar när det finns några | ❌ Skapa en ny fork om något strular. Fråga i stället |

Att du bara ändrar i **dina** filer gör att lärarens uppdateringar alltid
kan hämtas utan konflikter.

---

## Var finns vad?

| Jag vill… | Titta här |
|---|---|
| …veta vad jag ska göra i en övning | `README.md` i övningens mapp |
| …skriva min kod | Filen som README:n pekar på, t.ex. `Grunder/Grunder.cs` |
| …se vad min kod gör | **Kör programmet**: övningens `Provkor`-projekt (▶). Gör det före testerna |
| …prova min kod med egna värden | *Prova själv* längst ner i `Program.cs` i `Provkor`-projektet |
| …se om mina tester är gröna | **Test Explorer** i Visual Studio |
| …se hur långt jag har kommit | Öppna **Kursappen** från Start-menyn (fungerar offline, uppdateras när du sparar) |
| …slå upp ett C#-ord, ett kommando eller ett felmeddelande | **`uppslagsbok.html`**, eller fliken Uppslagsbok i Kursappen |
| …se min rättning i detalj | Fliken **Actions** i min fork på GitHub |
| …få tips om min kodstil | Vågstrecken i editorn, och fliken Kodtips i Kursappen. Se [Kodstandard](kodstandard.md) |
| …hitta rätt i Visual Studio eller VS Code | [Visual Studio och VS Code](visual-studio-och-vscode.md) |
| …förstå något bättre | [guider/](README.md) |

---

## När något går fel

| Problem | Gör så här |
|---|---|
| Koden går inte att bygga (röda krumelurer) | Läs felmeddelandet i **Error List**. Se [Så fungerar C#](sa-fungerar-csharp.md#tre-sorters-fel) |
| Ett test är rött | Läs *Expected* och *Actual*. Se [Testkör din kod själv](testkora.md#läsa-ett-testfel) |
| ▶ Start ger fel om *class library* | Fel startprojekt. Se [Filstrukturen](filstruktur.md#körbart-program-eller-bibliotek) |
| Något med git: `403`, `rejected`, `CONFLICT`, fel gren, *detached HEAD* | Kör **`git-hjalp.cmd`** i repomappen. Läs [Git-hjälp](git-hjalp.md) för vad felen betyder |
| Du har fastnat i över 10 minuter | Fråga en klasskamrat eller läraren |

### När du ber om hjälp
Berätta tre saker:
1. **Vad du försökte göra** ("Jag ville pusha uppgift 3")
2. **Vad som hände** (kopiera hela felmeddelandet, eller ta en skärmbild)
3. **Vad du redan har provat**
