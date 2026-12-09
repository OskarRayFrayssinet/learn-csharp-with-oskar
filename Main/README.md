# Main – kör din egen kod

`Main` är din **lekplats**. Här kan du köra vilken kod du vill, och anropa
dina metoder från övningarna med egna värden. Projektet rättas inte, och
testerna bryr sig inte om vad du skriver här.

## Så kör du Main

| Var | Gör så här |
|---|---|
| **Visual Studio** | Högerklicka på **Main** i Solution Explorer → **Set as Startup Project** → **▶ Start** (eller **Ctrl+F5**) |
| **VS Code** | Öppna `Main/Program.cs` och tryck **F5**. Välj **C#** om VS Code frågar |
| **Terminalen** | `dotnet run --project Main` (i repots rotmapp) |

Du ska se:

```
Hej från Main!
(Det här är Main, din lekplats. Vill du provköra en övning? Högerklicka på t.ex.
 Grunder.Provkor i Solution Explorer -> Set as Startup Project -> ▶ Start.)
--- 1. Kod direkt här ---
28 elever i 4 grupper blir 7 per grupp.
--- 2. Metod i en annan fil ---
MinaMetoder.Rubrik("Hej") gav: --- Hej ---
--- 3. Metod i ett annat projekt ---
Halsning.Skapa("klassen") gav: Hej, klassen!
--- 4. Dina metoder från övningarna ---
--- 5. Din egen kod ---

Programmet är slut.
```

## Så hänger filerna ihop

```
Main/
├── Main.csproj     <OutputType>Exe</OutputType>  → ett program som kan startas
│                   <ProjectReference>             → kopplar in andra projekt
├── Program.cs      HÄR BÖRJAR PROGRAMMET. Datorn kör raderna uppifrån och ned
└── MinaMetoder.cs  en annan fil i samma projekt, med metoden Rubrik

Program.cs ──anropar──▶ MinaMetoder.Rubrik(...)        samma projekt: ingen using
           ──anropar──▶ Halsning.Skapa(...)            annat projekt: using Verktyg;
           ──anropar──▶ Ovningar.StorstAvTva(...)      annat projekt: using Grunder;
```

Två saker behövs för att anropa en metod i ett **annat projekt**:

1. En `<ProjectReference>` i `Main.csproj`. Den finns redan för övningarna 01, 02, 03, 04 och 06.
2. En `using` överst i `Program.cs` med projektets namespace, till exempel `using Grunder;`.

Sedan skriver du **Klassnamn.Metod(värden)**, till exempel `Ovningar.StorstAvTva(3, 8)`.

## Prova

1. **Anropa en metod från en övning.** Gör uppgift 1 i [övning 01](../01-grunder). Ta sedan bort
   `//` i början av raden med `Ovningar.StorstAvTva` i `Program.cs` och kör Main igen.
2. **Byt värden.** Ändra `3, 8` till andra tal. Vad händer med negativa tal?
3. **Skriv en egen metod** i `MinaMetoder.cs` och anropa den under *5. Din egen kod*.
4. **Följ anropet med debuggern.** Sätt en brytpunkt (**F9**) på raden med `Halsning.Skapa`,
   starta med **F5** och tryck **F11**. Visual Studio hoppar in i `Halsning.cs` i det andra projektet.

## Main, Provkör och testerna

| Projekt | Vad det gör | Rättas? |
|---|---|---|
| **Main** | Din lekplats. Kör vad du vill | Nej |
| **Provkör** (t.ex. `Grunder.Provkor`) | Kör dina metoder och jämför med exemplen i övningens README: RÄTT eller FEL | Nej |
| **Tests** (t.ex. `Grunder.Tests`) | Provar många fler värden. Det är de som rättar | Ja, när du **pushar** |

## Koppla in ett eget projekt

Har du gjort ett eget klassbibliotek, till exempel `Kalkylator` i övning 03, kan Main använda det också.
Kör i repots rotmapp:

```powershell
dotnet add Main reference 03-filstruktur\Kalkylator\Kalkylator.csproj
```

Skriv sedan `using Kalkylator;` överst i `Program.cs`.

## Om något strular

| Problem | Lösning |
|---|---|
| `NotImplementedException` | Metoden är inte skriven än. Raden under felet visar vilken fil, till exempel `Grunder.cs:line 29`. Lägg tillbaka `//` eller skriv metoden |
| `CS0103: The name 'Ovningar' does not exist` | `using Grunder;` saknas överst i `Program.cs` |
| `CS0246: The type or namespace name 'Kalkylator' could not be found` | Projektet är inte inkopplat. Se *Koppla in ett eget projekt* |
| ▶ ger *A project with an Output Type of Class Library cannot be started* | Fel startprojekt. Högerklicka på **Main** → **Set as Startup Project** |
| Röda fel i Main stör när du kör testerna | Main måste gå att bygga. Rätta felet, eller sätt `//` framför raden |
