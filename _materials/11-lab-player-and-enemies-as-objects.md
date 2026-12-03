---
layout: material
title: "Laboratorium 11 — DungeonRider: interfejsy i interakcje"
kind: lab
week: 11
summary: "Refaktoryzacja elementów mapy do wspólnych interfejsów oraz rozbudowa gry o skarby, walkę i losowe zdarzenia."
published: true
content_ready: true
---

<aside class="material-callout callout-note">
<strong>Kod startowy</strong>
<p>Kod startowy zostanie przekazany przez prowadzącego w ramach assignmentu na platformie <code>classroom50.org</code>. Projekt jest działającą grą bez interfejsów. Nie tworzysz gry od początku — refaktoryzujesz istniejący kod.</p>
</aside>

## Cel laboratorium

Mapa DungeonRider zawiera złoto, broń, skrzynię i przeciwnika. Każda klasa przechowuje
pozycję oraz symbol, lecz gra ma dla niej osobną listę, osobną pętlę renderującą i osobny
fragment obsługujący interakcję. Dodanie kolejnego elementu wymaga zmian w wielu miejscach.

Podczas laboratorium zachowasz dotychczasowe działanie programu i krok po kroku zastąpisz
powtarzalny kod wspólnymi interfejsami.

```text
osobne listy → IMapElement → wspólna lista → IInteractable → nowe elementy → walka
```

Po laboratorium potrafisz:

- zdefiniować prosty interfejs i zaimplementować go w kilku niezależnych klasach,
- przechowywać różne obiekty w jednej kolekcji opisanej wspólnym interfejsem,
- wywołać zachowanie bez sprawdzania konkretnej klasy obiektu,
- przygotować interfejsy potrzebne do walki,
- generować liczby pseudolosowe za pomocą klasy `Random`,
- rozdzielić odpowiedzialności mapy, elementów i rozgrywki.

<aside class="material-callout callout-note">
<strong>Ograniczenia</strong>
<p>Nie używaj dziedziczenia klas, LINQ, lambd, delegatów, <code>record</code>, parametrów <code>ref</code> ani <code>out</code>. Korzystaj ze zwykłych klas, interfejsów, list, pętli, metod i instrukcji warunkowych.</p>
</aside>

---

# Wprowadzenie — liczby pseudolosowe i klasa `Random`

W grze nie chcemy, aby każda skrzynia zawsze zawierała tyle samo złota, a każdy cios zadawał
identyczne obrażenia. Do generowania liczb pseudolosowych służy klasa `Random`.

## Wspólny generator

```csharp
int damage = Random.Shared.Next(3, 9);
```

`Random.Shared` udostępnia jeden wspólny generator. Program korzysta z algorytmu, dlatego
otrzymane liczby są **pseudolosowe**. Dla gry jest to wystarczające — kolejne wyniki
sprawiają wrażenie losowych.

Nie twórz nowego `Random` przed każdym losowaniem. W tym laboratorium wszystkie obiekty
korzystają z `Random.Shared`, dlatego generatora nie trzeba przekazywać jako parametru.

## Metoda `Next`

```csharp
int damage = Random.Shared.Next(3, 9);
```

Pierwsza granica należy do przedziału, druga nie. Wynikiem może być liczba od `3` do `8`.

```text
Random.Shared.Next(minimum, maximum)
                   └ włącznie  └ wyłącznie
```

Jeżeli chcemy uzyskać wynik od 5 do 15 włącznie, zapisujemy:

```csharp
int gold = Random.Shared.Next(5, 16);
```

Można również przekazać tylko górną granicę:

```csharp
int index = Random.Shared.Next(4); // 0, 1, 2 albo 3
```

## Losowanie wewnątrz obiektu

```csharp
public class TreasureChest
{
    public int DrawGold()
    {
        return Random.Shared.Next(10, 31);
    }
}
```

Każdy element może losować potrzebną wartość wewnątrz swojej metody. Interfejs interakcji
opisuje wtedy wyłącznie kontakt elementu z graczem i nie zawiera generatora.

## Krótkie sprawdzenie

1. Jakie wyniki może zwrócić `Random.Shared.Next(2, 6)`?
2. Jak zapisać losowanie liczby od 10 do 20 włącznie?
3. Dlaczego korzystamy z `Random.Shared`, zamiast tworzyć `new Random()` przed każdym losowaniem?
4. Co oznacza określenie „liczba pseudolosowa”?

---

# Część 1. Punkt wyjścia — działająca gra bez interfejsów

## Starter

Uruchom projekt:

```powershell
dotnet build .\src\DungeonRider\DungeonRider.slnx
dotnet run --project .\src\DungeonRider\DungeonRider.App\DungeonRider.App.csproj
```

## Co kontynuujemy z Lab 10?

Starter nie jest nową grą. Powstał przez rozbudowanie końcowego rozwiązania Lab 10. Nadal
korzystamy z trzech najważniejszych klas utworzonych podczas poprzedniej refaktoryzacji:

