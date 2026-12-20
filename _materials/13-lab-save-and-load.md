---
layout: material
title: "Laboratorium 13 — Dziennik bohaterów: zapis i odczyt plików"
kind: lab
week: 13
summary: "Poznajemy dyrektywę using oraz zapisujemy i odczytujemy proste dane z plików tekstowych."
published: true
content_ready: true
---

<aside class="material-callout callout-note">
<strong>Nowy, niezależny projekt</strong>
<p>Nie rozwijamy Areny Bohaterów ani DungeonRider. Zaczynamy małą aplikację konsolową <strong>Dziennik bohaterów</strong>.</p>
</aside>

## Cel laboratorium

Program przechowuje listę bohaterów i ich wyniki. Dane istnieją początkowo tylko w
pamięci. Dodamy zapis do zwykłego pliku tekstowego, a następnie odtworzymy obiekty po
ponownym uruchomieniu programu.

Po laboratorium potrafisz:

- wyjaśnić, do czego służy dyrektywa `using`,
- odróżnić dyrektywę `using` od instrukcji `using`,
- zapisać tekst lub wiele wierszy do pliku,
- sprawdzić, czy plik istnieje, i odczytać jego zawartość,
- zamienić prosty obiekt na wiersz tekstu i odtworzyć go,
- pominąć niepoprawne rekordy za pomocą `TryParse`.

Format pliku ma być prosty i czytelny dla człowieka.

---

# Wprowadzenie techniczne

## Przestrzenie nazw i dyrektywa `using`

Klasy biblioteki .NET są pogrupowane w przestrzeniach nazw. Klasa `File` znajduje się w
przestrzeni `System.IO`. Pełna nazwa tej klasy to `System.IO.File`:

```csharp
System.IO.File.WriteAllText("notatka.txt", "Pierwszy zapis");
```

Dyrektywa `using` umieszczona na początku pliku pozwala pominąć powtarzaną nazwę
przestrzeni:

```csharp
using System.IO;

File.WriteAllText("notatka.txt", "Pierwszy zapis");
```

`using System.IO;` nie kopiuje kodu, nie otwiera pliku i nie tworzy obiektu. Informuje
kompilator, w której przestrzeni nazw ma szukać krótkich nazw takich jak `File` albo
`StreamWriter`.

W projekcie włączono `ImplicitUsings`, więc część popularnych dyrektyw jest dodawana
automatycznie. Podczas laboratorium zapisujemy wybrane dyrektywy jawnie, aby zobaczyć ich
znaczenie.

### `using` z klasami z drugiego projektu

Ta sama zasada dotyczy naszych klas. `Hero` znajduje się w `HeroJournal.Core.Game`, dlatego
projekt aplikacji korzysta z:

```csharp
using HeroJournal.Core.Game;

Hero hero = new Hero("Ada", 1, 120);
```

Sama dyrektywa nie wystarczy, jeżeli projekt nie ma referencji do `HeroJournal.Core`. Referencja
udostępnia projekt, a `using` skraca nazwy jego typów.

## Dwa znaczenia słowa `using`

W C# słowo `using` występuje również jako instrukcja. Nie importuje wtedy przestrzeni nazw,
lecz pilnuje zwolnienia zasobu. Strumień zapisu powinien zostać zamknięty, aby wszystkie
dane trafiły do pliku.

```csharp
using (StreamWriter writer = new StreamWriter("dziennik.txt"))
{
    writer.WriteLine("Ada;1;120");
    writer.WriteLine("Olek;2;210");
}
```

Po wyjściu z bloku plik zostanie zamknięty, także gdy metoda zakończy się wcześniej. W tym
laboratorium większość operacji wykonamy prostszymi metodami klasy `File`, które same
otwierają i zamykają plik.

| Zapis | Znaczenie |
|---|---|
| `using System.IO;` | pozwala używać krótkich nazw typów |
| `using (...) { ... }` | zapewnia zamknięcie używanego zasobu |

## Najprostsze operacje na plikach

