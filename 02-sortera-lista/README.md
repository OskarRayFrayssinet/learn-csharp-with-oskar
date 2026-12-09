# Övning 02: Sortera en lista

Du ska skriva egna metoder som kontrollerar och sorterar listor med heltal.

**Här skriver du din kod:** [`SorteraLista/Sortering.cs`](SorteraLista/Sortering.cs)

**Här kör du din kod:** programmet [`SorteraLista.Provkor/Program.cs`](SorteraLista.Provkor/Program.cs). Se [▶ Kör programmet](#-kör-programmet--gör-det-innan-du-kör-testerna) nedan.

## Så jobbar du
1. Skriv koden för en uppgift i `Sortering.cs`.
2. **Kör programmet** `SorteraLista.Provkor` (▶). Raderna för uppgiften ska visa `RÄTT`.
3. **Kör testerna** först när programmet visar `RÄTT`: högerklicka på **SorteraLista.Tests** i Solution Explorer → **Run Tests**.
4. Committa och pusha.

Tips: använd debuggern för att se hur bubbelsorteringen byter plats på talen
varv för varv. Se [Testkör din kod själv](../guider/testkora.md#3-debuggern-stega-igenom-koden).

## ▶ Kör programmet – gör det INNAN du kör testerna

Efter varje uppgift ska du **köra programmet** och se vad din kod faktiskt
gör. Testerna kör du först när programmet visar rätt svar.

**Vad är det som körs?** Övningen har tre projekt, men bara ett av dem är ett program:

| Projekt | Vad det är | Kan det startas? |
|---|---|---|
| `SorteraLista` | **Klassbibliotek.** Här skriver du din kod (`Sortering.cs`). | Nej. Det har ingen startpunkt. |
| `SorteraLista.Provkor` | **Program.** Anropar dina metoder och skriver ut svaren. | **Ja.** Projektfilen har `<OutputType>Exe</OutputType>`, och `Program.cs` är startpunkten. |
| `SorteraLista.Tests` | **Testerna** som rättar din kod. | Nej. De körs i Test Explorer. |

**Så kör du programmet**
- **Visual Studio:** högerklicka på `SorteraLista.Provkor` i Solution Explorer → **Set as Startup Project** → tryck **▶ Start** (F5).
  Projektnamnet blir fetstilt. Får du felet *"A project with an output type of class library cannot be started directly"* är fel projekt valt.
- **Terminalen:** `dotnet run --project 02-sortera-lista/SorteraLista.Provkor`

**Så läser du utskriften.** Varje rad visar vad din metod svarade (*ditt svar*) bredvid vad den ska svara (*ska bli*):

Innan du har skrivit någon kod:
```
  –        2  SorteraStigande([5, 3, 8, 1])      ska bli: [1, 3, 5, 8]   ditt svar: (inte gjord än)
```
När uppgiften är rätt:
```
  RÄTT     2  SorteraStigande([5, 3, 8, 1])      ska bli: [1, 3, 5, 8]   ditt svar: [1, 3, 5, 8]
```
När något är fel (här har bubbelsorteringen bara gått ett varv genom listan):
```
  FEL      2  SorteraStigande([5, 3, 8, 1])      ska bli: [1, 3, 5, 8]   ditt svar: [3, 5, 1, 8]
```

| Står det | Betyder | Gör så här |
|---|---|---|
| `RÄTT` | Ditt svar stämmer med exemplet | Kör testerna. De provar fler värden, t.ex. 0 och negativa tal |
| `FEL` | Ditt svar är fel | Jämför *ditt svar* med *ska bli*. Läs koden igen eller använd [debuggern](../guider/testkora.md#3-debuggern-stega-igenom-koden) |
| `–` | Uppgiften är inte gjord än | Ta bort `throw new NotImplementedException();` och skriv din kod |
| `KRASCH` | Koden kraschade | Felet står på raden, t.ex. `IndexOutOfRangeException` |

Längst ner i `Program.cs` finns **Prova själv**. Där byter du värden och lägger till egna rader.

Under *Prova själv* skriver programmet också ut originallistan före och efter sorteringen. Den får **inte** ändras.

<details>
<summary><b>Så här ska hela utskriften se ut när alla uppgifter är klara</b> (klicka)</summary>

```
=== Övning 02: Sortera en lista ===
Ditt program kör dina metoder och jämför svaren med exemplen i README.

Uppgift 1: ArSorterad
  RÄTT     1  ArSorterad([1, 2, 2, 5])           ska bli: true           ditt svar: true
  RÄTT     1  ArSorterad([3, 1, 2])              ska bli: false          ditt svar: false
  RÄTT     1  ArSorterad([])                     ska bli: true           ditt svar: true

Uppgift 2: SorteraStigande
  RÄTT     2  SorteraStigande([5, 3, 8, 1])      ska bli: [1, 3, 5, 8]   ditt svar: [1, 3, 5, 8]

Uppgift 3: SorteraFallande
  RÄTT     3  SorteraFallande([5, 3, 8, 1])      ska bli: [8, 5, 3, 1]   ditt svar: [8, 5, 3, 1]

Prova själv (byt värden!)
          Originallistan:          [5, 3, 8, 1, 9, 2]
          SorteraStigande(minLista)          ditt svar: [1, 2, 3, 5, 8, 9]
          SorteraFallande(minLista)          ditt svar: [9, 8, 5, 3, 2, 1]
          Originallistan efteråt:  [5, 3, 8, 1, 9, 2]
          Har originallistan ändrats? Det får den inte göra!

Sammanfattning: 5 RÄTT, 0 FEL, 0 inte gjorda (av 5).
Nästa steg: kör testerna för övningen. De provar fler värden.
Högerklicka på SorteraLista.Tests -> Run Tests.
```

Raderna under *Prova själv* visar bara ditt svar, eftersom du väljer värdena själv där.
</details>

## Regel
Du får **inte** använda inbyggd sortering, till exempel `lista.Sort()`,
`OrderBy()`, `Order()` eller `Array.Sort()`. Du ska skriva sorteringen
själv med loopar. Ett av testerna kontrollerar detta.

## Uppgifter

### Uppgift 1: `ArSorterad` (uppvärmning)
Returnera `true` om listan är sorterad i stigande ordning, annars `false`.

| In | Ut |
|---|---|
| `[1, 2, 2, 5]` | `true` |
| `[3, 1, 2]` | `false` |
| `[]` | `true` |

*Tips:* jämför varje tal med talet efter.

### Uppgift 2: `SorteraStigande`
Returnera en **ny** lista med talen sorterade från minst till störst.
Originallistan får inte ändras.

| In | Ut |
|---|---|
| `[5, 3, 8, 1]` | `[1, 3, 5, 8]` |

*Tips:* börja med att kopiera listan:
```csharp
var kopia = new List<int>(lista);
```
Sortera sedan kopian med **bubbelsortering**: gå igenom listan och byt plats
på två tal som står bredvid varandra om de står i fel ordning. Upprepa tills
inget behöver bytas.

Två tal kan byta plats så här:
```csharp
(kopia[i], kopia[i + 1]) = (kopia[i + 1], kopia[i]);
```

### Uppgift 3: `SorteraFallande`
Som uppgift 2, men från störst till minst.

| In | Ut |
|---|---|
| `[5, 3, 8, 1]` | `[8, 5, 3, 1]` |

## Testerna
Det finns 18 tester: 5 för uppgift 1, 7 för uppgift 2, 5 för uppgift 3
och 1 som kontrollerar regeln. Du ser resultatet under fliken **Actions**
i din fork efter varje push.
