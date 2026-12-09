# Övning 01: Grunder – villkor, loopar och arrayer

Elva korta uppgifter som tränar grunderna i C#. Börja med uppgift 1 och
jobba dig nedåt. Varje uppgift är en egen metod.

**Här skriver du din kod:** [`Grunder/Grunder.cs`](Grunder/Grunder.cs)

**Här kör du din kod:** programmet [`Grunder.Provkor/Program.cs`](Grunder.Provkor/Program.cs). Se [▶ Kör programmet](#-kör-programmet--gör-det-innan-du-kör-testerna) nedan.

**Läs först:** [Variabler och datatyper](../guider/variabler-och-datatyper.md),
[Villkor, loopar och arrayer](../guider/villkor-och-loopar.md) och
[Metoder](../guider/metoder.md).

## Så jobbar du
1. Öppna `Grunder.cs` och leta upp metoden för uppgiften.
2. Ta bort raden `throw new NotImplementedException();` och skriv din kod.
3. **Kör programmet** `Grunder.Provkor` (▶). Raden för uppgiften ska visa `RÄTT`.
   Se [▶ Kör programmet](#-kör-programmet--gör-det-innan-du-kör-testerna) nedan.
4. **Kör testerna** först när programmet visar `RÄTT`: högerklicka på **Grunder.Tests** i Solution Explorer → **Run Tests**.
   Testerna för just den uppgiften ska bli gröna.
5. Committa och pusha. Gå sedan vidare till nästa uppgift.

Det är helt okej att pusha efter varje uppgift. Då ser du hur antalet
gröna tester växer under fliken **Actions**.

## ▶ Kör programmet – gör det INNAN du kör testerna

Efter varje uppgift ska du **köra programmet** och se vad din kod faktiskt
gör. Testerna kör du först när programmet visar rätt svar.

**Vad är det som körs?** Övningen har tre projekt, men bara ett av dem är ett program:

| Projekt | Vad det är | Kan det startas? |
|---|---|---|
| `Grunder` | **Klassbibliotek.** Här skriver du din kod (`Grunder.cs`). | Nej. Det har ingen startpunkt. |
| `Grunder.Provkor` | **Program.** Anropar dina metoder och skriver ut svaren. | **Ja.** Projektfilen har `<OutputType>Exe</OutputType>`, och `Program.cs` är startpunkten. |
| `Grunder.Tests` | **Testerna** som rättar din kod. | Nej. De körs i Test Explorer. |

**Så kör du programmet**
- **Visual Studio:** högerklicka på `Grunder.Provkor` i Solution Explorer → **Set as Startup Project** → tryck **▶ Start** (F5).
  Projektnamnet blir fetstilt. Får du felet *"A project with an output type of class library cannot be started directly"* är fel projekt valt.
- **Terminalen:** `dotnet run --project 01-grunder/Grunder.Provkor`

**Så läser du utskriften.** Varje rad visar vad din metod svarade (*ditt svar*) bredvid vad den ska svara (*ska bli*):

Innan du har skrivit någon kod:
```
  –        1  StorstAvTva(3, 8)                  ska bli: 8              ditt svar: (inte gjord än)
```
När uppgiften är rätt:
```
  RÄTT     1  StorstAvTva(3, 8)                  ska bli: 8              ditt svar: 8
```
När något är fel (här returnerar metoden det minsta talet i stället för det största):
```
  FEL      1  StorstAvTva(3, 8)                  ska bli: 8              ditt svar: 3
```

| Står det | Betyder | Gör så här |
|---|---|---|
| `RÄTT` | Ditt svar stämmer med exemplet | Kör testerna. De provar fler värden, t.ex. 0 och negativa tal |
| `FEL` | Ditt svar är fel | Jämför *ditt svar* med *ska bli*. Läs koden igen eller använd [debuggern](../guider/testkora.md#3-debuggern-stega-igenom-koden) |
| `–` | Uppgiften är inte gjord än | Ta bort `throw new NotImplementedException();` och skriv din kod |
| `KRASCH` | Koden kraschade | Felet står på raden, t.ex. `IndexOutOfRangeException` |

Längst ner i `Program.cs` finns **Prova själv**. Där byter du värden och lägger till egna rader.

<details>
<summary><b>Så här ska hela utskriften se ut när alla uppgifter är klara</b> (klicka)</summary>

```
=== Övning 01: Grunder ===
Ditt program kör dina metoder och jämför svaren med exemplen i README.

Del 1: Villkor
  RÄTT     1  StorstAvTva(3, 8)                  ska bli: 8              ditt svar: 8
  RÄTT     2  ArJamnt(4)                         ska bli: true           ditt svar: true
  RÄTT     3  Betyg(85)                          ska bli: "B"            ditt svar: "B"

Del 2: Loopar
  RÄTT     4  SummaUppTill(4)                    ska bli: 10             ditt svar: 10
  RÄTT     5  AntalJamnaUppTill(10)              ska bli: 5              ditt svar: 5
  RÄTT     6  Gangertabell(3)                    ska bli: [3, 6, 9, 12, 15, 18, 21, 24, 27, 30] ditt svar: [3, 6, 9, 12, 15, 18, 21, 24, 27, 30]

Del 3: Arrayer
  RÄTT     7  Summa([2, 5, 1])                   ska bli: 8              ditt svar: 8
  RÄTT     8  Storsta([4, 9, 2])                 ska bli: 9              ditt svar: 9
  RÄTT     9  AntalStorreAn([3, 8, 1, 9, 5], 4)  ska bli: 3              ditt svar: 3
  RÄTT    10  Medelvarde([1, 2])                 ska bli: 1.5            ditt svar: 1.5
  RÄTT    11  Vand([1, 2, 3])                    ska bli: [3, 2, 1]      ditt svar: [3, 2, 1]

Prova själv (byt värden!)
          Summa(mittaTal)                    ditt svar: 22
          Storsta(mittaTal)                  ditt svar: 9
          AntalStorreAn(mittaTal, 5)         ditt svar: 2
          Medelvarde(mittaTal)               ditt svar: 5.5
          Vand(mittaTal)                     ditt svar: [7, 2, 9, 4]
          Summan av 1 till 100 är 5050

Sammanfattning: 11 RÄTT, 0 FEL, 0 inte gjorda (av 11).
Nästa steg: kör testerna för övningen. De provar fler värden.
Högerklicka på Grunder.Tests -> Run Tests.
```

Raderna under *Prova själv* visar bara ditt svar, eftersom du väljer värdena själv där.
</details>

## Regel
Lös uppgifterna med **if-satser och loopar**. Du får inte använda färdiga
hjälpmetoder som `Math.Max()`, `.Sum()`, `.Max()`, `.Min()`, `.Average()`,
`.Count()` eller `Array.Reverse()`. Ett av testerna kontrollerar detta.

## Del 1: Villkor

| Nr | Metod | Exempel |
|---|---|---|
| 1 | `StorstAvTva(a, b)` | `StorstAvTva(3, 8)` → `8` |
| 2 | `ArJamnt(tal)` | `ArJamnt(4)` → `true` |
| 3 | `Betyg(poang)` | `Betyg(85)` → `"B"` |

Påminnelse om if-satser:
```csharp
if (tal > 10)
{
    // körs om villkoret är sant
}
else if (tal > 5)
{
    // körs om första villkoret är falskt men detta är sant
}
else
{
    // körs annars
}
```

## Del 2: Loopar

| Nr | Metod | Exempel |
|---|---|---|
| 4 | `SummaUppTill(n)` | `SummaUppTill(4)` → `10` |
| 5 | `AntalJamnaUppTill(n)` | `AntalJamnaUppTill(10)` → `5` |
| 6 | `Gangertabell(tal)` | `Gangertabell(3)` → `[3, 6, 9, … 30]` |

Påminnelse om for-loopen:
```csharp
for (int i = 1; i <= 5; i++)
{
    // körs fem gånger, med i = 1, 2, 3, 4, 5
}
```

## Del 3: Arrayer

| Nr | Metod | Exempel |
|---|---|---|
| 7 | `Summa(tal)` | `Summa([2, 5, 1])` → `8` |
| 8 | `Storsta(tal)` | `Storsta([4, 9, 2])` → `9` |
| 9 | `AntalStorreAn(tal, grans)` | `AntalStorreAn([3, 8, 1, 9, 5], 4)` → `3` |
| 10 | `Medelvarde(tal)` | `Medelvarde([1, 2])` → `1.5` |
| 11 | `Vand(tal)` *(utmaning)* | `Vand([1, 2, 3])` → `[3, 2, 1]` |

Påminnelse om arrayer:
```csharp
int[] tal = { 4, 9, 2 };

tal.Length    // antal tal i arrayen: 3
tal[0]        // första talet: 4
tal[tal.Length - 1]   // sista talet: 2

for (int i = 0; i < tal.Length; i++)
{
    // tal[i] är talet på plats i
}
```

## Testerna
Det finns 30 tester. De har namn som börjar med `01 · Uppgift X`, så att du
ser vilken uppgift som är klar.