- `DungeonMap` jest właścicielem tablicy pól i pilnuje granic mapy,
- `Player` przechowuje stan jednej postaci,
- `DungeonGame` łączy mapę z graczem i reprezentuje jedną rozgrywkę.

W Lab 10 przenieśliśmy dane z luźnych zmiennych do obiektów. Dzięki temu w Lab 11 możemy
dodawać kolejne obiekty świata. Nie cofamy tamtej refaktoryzacji: tablica mapy nadal jest
prywatna, pozycja nadal należy do gracza, a `Program` nadal nie zmienia tych danych
bezpośrednio.

```text
Lab 10                                      Starter Lab 11
mapa + gracz                         →      mapa + gracz + elementy mapy
gracz: pozycja i liczniki            →      gracz: zdrowie, złoto i siła ataku
mapa: ściany, podłoga i wyjście      →      dodatkowe obiekty rysowane nad mapą
ruch gracza                           →      ruch zakończony interakcją z obiektem
```

## Struktura projektu

```text
DungeonRider/
└── src/
    └── DungeonRider/
        ├── DungeonRider.slnx
        ├── DungeonRider.App/
        │   ├── Program.cs
        │   └── UI/
        │       └── MapRenderer.cs
        └── DungeonRider.Core/
            ├── Maps/
            │   └── DungeonMap.cs
            └── Game/
                ├── Player.cs
                ├── DungeonGame.cs
                └── Elements/
                    ├── Gold.cs
                    ├── Weapon.cs
                    ├── TreasureChest.cs
                    └── Enemy.cs
```

Solucja składa się z dwóch projektów:

- `DungeonRider.App` odpowiada za klawiaturę, konsolę i wyświetlanie,
- `DungeonRider.Core` zawiera model oraz zasady gry i nie odczytuje klawiatury.

`MapRenderer` może wypisać stan gry, ale nie powinien przyznawać złota ani zadawać obrażeń.
Klasy z `Core` mogą zmieniać stan rozgrywki, ale nie powinny pytać użytkownika o naciśnięty
klawisz.

## Od czego rozpocząć czytanie kodu?

Nie czytaj plików w kolejności alfabetycznej. Prześledź program od miejsca uruchomienia do
wykonania pojedynczego ruchu:

1. Otwórz `DungeonRider.App/Program.cs` i znajdź metodę `Main`.
2. Przejdź do `DungeonGame.CreateSample`, aby zobaczyć, jakie obiekty tworzą przykładową grę.
3. Otwórz konstruktory `DungeonMap`, `Player` oraz czterech klas z katalogu `Elements`.
4. Wróć do pętli w `Main` i sprawdź, jak klawisz jest zamieniany na `dx` oraz `dy`.
5. Przejdź do `DungeonGame.TryMovePlayer`, która sprawdza ruch i uruchamia interakcję.
6. Przeczytaj `HandleInteraction`, zwracając uwagę na cztery podobne pętle.
7. Na końcu otwórz `MapRenderer.Print` oraz `GetSymbol` i sprawdź sposób rysowania mapy.

Ta kolejność odpowiada rzeczywistemu przepływowi programu: najpierw gra powstaje, potem
użytkownik wydaje polecenie, model zmienia stan, a renderer pokazuje wynik.

## Klasy znane z poprzedniego laboratorium

### `DungeonMap` — plansza i jej stałe pola

Plik: `DungeonRider.Core/Maps/DungeonMap.cs`.

Wewnątrz klasy nadal znajduje się prywatna tablica `char[,] fields`. Przechowuje ona tylko
podstawowe pola planszy: `#` oznacza ścianę, `.` podłogę, a `>` wyjście.

Metody `GetField`, `SetField`, `IsInside` i `IsWalkable` działają tak samo jak po
refaktoryzacji z Lab 10. Złoto, broń, skrzynia i przeciwnik **nie są wpisywani do tej
tablicy**. Są osobnymi obiektami posiadającymi własne pozycje. Dzięki temu pod przedmiotem
nadal istnieje pole podłogi i nie trzeba odtwarzać go po zebraniu przedmiotu.

### `Player` — stan i proste operacje gracza

Plik: `DungeonRider.Core/Game/Player.cs`.

Do znanych właściwości `Name`, `X`, `Y` oraz `MovesCount` doszły:

- `Health` — aktualne punkty zdrowia,
- `Gold` — zebrane złoto,
- `AttackPower` — podstawowa siła ataku.

Stan można odczytać z innych klas, ale zmieniają go metody `MoveTo`, `AddGold`,
`EquipWeapon` i `TakeDamage`. Przykładowo `TakeDamage` pilnuje, aby zdrowie nie spadło
poniżej zera. `Program` nie wykonuje przypisania `player.Health = ...`.

W Lab 10 gracz sam sprawdzał ruch w `TryMove`. W starterze Lab 11 decyzja wymagająca mapy
i elementów została przeniesiona do `DungeonGame.TryMovePlayer`. `Player.MoveTo` zatwierdza
już sprawdzoną pozycję i zwiększa licznik ruchów.

### `DungeonGame` — koordynator rozgrywki

