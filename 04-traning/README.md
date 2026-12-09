# Övning 04: Träning – 40 små uppgifter

Många korta uppgifter där du får öva mycket. Varje uppgift är en egen metod
och tar oftast bara några rader kod. För varje uppgift står **exakt vad som
ska komma ut**.

| Del | Fil att skriva i | Uppgifter | Läs först |
|---|---|---|---|
| 1. Räkna | [`Traning/Rakna.cs`](Traning/Rakna.cs) | 1–8 | [Variabler och datatyper](../guider/variabler-och-datatyper.md) |
| 2. Text | [`Traning/Text.cs`](Traning/Text.cs) | 9–16 | [Arbeta med text](../guider/variabler-och-datatyper.md#arbeta-med-text) |
| 3. Villkor | [`Traning/Villkor.cs`](Traning/Villkor.cs) | 17–24 | [Villkor och loopar](../guider/villkor-och-loopar.md) |
| 4. Loopar | [`Traning/Loopar.cs`](Traning/Loopar.cs) | 25–32 | [Villkor och loopar](../guider/villkor-och-loopar.md) |
| 5. Arrayer | [`Traning/Arrayer.cs`](Traning/Arrayer.cs) | 33–40 | [Villkor och loopar](../guider/villkor-och-loopar.md#arrayer) |

Uppgifterna blir lite svårare inom varje del. Den sista i varje del är en
**utmaning**. ⭐

## Så jobbar du

1. Öppna filen för delen och leta upp uppgiften.
2. Ta bort `throw new NotImplementedException();` och skriv din kod.
3. **Kör programmet** `Traning.Provkor` (▶). Raderna för uppgiften ska visa `RÄTT`.
   Se [▶ Kör programmet](#-kör-programmet--gör-det-innan-du-kör-testerna) nedan.
4. **Testa** först när programmet visar `RÄTT`: högerklicka på **Traning.Tests** i Solution Explorer → **Run Tests**. Testet för uppgiften ska bli grönt.
5. Commit, och nästa uppgift. Pusha i slutet av lektionen.

Du behöver inte göra uppgifterna i ordning. Fastnar du, hoppa till nästa
och kom tillbaka senare.

### Om ett test blir rött
Felmeddelandet säger exakt vad som är fel:
```
Medel(3, 4) ska bli 3.5, men blev 3.
```
Kör programmet och titta på raden för samma uppgift. Se också [Testkör din kod själv](../guider/testkora.md).

---

## ▶ Kör programmet – gör det INNAN du kör testerna

Efter varje uppgift ska du **köra programmet** och se vad din kod faktiskt
gör. Testerna kör du först när programmet visar rätt svar.

**Vad är det som körs?** Övningen har tre projekt, men bara ett av dem är ett program:

| Projekt | Vad det är | Kan det startas? |
|---|---|---|
| `Traning` | **Klassbibliotek.** Här skriver du din kod (`Rakna.cs`, `Text.cs` och de andra). | Nej. Det har ingen startpunkt. |
| `Traning.Provkor` | **Program.** Anropar dina metoder och skriver ut svaren. | **Ja.** Projektfilen har `<OutputType>Exe</OutputType>`, och `Program.cs` är startpunkten. |
| `Traning.Tests` | **Testerna** som rättar din kod. | Nej. De körs i Test Explorer. |

**Så kör du programmet**
- **Visual Studio:** högerklicka på `Traning.Provkor` i Solution Explorer → **Set as Startup Project** → tryck **▶ Start** (F5).
  Projektnamnet blir fetstilt. Får du felet *"A project with an output type of class library cannot be started directly"* är fel projekt valt.
- **Terminalen:** `dotnet run --project 04-traning/Traning.Provkor`

**Så läser du utskriften.** Varje rad visar vad din metod svarade (*ditt svar*) bredvid vad den ska svara (*ska bli*):

Innan du har skrivit någon kod:
```
  –        3  Medel(3, 4)                        ska bli: 3.5            ditt svar: (inte gjord än)
```
När uppgiften är rätt:
```
  RÄTT     3  Medel(3, 4)                        ska bli: 3.5            ditt svar: 3.5
```
När något är fel (här räknar metoden med heltal, så decimalerna försvinner):
```
  FEL      3  Medel(3, 4)                        ska bli: 3.5            ditt svar: 3.0
```

| Står det | Betyder | Gör så här |
|---|---|---|
| `RÄTT` | Ditt svar stämmer med exemplet | Kör testerna. De provar fler värden, t.ex. 0 och negativa tal |
| `FEL` | Ditt svar är fel | Jämför *ditt svar* med *ska bli*. Läs koden igen eller använd [debuggern](../guider/testkora.md#3-debuggern-stega-igenom-koden) |
| `–` | Uppgiften är inte gjord än | Ta bort `throw new NotImplementedException();` och skriv din kod |
| `KRASCH` | Koden kraschade | Felet står på raden, t.ex. `IndexOutOfRangeException` |

Längst ner i `Program.cs` finns **Prova själv**. Där byter du värden och lägger till egna rader.

Programmet går igenom **alla** anrop i tabellerna nedan, i samma ordning. Kolumnen *Ska bli* i tabellen är samma som *ska bli* i programmet.

<details>
<summary><b>Så här ska hela utskriften se ut när alla uppgifter är klara</b> (klicka)</summary>

```
=== Övning 04: Träning ===
Ditt program kör dina metoder och jämför svaren med exemplen i README.

Del 1: Räkna (Rakna.cs)
  RÄTT     1  Dubbla(4)                          ska bli: 8              ditt svar: 8
  RÄTT     1  Dubbla(-3)                         ska bli: -6             ditt svar: -6
  RÄTT     2  Kvadrat(5)                         ska bli: 25             ditt svar: 25
  RÄTT     2  Kvadrat(-4)                        ska bli: 16             ditt svar: 16
  RÄTT     3  Medel(3, 4)                        ska bli: 3.5            ditt svar: 3.5
  RÄTT     3  Medel(10, 20)                      ska bli: 15.0           ditt svar: 15.0
  RÄTT     4  Rest(17, 5)                        ska bli: 2              ditt svar: 2
  RÄTT     4  Rest(10, 2)                        ska bli: 0              ditt svar: 0
  RÄTT     5  HelaMinuter(130)                   ska bli: 2              ditt svar: 2
  RÄTT     5  HelaMinuter(59)                    ska bli: 0              ditt svar: 0
  RÄTT     6  CelsiusTillFahrenheit(100)         ska bli: 212.0          ditt svar: 212.0
  RÄTT     6  CelsiusTillFahrenheit(37.5)        ska bli: 99.5           ditt svar: 99.5
  RÄTT     7  Rektangelarea(3, 4)                ska bli: 12.0           ditt svar: 12.0
  RÄTT     7  Rektangelarea(2.5, 2)              ska bli: 5.0            ditt svar: 5.0
  RÄTT     8  MedMoms(100)                       ska bli: 125.0          ditt svar: 125.0
  RÄTT     8  MedMoms(80)                        ska bli: 100.0          ditt svar: 100.0

Del 2: Text (Text.cs)
  RÄTT     9  Halsa("Ali")                       ska bli: "Hej, Ali!"    ditt svar: "Hej, Ali!"
  RÄTT    10  AntalTecken("hej då")              ska bli: 6              ditt svar: 6
  RÄTT    10  AntalTecken("")                    ska bli: 0              ditt svar: 0
  RÄTT    11  ForstaTecknet("Sara")              ska bli: 'S'            ditt svar: 'S'
  RÄTT    12  Versaler("Hej Då 2")               ska bli: "HEJ DÅ 2"     ditt svar: "HEJ DÅ 2"
  RÄTT    13  Presentera("Sara", 16)             ska bli: "Jag heter Sara och är 16 år." ditt svar: "Jag heter Sara och är 16 år."
  RÄTT    14  AntalA("banan")                    ska bli: 2              ditt svar: 2
  RÄTT    14  AntalA("Anna")                     ska bli: 1              ditt svar: 1
  RÄTT    15  Baklanges("abc")                   ska bli: "cba"          ditt svar: "cba"
  RÄTT    15  Baklanges("")                      ska bli: ""             ditt svar: ""
  RÄTT    16  ArPalindrom("kajak")               ska bli: true           ditt svar: true
  RÄTT    16  ArPalindrom("bil")                 ska bli: false          ditt svar: false

Del 3: Villkor (Villkor.cs)
  RÄTT    17  ArPositivt(5)                      ska bli: true           ditt svar: true
  RÄTT    17  ArPositivt(0)                      ska bli: false          ditt svar: false
  RÄTT    18  ArMyndig(18)                       ska bli: true           ditt svar: true
  RÄTT    18  ArMyndig(17)                       ska bli: false          ditt svar: false
  RÄTT    19  MinstAvTre(4, 2, 9)                ska bli: 2              ditt svar: 2
  RÄTT    19  MinstAvTre(-1, 0, -5)              ska bli: -5             ditt svar: -5
  RÄTT    20  Tecken(5)                          ska bli: "positivt"     ditt svar: "positivt"
  RÄTT    20  Tecken(-3)                         ska bli: "negativt"     ditt svar: "negativt"
  RÄTT    20  Tecken(0)                          ska bli: "noll"         ditt svar: "noll"
  RÄTT    21  Biljettpris(8)                     ska bli: 50             ditt svar: 50
  RÄTT    21  Biljettpris(12)                    ska bli: 100            ditt svar: 100
  RÄTT    21  Biljettpris(65)                    ska bli: 70             ditt svar: 70
  RÄTT    22  Veckodag(1)                        ska bli: "måndag"       ditt svar: "måndag"
  RÄTT    22  Veckodag(7)                        ska bli: "söndag"       ditt svar: "söndag"
  RÄTT    22  Veckodag(9)                        ska bli: "ogiltig"      ditt svar: "ogiltig"
  RÄTT    23  FizzBuzz(9)                        ska bli: "Fizz"         ditt svar: "Fizz"
  RÄTT    23  FizzBuzz(10)                       ska bli: "Buzz"         ditt svar: "Buzz"
  RÄTT    23  FizzBuzz(15)                       ska bli: "FizzBuzz"     ditt svar: "FizzBuzz"
  RÄTT    23  FizzBuzz(7)                        ska bli: "7"            ditt svar: "7"
  RÄTT    24  ArSkottar(2024)                    ska bli: true           ditt svar: true
  RÄTT    24  ArSkottar(1900)                    ska bli: false          ditt svar: false
  RÄTT    24  ArSkottar(2000)                    ska bli: true           ditt svar: true

Del 4: Loopar (Loopar.cs)
  RÄTT    25  Stjarnor(5)                        ska bli: "*****"        ditt svar: "*****"
  RÄTT    25  Stjarnor(0)                        ska bli: ""             ditt svar: ""
  RÄTT    26  RaknaTill(5)                       ska bli: "1 2 3 4 5"    ditt svar: "1 2 3 4 5"
  RÄTT    27  Nedrakning(3)                      ska bli: "3 2 1 Start!" ditt svar: "3 2 1 Start!"
  RÄTT    28  SummaJamna(10)                     ska bli: 30             ditt svar: 30
  RÄTT    28  SummaJamna(5)                      ska bli: 6              ditt svar: 6
  RÄTT    29  Fakultet(5)                        ska bli: 120            ditt svar: 120
  RÄTT    29  Fakultet(0)                        ska bli: 1              ditt svar: 1
  RÄTT    30  Potens(2, 3)                       ska bli: 8              ditt svar: 8
  RÄTT    30  Potens(7, 0)                       ska bli: 1              ditt svar: 1
  RÄTT    31  AntalSiffror(12345)                ska bli: 5              ditt svar: 5
  RÄTT    31  AntalSiffror(0)                    ska bli: 1              ditt svar: 1
  RÄTT    32  Siffersumma(1234)                  ska bli: 10             ditt svar: 10
  RÄTT    32  Siffersumma(99)                    ska bli: 18             ditt svar: 18

Del 5: Arrayer (Arrayer.cs)
  RÄTT    33  Forsta([4, 8, 1])                  ska bli: 4              ditt svar: 4
  RÄTT    34  Sista([4, 8, 1])                   ska bli: 1              ditt svar: 1
  RÄTT    35  Minsta([4, 8, 1, 6])               ska bli: 1              ditt svar: 1
  RÄTT    35  Minsta([-2, -9, 0])                ska bli: -9             ditt svar: -9
  RÄTT    36  Innehaller([4, 8, 1], 8)           ska bli: true           ditt svar: true
  RÄTT    36  Innehaller([4, 8, 1], 5)           ska bli: false          ditt svar: false
  RÄTT    37  AntalNegativa([3, -1, 0, -7])      ska bli: 2              ditt svar: 2
  RÄTT    38  IndexAv([4, 8, 1, 8], 8)           ska bli: 1              ditt svar: 1
  RÄTT    38  IndexAv([4, 8, 1], 5)              ska bli: -1             ditt svar: -1
  RÄTT    39  Dubblera([1, 2, 3])                ska bli: [2, 4, 6]      ditt svar: [2, 4, 6]
  RÄTT    40  BaraJamna([1, 2, 3, 4, 6])         ska bli: [2, 4, 6]      ditt svar: [2, 4, 6]
  RÄTT    40  BaraJamna([1, 3])                  ska bli: []             ditt svar: []

Prova själv (byt värden!)
          Minsta(mittaTal)                   ditt svar: -3
          AntalNegativa(mittaTal)            ditt svar: 2
          Dubblera(mittaTal)                 ditt svar: [8, 16, -2, 12, -6]
          Presentera("Kim", 17)              ditt svar: "Jag heter Kim och är 17 år."

Sammanfattning: 76 RÄTT, 0 FEL, 0 inte gjorda (av 76).
Nästa steg: kör testerna för övningen. De provar fler värden.
Högerklicka på Traning.Tests -> Run Tests.
```

Raderna under *Prova själv* visar bara ditt svar, eftersom du väljer värdena själv där.
</details>

## Del 1: Räkna (`Rakna.cs`)

| Nr | Uppgift | Anrop | Ska bli |
|---|---|---|---|
| 1 | Talet gånger två | `Dubbla(4)` | `8` |
| | | `Dubbla(-3)` | `-6` |
| 2 | Talet gånger sig självt | `Kvadrat(5)` | `25` |
| | | `Kvadrat(-4)` | `16` |
| 3 | Medelvärdet som decimaltal | `Medel(3, 4)` | `3.5` |
| | | `Medel(10, 20)` | `15.0` |
| 4 | Resten vid division | `Rest(17, 5)` | `2` |
| | | `Rest(10, 2)` | `0` |
| 5 | Sekunder till hela minuter | `HelaMinuter(130)` | `2` |
| | | `HelaMinuter(59)` | `0` |
| 6 | Celsius till Fahrenheit: `C * 9 / 5 + 32` | `CelsiusTillFahrenheit(100)` | `212.0` |
| | | `CelsiusTillFahrenheit(37.5)` | `99.5` |
| 7 | Arean av en rektangel | `Rektangelarea(3, 4)` | `12.0` |
| | | `Rektangelarea(2.5, 2)` | `5.0` |
| 8 | Pris med 25 % moms | `MedMoms(100)` | `125.0` |
| | | `MedMoms(80)` | `100.0` |

## Del 2: Text (`Text.cs`)

| Nr | Uppgift | Anrop | Ska bli |
|---|---|---|---|
| 9 | Hälsning | `Halsa("Ali")` | `"Hej, Ali!"` |
| 10 | Antal tecken | `AntalTecken("hej då")` | `6` |
| | | `AntalTecken("")` | `0` |
| 11 | Första tecknet (en `char`) | `ForstaTecknet("Sara")` | `'S'` |
| 12 | Stora bokstäver | `Versaler("Hej Då 2")` | `"HEJ DÅ 2"` |
| 13 | Presentation | `Presentera("Sara", 16)` | `"Jag heter Sara och är 16 år."` |
| 14 | Antal små `a` | `AntalA("banan")` | `2` |
| | | `AntalA("Anna")` | `1` |
| 15 | Texten baklänges | `Baklanges("abc")` | `"cba"` |
| | | `Baklanges("")` | `""` |
| 16 ⭐ | Samma framlänges och baklänges? | `ArPalindrom("kajak")` | `true` |
| | | `ArPalindrom("bil")` | `false` |

## Del 3: Villkor (`Villkor.cs`)

| Nr | Uppgift | Anrop | Ska bli |
|---|---|---|---|
| 17 | Större än noll? | `ArPositivt(5)` | `true` |
| | | `ArPositivt(0)` | `false` |
| 18 | 18 år eller äldre? | `ArMyndig(18)` | `true` |
| | | `ArMyndig(17)` | `false` |
| 19 | Minst av tre tal | `MinstAvTre(4, 2, 9)` | `2` |
| | | `MinstAvTre(-1, 0, -5)` | `-5` |
| 20 | Positivt, negativt eller noll | `Tecken(5)` | `"positivt"` |
| | | `Tecken(-3)` | `"negativt"` |
| | | `Tecken(0)` | `"noll"` |
| 21 | Biljettpris: under 12 → 50, 65+ → 70, annars 100 | `Biljettpris(8)` | `50` |
| | | `Biljettpris(12)` | `100` |
| | | `Biljettpris(65)` | `70` |
| 22 | Veckodag 1–7, annars `"ogiltig"` | `Veckodag(1)` | `"måndag"` |
| | | `Veckodag(7)` | `"söndag"` |
| | | `Veckodag(9)` | `"ogiltig"` |
| 23 | FizzBuzz | `FizzBuzz(9)` | `"Fizz"` |
| | | `FizzBuzz(10)` | `"Buzz"` |
| | | `FizzBuzz(15)` | `"FizzBuzz"` |
| | | `FizzBuzz(7)` | `"7"` |
| 24 ⭐ | Skottår? | `ArSkottar(2024)` | `true` |
| | | `ArSkottar(1900)` | `false` |
| | | `ArSkottar(2000)` | `true` |

## Del 4: Loopar (`Loopar.cs`)

| Nr | Uppgift | Anrop | Ska bli |
|---|---|---|---|
| 25 | Stjärnor i rad | `Stjarnor(5)` | `"*****"` |
| | | `Stjarnor(0)` | `""` |
| 26 | Räkna från 1 | `RaknaTill(5)` | `"1 2 3 4 5"` |
| 27 | Nedräkning | `Nedrakning(3)` | `"3 2 1 Start!"` |
| 28 | Summan av jämna tal upp till n | `SummaJamna(10)` | `30` |
| | | `SummaJamna(5)` | `6` |
| 29 | Fakultet: 1 · 2 · … · n | `Fakultet(5)` | `120` |
| | | `Fakultet(0)` | `1` |
| 30 | Potens med loop | `Potens(2, 3)` | `8` |
| | | `Potens(7, 0)` | `1` |
| 31 | Antal siffror | `AntalSiffror(12345)` | `5` |
| | | `AntalSiffror(0)` | `1` |
| 32 ⭐ | Summan av siffrorna | `Siffersumma(1234)` | `10` |
| | | `Siffersumma(99)` | `18` |

## Del 5: Arrayer (`Arrayer.cs`)

| Nr | Uppgift | Anrop | Ska bli |
|---|---|---|---|
| 33 | Första talet | `Forsta([4, 8, 1])` | `4` |
| 34 | Sista talet | `Sista([4, 8, 1])` | `1` |
| 35 | Minsta talet | `Minsta([4, 8, 1, 6])` | `1` |
| | | `Minsta([-2, -9, 0])` | `-9` |
| 36 | Finns talet? | `Innehaller([4, 8, 1], 8)` | `true` |
| | | `Innehaller([4, 8, 1], 5)` | `false` |
| 37 | Antal negativa tal | `AntalNegativa([3, -1, 0, -7])` | `2` |
| 38 | Var finns talet? (`-1` om det saknas) | `IndexAv([4, 8, 1, 8], 8)` | `1` |
| | | `IndexAv([4, 8, 1], 5)` | `-1` |
| 39 | Ny array med dubbla tal | `Dubblera([1, 2, 3])` | `[2, 4, 6]` |
| 40 ⭐ | Ny array med bara jämna tal | `BaraJamna([1, 2, 3, 4, 6])` | `[2, 4, 6]` |
| | | `BaraJamna([1, 3])` | `[]` |

> I tabellen skrivs arrayer som `[4, 8, 1]`. I C#-kod kan du skriva precis så när du
> anropar en metod, `Forsta([4, 8, 1])`, eller `new[] { 4, 8, 1 }` i en variabel.

---

## Testerna
Det finns 40 tester, ett per uppgift. Testerna provar fler värden än de i
tabellen, särskilt **kantfall** som `0`, negativa tal och tomma arrayer.

## Mina framsteg
Kopiera listan till ett papper eller en egen fil och bocka av:

```
Del 1  [ ]1  [ ]2  [ ]3  [ ]4  [ ]5  [ ]6  [ ]7  [ ]8
Del 2  [ ]9  [ ]10 [ ]11 [ ]12 [ ]13 [ ]14 [ ]15 [ ]16⭐
Del 3  [ ]17 [ ]18 [ ]19 [ ]20 [ ]21 [ ]22 [ ]23 [ ]24⭐
Del 4  [ ]25 [ ]26 [ ]27 [ ]28 [ ]29 [ ]30 [ ]31 [ ]32⭐
Del 5  [ ]33 [ ]34 [ ]35 [ ]36 [ ]37 [ ]38 [ ]39 [ ]40⭐
```