```csharp
using System.IO;

string path = "notatka.txt";
File.WriteAllText(path, "Pierwszy wiersz");
string text = File.ReadAllText(path);
Console.WriteLine(text);
```

`WriteAllText` zastępuje dotychczasową zawartość. Do pracy z wieloma wierszami służą:

```csharp
string[] lines = { "Ada;1;120", "Olek;2;210" };
File.WriteAllLines("bohaterowie.txt", lines);
string[] loadedLines = File.ReadAllLines("bohaterowie.txt");
```

Jeżeli chcemy zachować poprzednią zawartość i dopisać rekord:

```csharp
File.AppendAllText("wyniki.txt", "Ada;120" + Environment.NewLine);
```

Przed odczytem warto sprawdzić istnienie pliku:

```csharp
if (File.Exists("bohaterowie.txt"))
{
    string[] lines = File.ReadAllLines("bohaterowie.txt");
}
else
{
    Console.WriteLine("Brak pliku z bohaterami.");
}
```

## Ścieżka względna

Nazwa `bohaterowie.txt` jest ścieżką względną. Oznacza plik w bieżącym katalogu
uruchomionego programu, który nie zawsze jest folderem zawierającym `Program.cs`.

```csharp
Console.WriteLine(Directory.GetCurrentDirectory());
Console.WriteLine(Path.GetFullPath("heroes.txt"));
```

## Prosty format danych

Jeden bohater zajmie jeden wiersz:

```text
Ada;1;120
Olek;2;210
```

Pola oznaczają nazwę, poziom i punkty. Znak `;` jest separatorem. Taki format nie obsługuje
nazwy zawierającej średnik — jest to świadome uproszczenie.

```csharp
string line = "Ada;1;120";
string[] parts = line.Split(';');

if (parts.Length == 3 &&
    int.TryParse(parts[1], out int level) &&
    int.TryParse(parts[2], out int points))
{
    Hero hero = new Hero(parts[0], level, points);
}
```

Najpierw sprawdzamy liczbę pól i wszystkie wartości. Obiekt tworzymy dopiero wtedy, gdy
cały wiersz jest poprawny.

### Krótkie sprawdzenie

1. Gdzie znajduje się klasa `File`?
2. Czy `using System.IO;` otwiera plik?
3. Czym różni się `WriteAllText` od `AppendAllText`?
4. Po co wywołujemy `File.Exists`?
5. Dlaczego przed odczytem `parts[2]` sprawdzamy `parts.Length`?
6. Dlaczego korzystamy z `TryParse`?

---

# Projekt startowy

```powershell
dotnet build .\examples\13-hero-journal-starter\src\HeroJournal\HeroJournal.slnx
dotnet run --project .\examples\13-hero-journal-starter\src\HeroJournal\HeroJournal.App\HeroJournal.App.csproj
```

```text
13-hero-journal-starter/src/HeroJournal/
├── HeroJournal.slnx
├── HeroJournal.App/
│   ├── HeroJournal.App.csproj
│   └── Program.cs
└── HeroJournal.Core/
    ├── HeroJournal.Core.csproj
    ├── Game/Hero.cs
    └── Storage/HeroFileStorage.cs
```

Starter tworzy listę dwóch bohaterów i wyświetla ją. `HeroFileStorage` zawiera nazwę
pliku oraz puste metody oznaczone komentarzami `TODO`.

---

# Część 1. Zadania 1–3 — razem z prowadzącym

## Zadanie 1 — pierwszy zapis i odczyt

W `Program.cs` dodaj `using System.IO;`. Zapisz tekst `Laboratorium 13` do `notatka.txt`,
odczytaj go i wyświetl. Następnie pokaż pełną ścieżkę przez `Path.GetFullPath`.
Porównaj `File.WriteAllText(...)` z `System.IO.File.WriteAllText(...)`.

### Kryteria ukończenia

- [ ] Program tworzy plik i odczytuje ten sam tekst.
- [ ] Student potrafi wskazać rolę `using System.IO;`.
- [ ] Program pokazuje, gdzie powstał plik.

## Zadanie 2 — wiele wierszy i instrukcja `using`