Plik: `DungeonRider.Core/Game/DungeonGame.cs`.

Klasa nadal przechowuje `Map` i `Player`, ale doszły do niej:

- cztery listy elementów mapy,
- `LastMessage` z wynikiem ostatniego ruchu lub interakcji,
- `CreateSample`, które buduje przykładowy poziom,
- `TryMovePlayer`, które obsługuje próbę ruchu,
- `HandleInteraction`, które sprawdza obiekt na polu gracza,
- `IsFinished`, które rozpoznaje zwycięstwo lub porażkę.

`DungeonGame` jest obecnie miejscem, które zna wszystkie konkretne rodzaje elementów. Kod
działa, ale ta wiedza powoduje powtórzenia. Właśnie tę zależność będziemy stopniowo usuwać.

## Klasy dodane w Lab 11

Wszystkie znajdują się w katalogu `DungeonRider.Core/Game/Elements`. Na razie są zwykłymi,
niezależnymi klasami i nie implementują żadnego wspólnego interfejsu.

Na mapie znajdują się cztery rodzaje elementów:

| Symbol | Klasa | Najważniejszy stan | Działanie |
|---|---|---|---|
| `$` | `Gold` | `Amount`, `Collected` | zwiększa ilość złota i oznacza się jako zebrane |
| `)` | `Weapon` | `AttackBonus`, `Collected` | zwiększa siłę ataku i oznacza się jako zebrana |
| `C` | `TreasureChest` | `GoldAmount`, `Opened` | przekazuje zawartość i oznacza się jako otwarta |
| `E` | `Enemy` | `Health`, `Damage`, `IsAlive` | otrzymuje obrażenia i kontratakuje, jeżeli żyje |

Każda klasa ma też `X`, `Y` i `Symbol`. Te powtarzające się właściwości są pierwszą
wskazówką, że różne klasy opisują ten sam ogólny rodzaj pojęcia: element znajdujący się na
mapie.

Element usunięty z gry nie jest od razu kasowany z listy. Złoto i broń mają właściwość
`Collected`, skrzynia `Opened`, a przeciwnik `IsAlive`. Renderer i logika interakcji
pomijają obiekty, które nie powinny być już aktywne.

## Jak powstaje przykładowa rozgrywka?

Metoda `DungeonGame.CreateSample` wykonuje kolejno następujące operacje:

1. Tworzy mapę o wymiarach 12 × 7.
2. Ustawia wyjście oraz dwie dodatkowe ściany.
3. Tworzy gracza na pozycji `(2, 2)`.
4. Tworzy obiekt `DungeonGame` łączący mapę z graczem.
5. Dodaje do osobnych list złoto, broń, skrzynię i przeciwnika.
6. Zwraca kompletny obiekt gotowy do przekazania rendererowi i pętli gry.

```csharp
DungeonGame game = DungeonGame.CreateSample();
```

Po tym jednym wywołaniu zmienna `game` prowadzi do całego stanu aktualnej rozgrywki.

## Co dzieje się po naciśnięciu klawisza?

Dla przykładu prześledź naciśnięcie klawisza `D`:

```text
Program odczytuje D
        ↓
ustawia dx = 1 oraz dy = 0
        ↓
wywołuje game.TryMovePlayer(1, 0)
        ↓
DungeonGame oblicza następną pozycję
        ↓
DungeonMap.IsWalkable sprawdza ścianę i granice
        ↓
Player.MoveTo zatwierdza ruch
        ↓
DungeonGame.HandleInteraction sprawdza element na nowym polu
        ↓
MapRenderer.Print wyświetla zmieniony stan
```

Jeżeli pole jest ścianą, `TryMovePlayer` ustawia komunikat „Ruch zablokowany” i nie zmienia
pozycji. Jeżeli ruch się uda, gracz zmienia pozycję, a następnie gra szuka obiektu na nowym
polu.

## Jak działa interakcja w starterze?

`HandleInteraction` nie ma jeszcze wspólnego sposobu obsługi elementów. Wykonuje cztery
osobne pętle: przeszukuje kolejno `GoldItems`, `Weapons`, `Chests` oraz `Enemies`.

Po znalezieniu obiektu metoda sama wykonuje odpowiednią operację, na przykład:

```csharp
Player.AddGold(gold.Amount);
gold.Collect();
```

Oznacza to, że `DungeonGame` zna zarówno sposób wyszukiwania każdego typu, jak i szczegóły
jego działania. Kod jest celowo napisany w ten sposób, aby kolejne zadania pokazały problem
i pozwoliły go rozwiązać przez refaktoryzację.

## Jak powstaje obraz mapy?

`MapRenderer.Print` przechodzi przez wszystkie współrzędne planszy. Dla każdego pola stosuje
następującą kolejność:

1. jeżeli na polu stoi gracz — wyświetla `@`,
2. w przeciwnym razie `GetSymbol` szuka aktywnego elementu,
3. jeżeli elementu nie ma — wyświetla znak z `DungeonMap`.

Elementy są więc rysowane „nad” podłogą, a gracz „nad” elementami. `GetSymbol` zawiera
jednak cztery niemal identyczne pętle. To drugi, obok `HandleInteraction`, punkt wymagający
zmiany podczas refaktoryzacji.

## Gdzie znajduje się problem do rozwiązania?

Program działa, ale `DungeonGame` przechowuje cztery listy:

```csharp
public List<Gold> GoldItems { get; private set; }
public List<Weapon> Weapons { get; private set; }
public List<TreasureChest> Chests { get; private set; }
public List<Enemy> Enemies { get; private set; }
```

`MapRenderer.GetSymbol` przeszukuje każdą listę osobno. Metoda `HandleInteraction` robi to
samo, a następnie sama wie, jak zmienić gracza i element.

Dodanie jednego nowego rodzaju elementu wymaga obecnie:

1. utworzenia klasy,
2. dodania kolejnej listy do `DungeonGame`,
3. utworzenia listy w konstruktorze,
4. dodania obiektu w `CreateSample`,
5. dodania pętli w `HandleInteraction`,
6. dodania pętli w `MapRenderer.GetSymbol`.

Program jest poprawny, ale trudno go rozszerzać. Zadania 1–3 nie zmienią celu gry. Zmienią
strukturę kodu tak, aby nowy element można było dodać bez rozbudowywania wszystkich tych
miejsc.

### Analiza przed zmianami

1. Które pliki należą do warstwy aplikacji, a które do modelu gry?
2. Jakie dane nadal przechowuje tablica `DungeonMap`, a jakie istnieją jako osobne obiekty?
3. Jakie właściwości powtarzają się we wszystkich klasach z katalogu `Elements`?
4. Ile miejsc trzeba obecnie zmienić, aby dodać miksturę?
5. Dlaczego `MapRenderer` nie powinien znać zasad otwierania skrzyni?
6. Który obiekt powinien wiedzieć, co dzieje się po podniesieniu broni?
7. Dlaczego interakcja jest sprawdzana dopiero po poprawnym ruchu?
8. Które dwie metody zawierają najbardziej widoczne powtórzenia?

---

# Część 2. Refaktoryzacja krok po kroku — zadania 1–3

Po każdym zadaniu uruchom `dotnet build` i grę. Refaktoryzacja nie powinna usuwać żadnego
dotychczasowego elementu ani zmieniać jego symbolu.

## Zadanie 1 — wspólny kontrakt elementu mapy

<div class="refactor-context">
<p><strong>Miejsce zmiany:</strong> utwórz katalog <code>Game/Interfaces</code> i plik <code>IMapElement.cs</code>; następnie zmień klasy <code>Gold</code>, <code>Weapon</code>, <code>TreasureChest</code> oraz <code>Enemy</code>.</p>
<p><strong>Problem:</strong> wszystkie klasy mają pozycję i symbol, ale kod nie posiada wspólnego typu, którym można opisać element mapy.</p>
<p><strong>Cel kroku:</strong> nazwać wspólny kontrakt i umożliwić rendererowi pracę z dowolnym elementem bez znajomości jego klasy.</p>
<p><strong>Kontrola:</strong> każdą z czterech klas można przypisać do zmiennej typu <code>IMapElement</code>, a gra nadal wyświetla te same symbole.</p>
</div>

> **Maciej:** Wszystkie klasy już mają `X`, `Y` i `Symbol`. Renderer potrafi je wyświetlić, więc po co dodawać jeszcze interfejs?
>
> **Jan:** Właściwości mają takie same nazwy, ale dla kompilatora klasy nadal nie mają wspólnego typu. Metoda przyjmująca `Gold` nie przyjmie obiektu `Weapon`, nawet jeżeli obie klasy zawierają identyczne właściwości.
>
> **Maciej:** Mogę przecież napisać osobną metodę dla złota, broni, skrzyni i przeciwnika.
>
> **Jan:** Możesz, ale każdy kolejny element mapy będzie wymagał następnej metody. Interfejs nazywa wspólną umowę: każdy `IMapElement` ma pozycję, symbol i informację, czy nadal jest aktywny. Renderer potrzebuje właśnie tej umowy, a nie wiedzy o konkretnej klasie.
>
> **Maciej:** Czy interfejs będzie przechowywał pozycję obiektu?
>
> **Jan:** Nie. Stan nadal należy do konkretnego obiektu. Interfejs jedynie określa, jakie informacje obiekt musi udostępnić. `Gold` i `Enemy` mogą działać zupełnie inaczej, ale oba da się zapytać o `X`, `Y`, `Symbol` i `IsActive`.
>
> **Maciej:** Czyli nie tworzymy wspólnej klasy bazowej?
>
> **Jan:** Nie jest potrzebna. Nie chcemy współdzielić implementacji ani budować hierarchii. Potrzebujemy tylko wspólnego kontraktu, dlatego interfejs jest tutaj wystarczający.

<p class="refactor-label refactor-before">Kod ze startera — podobne właściwości nie mają wspólnego typu</p>

```csharp
public class Gold
{
    public int X { get; private set; }
    public int Y { get; private set; }
    public char Symbol { get; private set; }
    public bool Collected { get; private set; }
}
```