Zapisz dwie dowolne linie do `proba.txt` za pomocą `StreamWriter`. Utwórz obiekt w instrukcji
`using`, wywołaj dwa razy `WriteLine`, a po bloku odczytaj plik przez `File.ReadAllLines`.

```csharp
using (StreamWriter writer = new StreamWriter("proba.txt"))
{
    // dwa wywołania writer.WriteLine(...)
}
```

Wyjaśnij, dlaczego oba zastosowania słowa `using` mają inne znaczenie.

### Kryteria ukończenia

- [ ] Plik zawiera dwa wiersze.
- [ ] Strumień jest tworzony w instrukcji `using`.
- [ ] Zawartość można odczytać po zakończeniu bloku.

## Zadanie 3 — zapis jednego bohatera

W `Hero` dodaj metodę:

```csharp
public string ToFileLine()
{
    return Name + ";" + Level + ";" + Points;
}
```

Uzupełnij `HeroFileStorage.SaveHero`. Metoda zapisuje wynik `ToFileLine()` do `heroes.txt`.
W `Program.cs` zapisz pierwszego bohatera i wyświetl zawartość pliku.

### Kryteria ukończenia

- [ ] Format zawiera dokładnie trzy pola.
- [ ] Za format odpowiada `Hero`.
- [ ] Za operację na pliku odpowiada `HeroFileStorage`.

---

# Część 2. Zadania 4–5 — obowiązkowo na zajęciach

## Zadanie 4 — wczytanie jednego bohatera

Uzupełnij `HeroFileStorage.LoadHero`:

1. sprawdź `File.Exists`,
2. odczytaj tekst przez `ReadAllText`,
3. podziel go przez `Split(';')`,
4. sprawdź, czy są trzy pola,
5. użyj `int.TryParse` dla poziomu i punktów,
6. utwórz `Hero` dopiero po sprawdzeniu wszystkich danych.

Gdy plik nie istnieje albo dane są błędne, metoda zwraca `null`. W `Program.cs` sprawdź
wynik przed odczytaniem jego właściwości.

### Szybki eksperyment

Usuń plik, wpisz do niego `Ada;abc;120`, a następnie `Ada;1`. Program nie może zakończyć
się błędem.

### Kryteria ukończenia

- [ ] Brak pliku jest obsłużony komunikatem.
- [ ] Liczby są sprawdzane przez `TryParse`.
- [ ] Nie powstaje częściowo wypełniony obiekt.

## Zadanie 5 — zapis i odczyt listy

Zastąp metody dla jednego bohatera metodami:

```csharp
public void SaveHeroes(List<Hero> heroes)
public List<Hero> LoadHeroes()
```

W `SaveHeroes` zbuduj `List<string>` w zwykłej pętli `foreach`, a potem wywołaj
`File.WriteAllLines`. W `LoadHeroes` odczytaj tablicę wierszy i dla każdego poprawnego
wiersza dodaj obiekt do listy. Nie używaj LINQ.

### Kryteria ukończenia

- [ ] Każdy bohater zajmuje jeden wiersz.
- [ ] Metody obsługują pustą listę.
- [ ] Odczyt zwraca pustą listę, gdy plik nie istnieje.
- [ ] Po ponownym uruchomieniu dane są odtwarzane.

---

# Część 3. Zadania 6–10 — na zajęcia lub do domu

## Zadanie 6 — dziennik wyników

Dodaj metodę zapisującą wynik w `scores.txt`. Każdy wpis zawiera nazwę i punkty.
Skorzystaj z `File.AppendAllText`, aby kolejny wpis nie usuwał poprzednich. Dodaj znak końca
wiersza przez `Environment.NewLine`.

### Kryteria ukończenia

- [ ] Trzy wywołania tworzą trzy wiersze.
- [ ] Poprzednie wyniki nie są usuwane.

## Zadanie 7 — interfejs `ITextRecord`

W folderze `Interfaces` dodaj prosty interfejs:

```csharp
public interface ITextRecord
{
    string ToFileLine();
}
```