Utwórz interfejs:

```csharp
public interface IMapElement
{
    int X { get; }
    int Y { get; }
    char Symbol { get; }
    bool IsActive { get; }
}
```

`IsActive` mówi rendererowi, czy obiekt nadal powinien znajdować się na mapie. Zebrane złoto,
otwarta skrzynia i pokonany przeciwnik przestają być aktywne.

<p class="refactor-label refactor-after">Kod po zmianie — klasa deklaruje realizowany kontrakt</p>

```csharp
public class Gold : IMapElement
{
    public int X { get; private set; }
    public int Y { get; private set; }
    public char Symbol { get; private set; }
    public bool IsActive { get; private set; }
}
```

Nie twórz klasy bazowej. Każda zwykła klasa samodzielnie implementuje `IMapElement`.

### Szybki eksperyment

Po zaimplementowaniu interfejsu zmień na chwilę symbol złota z `$` na `*`. Uruchom grę i
sprawdź, czy renderer nadal potrafi wyświetlić złoto bez zmiany typu przyjmowanego obiektu.
Wyjaśnij, dlaczego modyfikacja jednej właściwości wystarczyła. Następnie przywróć symbol `$`.

### Kryteria ukończenia

- [ ] Istnieje interfejs `IMapElement`.
- [ ] Interfejs zawiera pozycję, symbol i informację o aktywności.
- [ ] Wszystkie cztery klasy implementują interfejs.
- [ ] Zebranie lub otwarcie elementu ustawia `IsActive` na `false`.
- [ ] Projekt buduje się i zachowuje dotychczasowe działanie.

## Zadanie 2 — jedna kolekcja i jeden sposób renderowania

<div class="refactor-context">
<p><strong>Miejsce zmiany:</strong> właściwości i konstruktor klasy <code>DungeonGame</code>, metoda <code>CreateSample</code> oraz <code>MapRenderer.GetSymbol</code>.</p>
<p><strong>Problem:</strong> osobna lista dla każdego typu powoduje powtarzanie pętli. Każdy nowy element wymaga zmiany modelu gry i renderera.</p>
<p><strong>Cel kroku:</strong> zastąpić cztery listy jedną kolekcją <code>List&lt;IMapElement&gt;</code> i wyszukiwać symbol jedną pętlą.</p>
<p><strong>Kontrola:</strong> <code>DungeonGame</code> nie zawiera już właściwości <code>GoldItems</code>, <code>Weapons</code>, <code>Chests</code> ani <code>Enemies</code>.</p>
</div>

> **Maciej:** Mamy już `IMapElement`, ale osobne listy nadal działają. Czy ich łączenie naprawdę coś zmieni?
>
> **Jan:** Spójrz na `GetSymbol`. Najpierw przeszukuje złoto, potem broń, następnie skrzynie i przeciwników. Gdy dodasz miksturę, klucz oraz drugi rodzaj przeciwnika, dopiszesz kolejne listy i kolejne niemal identyczne pętle.
>
> **Maciej:** Osobne listy mają jednak dokładne typy. Z listy złota zawsze dostanę `Gold`.
>
> **Jan:** To przydatne, jeśli w danym miejscu potrzebujesz wyłącznie złota. Renderer nie potrzebuje jednak właściwości charakterystycznych dla `Gold`. Pyta tylko, gdzie znajduje się element i jak go narysować. Dla niego dokładny typ jest zbędny.
>
> **Maciej:** Dlatego lista może mieć typ `List<IMapElement>`?
>
> **Jan:** Tak. Każdy dodany obiekt obiecuje realizować ten sam kontrakt. Jedna pętla może więc obsłużyć złoto, broń, skrzynię, przeciwnika i przyszłe elementy.
>
> **Maciej:** A co się stanie, kiedy dodam nową klasę `HealthPotion`?
>
> **Jan:** Jeśli zaimplementuje `IMapElement` i dodasz jej obiekt do `Elements`, renderer od razu pokaże jej symbol. Nie musisz dopisywać nowej kolekcji ani zmieniać sposobu przeszukiwania mapy.

<p class="refactor-label refactor-before">Kod ze startera — osobne kolekcje</p>

```csharp
public List<Gold> GoldItems { get; private set; }
public List<Weapon> Weapons { get; private set; }
public List<TreasureChest> Chests { get; private set; }
public List<Enemy> Enemies { get; private set; }
```

<p class="refactor-label refactor-after">Kod po zmianie — jedna kolekcja</p>

```csharp
public List<IMapElement> Elements { get; private set; }

Elements = new List<IMapElement>();
Elements.Add(new Gold(3, 2, 8));
Elements.Add(new Weapon(6, 2, 3));
Elements.Add(new TreasureChest(8, 4, 15));
Elements.Add(new Enemy(3, 5, 10, 3));
```

Dodaj do `DungeonGame` metodę wyszukującą aktywny element na podanej pozycji. Nie używaj
LINQ ani parametrów `out`:

```csharp
public IMapElement GetElementAt(int x, int y)
{
    for (int i = 0; i < Elements.Count; i++)
    {
        IMapElement element = Elements[i];
        if (element.IsActive && element.X == x && element.Y == y)
        {
            return element;
        }
    }

    return null;
}
```

Renderer pobiera element i wyświetla `element.Symbol`. Nie sprawdza jego konkretnej klasy.

### Szybki eksperyment

Dodaj w `CreateSample` drugi obiekt `Gold` na innym wolnym polu, ale nie zmieniaj
`MapRenderer`. Uruchom grę i sprawdź, czy oba obiekty są widoczne oraz czy oba można zebrać.
Wskaż pętlę, która obsłużyła dodatkowy obiekt bez nowego warunku.

### Kryteria ukończenia

- [ ] Gra przechowuje jedną listę `List<IMapElement>`.
- [ ] Wszystkie elementy są dodawane do wspólnej listy.
- [ ] Jedna pętla wystarcza do znalezienia elementu na polu.
- [ ] Renderer korzysta wyłącznie z `IMapElement.Symbol`.
- [ ] Dodanie nowej klasy implementującej interfejs nie wymaga zmiany renderera.

## Zadanie 3 — element sam obsługuje interakcję

<div class="refactor-context">
<p><strong>Miejsce zmiany:</strong> nowy plik <code>IInteractable.cs</code>, klasy elementów oraz metoda <code>DungeonGame.HandleInteraction</code>.</p>
<p><strong>Problem:</strong> <code>DungeonGame</code> rozpoznaje konkretne klasy i zna wszystkie szczegóły podnoszenia przedmiotów. Każdy nowy typ wydłuża metodę.</p>
<p><strong>Cel kroku:</strong> przenieść skutek interakcji do obiektu, którego ona dotyczy, i wywoływać go przez wspólny interfejs.</p>
<p><strong>Kontrola:</strong> metoda gry nie zawiera osobnych bloków dla <code>Gold</code>, <code>Weapon</code> ani <code>TreasureChest</code>.</p>
</div>

> **Maciej:** Wspólna lista uprościła renderer, ale przy interakcji nadal musimy sprawdzić, czy element jest złotem, bronią albo skrzynią. Przecież każdy z nich robi coś innego.
>
> **Jan:** Właśnie dlatego nie powinniśmy wykonywać wszystkich tych działań w `DungeonGame`. Gra może wiedzieć, że nastąpiła interakcja, ale to złoto najlepiej wie, jak je podnieść, a skrzynia — jak ją otworzyć.
>
> **Maciej:** Czy obiekt nie stanie się przez to zbyt samodzielny? `Gold` zacznie zmieniać gracza.
>
> **Jan:** To jest jego zachowanie w świecie gry. Metoda otrzymuje gracza, z którym element wchodzi w interakcję. Nie przejmuje całej rozgrywki — wykonuje tylko własną, małą odpowiedzialność i zwraca komunikat opisujący wynik.
>
> **Maciej:** A jeśli dodamy miksturę? Czy `DungeonGame` musi poznać jej klasę?
>
> **Jan:** Nie. Gra sprawdzi jedynie, czy znaleziony element implementuje `IInteractable`, a następnie wywoła `Interact(Player)`. Mikstura sama zdecyduje, że leczy, klucz sam zwiększy liczbę kluczy, a broń zwiększy atak.
>
> **Maciej:** Czyli instrukcje `if` nie znikają całkowicie, ale nie sprawdzamy już każdego konkretnego typu?
>
> **Jan:** Dokładnie. Zostaje jedno ogólne pytanie o możliwość interakcji. Dzięki temu dodanie kolejnego elementu nie wydłuża metody w `DungeonGame`.

Utwórz interfejs:

```csharp
public interface IInteractable
{
    string Interact(Player player);
}
```

Zwrócony tekst jest komunikatem wyświetlanym pod mapą. Przykładowa implementacja:

```csharp
public string Interact(Player player)
{
    player.AddGold(Amount);
    IsActive = false;
    return "Podnosisz " + Amount + " sztuk złota.";
}
```

Kod gry pracuje ze wspólnym kontraktem:

```csharp
IInteractable interactable = element as IInteractable;

if (interactable != null)
{
    LastMessage = interactable.Interact(Player);
}
```

### Szybki eksperyment

Zmień na chwilę metodę `Weapon.Interact`, aby broń zwiększała atak o dodatkowe `10` punktów
i zwracała komunikat „To wyjątkowo silna broń”. Uruchom grę, podnieś broń i sprawdź status
gracza. Upewnij się, że nie zmieniałeś `DungeonGame` ani `MapRenderer`, a następnie przywróć
wartość wynikającą z `AttackBonus`.

### Kryteria ukończenia

- [ ] Istnieje interfejs `IInteractable`.
- [ ] Złoto, broń, skrzynia i przeciwnik implementują interfejs.
- [ ] Każdy element sam zmienia swój stan i stan gracza.
- [ ] `DungeonGame` wywołuje interakcję przez wspólny interfejs.
- [ ] Kod gry nie rozpoznaje kolejno wszystkich konkretnych klas.