Niech `Hero` implementuje `ITextRecord`. W `Program.cs` wywołaj metodę przez zmienną typu
`ITextRecord`.

### Kryteria ukończenia

- [ ] Interfejs opisuje tylko zamianę obiektu na wiersz.
- [ ] `Hero` implementuje interfejs.
- [ ] Metodę można wywołać przez typ interfejsu.

## Zadanie 8 — mag jako rodzaj bohatera

Dodaj klasę `Mage`, która dziedziczy po `Hero`. Mag ma właściwość `Mana`. Użyj
`base(name, level, points)` w konstruktorze. Oznacz `Hero.ToFileLine` jako `virtual`, a w
`Mage` użyj `override` i dopisz manę jako czwarte pole. Nie twórz klasy abstrakcyjnej.

### Kryteria ukończenia

- [ ] `Mage` dziedziczy po `Hero` i korzysta z `base`.
- [ ] Zapis maga zawiera cztery pola.
- [ ] Zapis zwykłego bohatera nadal zawiera trzy pola.

## Zadanie 9 — niepoprawne rekordy

Rozszerz `LoadHeroes`, aby pomijał puste wiersze, niewłaściwą liczbę pól, pustą nazwę,
wartości nienumeryczne, poziom mniejszy niż `1` i ujemne punkty. Policz poprawne oraz błędne
wiersze i wyświetl oba wyniki.

### Kryteria ukończenia

- [ ] Jeden zły wiersz nie blokuje odczytu pozostałych.
- [ ] Program pokazuje liczbę przyjętych i odrzuconych rekordów.
- [ ] Lista zawiera wyłącznie kompletne obiekty.

## Zadanie 10 — menu Dziennika bohaterów

Zbuduj proste menu w pętli `while`:

```text
1. Dodaj bohatera
2. Pokaż bohaterów
3. Zapisz do pliku
4. Wczytaj z pliku
5. Dodaj wyniki do dziennika
0. Zakończ
```

Do wyboru opcji użyj `switch`. Dane liczbowe sprawdzaj przez `int.TryParse`. Zapis i odczyt
pozostają osobnymi operacjami, aby pokazać różnicę między pamięcią a plikiem.

### Kryteria ukończenia

- [ ] Menu działa do wybrania `0`.
- [ ] Można dodać i wyświetlić kilku bohaterów.
- [ ] Zapis i odczyt są osobnymi operacjami.
- [ ] Błędna opcja lub liczba nie kończy programu.

---

## Pytania kontrolne

1. Do czego służy dyrektywa `using System.IO;`?
2. Czy dyrektywa `using` dodaje referencję do projektu?
3. Do czego służy instrukcja `using (StreamWriter ...)`?
4. Gdzie powstaje plik wskazany ścieżką względną?
5. Która metoda nadpisuje plik, a która dopisuje dane?
6. Dlaczego przed `ReadAllLines` sprawdzamy `File.Exists`?
7. Dlaczego każdy bohater zajmuje osobny wiersz?
8. Po co sprawdzamy liczbę elementów po `Split`?
9. Dlaczego `TryParse` pasuje do danych pochodzących z pliku?
10. Jaka jest różnica między danymi w `List<Hero>` a danymi w `heroes.txt`?

## Co oddać

- solucję `HeroJournal.slnx` po wykonaniu zadań 1–5,
- klasy `Hero` i `HeroFileStorage`,
- działający zapis i odczyt `List<Hero>`,
- plik `heroes.txt` zawierający co najmniej dwóch bohaterów,
- odpowiedź: „Jakie dwa znaczenia ma słowo `using` użyte w tym laboratorium?”.

Zadania 6–10 można wykonać na zajęciach albo dokończyć w domu.

## Podsumowanie

Obiekt istnieje tylko podczas działania programu, natomiast plik pozwala zachować jego dane.
Dyrektywa `using` upraszcza nazwy typów, a instrukcja `using` pilnuje zwolnienia zasobu.
Prosty format tekstowy, `File.Exists` i `TryParse` wystarczają do przygotowania pierwszego
czytelnego mechanizmu zapisu i odczytu.