### Sprawdzenie refaktoryzacji

- [ ] Projekt buduje się po każdym zadaniu.
- [ ] Wszystkie cztery elementy nadal są widoczne na mapie.
- [ ] Ich symbole nie zmieniły się.
- [ ] Każdy element reaguje po wejściu gracza na jego pole.
- [ ] Nie zastosowano dziedziczenia klas ani LINQ.

---

# Część 3. Zadania obowiązkowe do samodzielnego wykonania na laboratorium

## Zadanie 4 — losowa zawartość skrzyni

Zmień `TreasureChest`, aby nie przechowywała gotowej liczby sztuk złota. Konstruktor powinien
otrzymać minimalną i maksymalną nagrodę, a metoda `Interact` losować zawartość podczas
otwierania. Dla przedziału 10–30 każda z tych wartości ma być możliwa.

### Szybki eksperyment

Ustaw tymczasowo minimalną i maksymalną nagrodę na `20`. Otwórz skrzynię kilka razy po
ponownym uruchomieniu gry i sprawdź, czy zawsze otrzymujesz 20 sztuk złota. Następnie
przywróć przedział 10–30 i porównaj wyniki z kilku uruchomień.

### Kryteria ukończenia

- [ ] Skrzynia korzysta z `Random.Shared` wewnątrz metody `Interact`.
- [ ] Górna granica może zostać wylosowana.
- [ ] Skrzynię można otworzyć tylko raz.
- [ ] Po otwarciu skrzynia znika z mapy.
- [ ] Komunikat podaje rzeczywistą liczbę znalezionych sztuk złota.

## Zadanie 5 — walka przez interfejsy

Utwórz interfejsy `IAttacker` i `IDamageable`. Gracz oraz przeciwnik mają implementować oba
kontrakty. Atak zwraca losową liczbę obrażeń, a `TakeDamage` zmniejsza zdrowie bez zejścia
poniżej zera. Walka trwa do pokonania jednej ze stron. Żywy przeciwnik wykonuje kontratak.
Po zwycięstwie gracz otrzymuje losową ilość złota.

```csharp
public interface IAttacker
{
    int Attack();
}

public interface IDamageable
{
    int Health { get; }
    bool IsAlive { get; }
    void TakeDamage(int damage);
}
```

### Szybki eksperyment

Zmień na chwilę atak przeciwnika tak, aby `Attack()` zawsze zwracało `1`. Rozegraj walkę i
zanotuj, ile zdrowia stracił gracz. Następnie przywróć losowanie obrażeń, powtórz walkę kilka
razy i porównaj rezultaty. Sprawdź również, czy pokonany przeciwnik znika z mapy.

### Kryteria ukończenia

- [ ] `Player` i `Enemy` implementują interfejsy walki.
- [ ] Obrażenia zawierają losowy składnik.
- [ ] Przeciwnik kontratakuje tylko wtedy, gdy nadal żyje.
- [ ] Pokonany przeciwnik przestaje blokować i znika z mapy.
- [ ] Nagroda w złocie jest losowana po zwycięstwie.
- [ ] Spadek zdrowia gracza do zera kończy grę porażką.

---

# Część 4. Zadania do ewentualnego dokończenia w domu

## Zadanie 6 — mikstura leczenia

Dodaj klasę `HealthPotion`, która implementuje `IMapElement` i `IInteractable`. Mikstura
przywraca od 5 do 12 punktów zdrowia. Zdrowie nie może przekroczyć `MaximumHealth`.

### Szybki eksperyment

Ustaw tymczasowo początkowe zdrowie gracza na wartość o 3 mniejszą od `MaximumHealth`, a
następnie podnieś miksturę. Sprawdź, czy wylosowanie większego leczenia nie przekroczy
maksimum. Powtórz próbę z dużo niższym zdrowiem i porównaj komunikaty.

### Kryteria ukończenia

- [ ] Mikstura ma własny symbol i jest widoczna na mapie.
- [ ] Ilość leczenia jest losowa.
- [ ] Zdrowie nie przekracza maksimum.
- [ ] Wykorzystana mikstura znika z mapy.

## Zadanie 7 — goblin i szkielet bez dziedziczenia klas

Zastąp ogólnego przeciwnika klasami `Goblin` i `Skeleton`. Obie klasy implementują te same
interfejsy, ale różnią się symbolem, zdrowiem, obrażeniami i zakresem nagrody. Nie twórz klasy
bazowej `Enemy`.

### Szybki eksperyment

Ustaw tymczasowo zdrowie szkieleta na `1`, a następnie rozpocznij z nim walkę. Sprawdź, czy
zostanie pokonany po pierwszym ciosie i nie wykona kontrataku. Przywróć właściwe zdrowie,
uruchom grę ponownie i porównaj przebieg walki z goblinem.

### Kryteria ukończenia

- [ ] Istnieją dwa niezależne typy przeciwników.
- [ ] Nie korzystają z dziedziczenia klas.
- [ ] Oba są obsługiwane przez te same interfejsy.
- [ ] Szkielet jest wytrzymalszy lub silniejszy od goblina.
- [ ] Renderer nie zawiera specjalnego kodu dla żadnego z nich.

## Zadanie 8 — element blokujący ruch

Dodaj `IBlockingElement` z właściwością `IsBlocking`. Żywy przeciwnik blokuje pole. Gracz
najpierw walczy, a wchodzi na pole dopiero po zwycięstwie. Zebrane przedmioty nie blokują.

### Szybki eksperyment

Zmień na chwilę `IsBlocking` goblina tak, aby zwracało `false`. Podejdź do niego i obserwuj,
czy gracz najpierw wchodzi na jego pole, czy walczy przed wykonaniem ruchu. Przywróć
`IsBlocking` zależne od `IsAlive` i porównaj kolejność zdarzeń.

### Kryteria ukończenia

- [ ] Gra sprawdza blokowanie przez interfejs.
- [ ] Żywy przeciwnik nie pozwala przejść bez walki.
- [ ] Pokonany przeciwnik przestaje blokować.
- [ ] Kod ruchu nie sprawdza klas `Goblin` ani `Skeleton`.

## Zadanie 9 — klucz i zamknięta skrzynia

Dodaj `Key` oraz `LockedChest`. Klucz zwiększa licznik kluczy gracza. Zamknięta skrzynia
implementuje `IBlockingElement`. Bez klucza pozostaje aktywna i blokuje ruch. Po użyciu klucz
znika z ekwipunku, skrzynia przyznaje losową nagrodę i przestaje blokować.

### Szybki eksperyment

Ustaw tymczasowo początkową liczbę kluczy gracza na `1`. Otwórz zamkniętą skrzynię bez
podnoszenia klucza z mapy i sprawdź stan ekwipunku. Następnie przywróć `0` i potwierdź, że ta
sama próba kończy się komunikatem o braku klucza.

### Kryteria ukończenia

- [ ] Klucz można podnieść tylko raz.
- [ ] Próba bez klucza wyświetla komunikat i nie otwiera skrzyni.
- [ ] Otwarcie zużywa dokładnie jeden klucz.
- [ ] Nagroda jest losowana.
- [ ] Otwarta skrzynia znika i nie przyznaje nagrody ponownie.

## Zadanie 10 — losowe rozmieszczenie elementów

Przy tworzeniu rozgrywki umieść elementy na losowych wolnych polach. Metoda wyszukująca
pozycję może zwracać prosty obiekt `Position` z właściwościami `X` i `Y`. Nie używaj `out`.

### Szybki eksperyment

Uruchom grę trzy razy i zapisz pozycje broni oraz obu przeciwników. Sprawdź, czy układ się
zmienia i czy żaden obiekt nie pojawia się na ścianie, wyjściu albo pozycji startowej gracza.
Następnie dodaj jeszcze jeden losowo rozmieszczany obiekt i potwierdź, że nie nakłada się na
pozostałe.

### Kryteria ukończenia

- [ ] Element nie pojawia się na ścianie.
- [ ] Element nie pojawia się na pozycji startowej gracza ani na wyjściu.
- [ ] Dwa aktywne elementy nie zajmują tego samego pola.
- [ ] Rozmieszczenie zmienia się między uruchomieniami.
- [ ] Kod korzysta ze zwykłej pętli oraz `Random.Shared`.

---

## Pytania kontrolne

1. Czym interfejs różni się od klasy?
2. Dlaczego `List<IMapElement>` może przechowywać różne klasy?
3. Co zyskuje renderer dzięki właściwości `Symbol` w interfejsie?
4. Dlaczego logika podnoszenia złota należy do `Gold`, a nie do renderera?
5. Jak działa górna granica w `Random.Next`?
6. Dlaczego `IDamageable` i `IAttacker` są osobnymi interfejsami?
7. W jaki sposób `IBlockingElement` pozwala uniknąć sprawdzania konkretnych klas?
8. Dlaczego zwracamy obiekt `Position`, zamiast korzystać z dwóch parametrów `out`?

## Co oddać

- solucję `DungeonRider` po wykonaniu zadań 1–5,
- interfejsy `IMapElement`, `IInteractable`, `IAttacker` i `IDamageable`,
- działające renderowanie wspólnej listy elementów,
- losową skrzynię i działającą walkę,
- krótką odpowiedź: „Która zależność zniknęła po wprowadzeniu `IInteractable`?”.

Zadania 6–10 są rozszerzeniem do dokończenia w domu. Wersja końcowa dla prowadzącego
znajduje się w `examples/11-dungeon-rider-solution`.

## Podsumowanie

Zaczęliśmy od działającego kodu, w którym każdy typ elementu wymagał osobnej listy, pętli i
warunku. Interfejs `IMapElement` pozwolił wspólnie przechowywać i renderować różne obiekty,
a `IInteractable` przeniósł zachowanie do właściwych klas. Kolejne małe interfejsy opisały
walkę oraz blokowanie ruchu bez tworzenia hierarchii dziedziczenia.
