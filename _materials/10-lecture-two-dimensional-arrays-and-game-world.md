---
layout: material
title: "Dziedziczenie w C# — this, base i protected"
kind: lecture
week: 10
summary: "Klasy bazowe i pochodne, konstruktory, this, odpowiednik super w C#, protected oraz refaktoryzacja DungeonRider."
published: true
content_ready: true
slide_mode: true
---

## Cel wykładu

W rozwiązaniu DungeonRider `Gold`, `Weapon`, `Key` i `HealthPotion` mają pozycję,
symbol oraz informację o aktywności. `Goblin` i `Skeleton` powtarzają kod zdrowia,
ataku i całej walki. Program działa, ale każdą poprawkę trzeba wykonać w kilku klasach.

Na tym wykładzie przeniesiemy **wspólny stan i wspólną implementację** do klas bazowych,
nie rezygnując z ról opisanych przez interfejsy.

Po wykładzie potrafisz:

- zapisać relację dziedziczenia za pomocą `:`,
- odróżnić klasę bazową od pochodnej,
- użyć `this` do wskazania bieżącego obiektu,
- użyć `base` — odpowiednika `super` znanego z Javy,
- wywołać konstruktor i metodę klasy bazowej,
- świadomie użyć `protected`,
- nadpisać metodę przez `virtual`/`override` lub `abstract`/`override`,
- rozpoznać, kiedy lepszy jest interfejs albo kompozycja.

> **Ważne:** w języku C# nie ma słowa kluczowego `super`. Jego rolę pełni `base`.
> Słowo `this` istnieje zarówno w C#, jak i w Javie.

---

## 1. Problem: podobne klasy powtarzają kod

Fragment klasy `Gold` ze startera:

```csharp
public class Gold : IMapElement, IInteractable
{
    public int X { get; private set; }
    public int Y { get; private set; }
    public char Symbol { get; private set; }
    public bool IsActive { get; private set; }

    public Gold(int x, int y, int minimumAmount, int maximumAmount)
    {
        X = x;
        Y = y;
        Symbol = '$';
        IsActive = true;
    }
}
```

`Weapon`, `Key`, `HealthPotion` i skrzynie mają niemal identyczny początek. Tutaj
wszystkie obiekty są rzeczywiście **elementami mapy** i mają te same reguły dotyczące
pozycji oraz aktywności.

```mermaid
flowchart TD
    M[MapElement<br/>pozycja, symbol, aktywność]
    M --> G[Gold]
    M --> W[Weapon]
    M --> K[Key]
    M --> P[HealthPotion]
    M --> E[Enemy]
    E --> GB[Goblin]
    E --> S[Skeleton]
```

Dziedziczenie opisuje relację **„jest rodzajem”**: `Gold` jest elementem mapy,
`Goblin` jest przeciwnikiem, a `Enemy` jest elementem mapy. Jeżeli zdanie „A jest
rodzajem B” brzmi sztucznie, dziedziczenie prawdopodobnie nie jest właściwym narzędziem.

### Rozmowa Maćka i Jana

> **Maciek:** `Player` ma współrzędne, a `MapElement` też. Niech `Player` dziedziczy po `MapElement`.
>
> **Jan:** Czy gracz jest elementem mapy w naszym modelu? Gra przechowuje go osobno i renderuje według innych reguł.
>
> **Maciek:** Ale usunę dwa powtórzone pola.
>
> **Jan:** Podobny fragment kodu to sygnał do analizy, nie automatyczny nakaz dziedziczenia. Relacja modelu jest ważniejsza niż oszczędność dwóch linii.

---

## 2. Klasa bazowa i klasa pochodna

W C# po dwukropku podajemy klasę bazową:

```csharp
public class Gold : MapElement
{
}
```

`MapElement` to **klasa bazowa**, a `Gold` to **klasa pochodna**. Klasa może bezpośrednio
dziedziczyć tylko po jednej klasie, ale może implementować wiele interfejsów:

```csharp
public class LockedChest : MapElement, IInteractable, IBlockingElement
{
}
```

```mermaid
flowchart LR
    B[MapElement<br/>jedna klasa bazowa] --> D[LockedChest]
    I1[IInteractable] -. kontrakt .-> D
    I2[IBlockingElement] -. kontrakt .-> D
```

Klasa bazowa może udostępnić gotową implementację:

```csharp
public class MapElement : IMapElement
{
    public int X { get; private set; }
    public int Y { get; private set; }
    public char Symbol { get; protected set; }
    public bool IsActive { get; protected set; }
}
```

Obiekt `Gold` otrzymuje te właściwości przez dziedziczenie. Nie deklarujemy ich drugi raz.

---

## 3. `this` — bieżący obiekt

`this` oznacza **obiekt, na którym aktualnie wykonuje się metoda lub konstruktor**.
Najczęściej rozróżnia pole i parametr o tej samej nazwie:

```csharp
private int minimumAmount;

public Gold(int minimumAmount)
{
    this.minimumAmount = minimumAmount;
}
```

```text
this.minimumAmount = minimumAmount;
└── pole obiektu       └── parametr
```

Bez konfliktu nazw `this` jest zwykle opcjonalne:

```csharp
public void Deactivate()
{
    IsActive = false;
    // this.IsActive = false;  // też poprawnie, ale niepotrzebnie dłużej
}
```

`this` można też przekazać jako argument: `game.Register(this)`. Nie można go używać
w metodzie `static`, ponieważ metoda statyczna nie działa na konkretnym obiekcie.

### Łańcuch konstruktorów przez `this(...)`

```csharp
public Player(string name)
    : this(name, 2, 2)
{
}

public Player(string name, int x, int y)
{
    Name = name;
    X = x;
    Y = y;
}
```

`this(...)` wybiera konstruktor **tej samej klasy**. `base(...)` wybiera konstruktor
**klasy bazowej**.

---

## 4. `base` — odpowiednik `super` w C#

| Zamiar | Java | C# |
|---|---|---|
| konstruktor klasy bazowej | `super(x)` | `base(x)` |
| metoda klasy bazowej | `super.Method()` | `base.Method()` |
| bieżący obiekt | `this` | `this` |

Konstruktor klasy bazowej przygotowuje odziedziczoną część obiektu:

```csharp
public abstract class MapElement
{
    public int X { get; private set; }
    public int Y { get; private set; }
    public char Symbol { get; protected set; }

    protected MapElement(int x, int y, char symbol)
    {
        X = x;
        Y = y;
        Symbol = symbol;
    }
}

public class Gold : MapElement
{
    public Gold(int x, int y)
        : base(x, y, '$')
    {
    }
}
```

Podczas `new Gold(4, 2)` kolejność jest następująca:

```mermaid
sequenceDiagram
    participant C as Kod wywołujący
    participant G as Gold
    participant M as MapElement
    C->>G: new Gold(4, 2)
    G->>M: base(4, 2, '$')
    M-->>G: wspólna część gotowa
    G-->>C: obiekt Gold gotowy
```

Konstruktor nie jest dziedziczony. Jeżeli baza nie ma konstruktora bezparametrowego,
pominięcie `base(...)` spowoduje błąd kompilacji.

### Wywołanie metody bazowej

```csharp
public override string Open(Player player)
{
    string message = base.Open(player);
    player.Heal(5);
    return message + " Magiczna energia przywraca 5 HP.";
}
```

`base.Open(player)` uruchamia konkretnie implementację z klasy bazowej.

---

## 5. `protected` — dostęp dla klasy i potomków

Modyfikator `protected` udostępnia element wewnątrz klasy i klas pochodnych, ale nie
zwykłemu kodowi korzystającemu z obiektu:

```csharp
public abstract class MapElement
{
    public bool IsActive { get; protected set; }

    protected void Deactivate()
    {
        IsActive = false;
    }
}
```

```csharp
public class Key : MapElement
{
    public void Collect()
    {
        Deactivate(); // dostępne w potomku
    }
}
```

Kod zewnętrzny nie może wykonać `key.Deactivate()` ani `key.IsActive = false`.

| Modyfikator | Klasa | Klasa pochodna | Kod zewnętrzny |
|---|:---:|:---:|:---:|
| `private` | ✓ | — | — |
| `protected` | ✓ | ✓ | — |
| `public` | ✓ | ✓ | ✓ |

Preferuj `private`, jeżeli potomek nie potrzebuje dostępu. Często bezpieczniejsza jest
chroniona metoda `Deactivate()` niż chronione pole `isActive`.

---

## 6. `virtual`, `override` i polimorfizm

```csharp
public class Enemy
{
    public virtual int Attack()
    {
        return Random.Shared.Next(1, 5);
    }
}

public class Skeleton : Enemy
{
    public override int Attack()
    {
        return Random.Shared.Next(3, 8);
    }
}
```

`virtual` daje implementację domyślną i pozwala ją zmienić. `override` dostarcza nową
implementację odziedziczonej metody.

```csharp
Enemy enemy = new Skeleton();
int damage = enemy.Attack(); // Skeleton.Attack()
```

Typ zmiennej to `Enemy`, ale rzeczywisty obiekt to `Skeleton`. Zostanie wybrana metoda
obiektu — to polimorfizm.

> Nie używaj `new` do przypadkowego ukrywania metody bazowej. Czytelniejszą intencję
> wyrażają `virtual` i `override`.

---

## 7. Klasa i metoda abstrakcyjna

„Element mapy” i „przeciwnik” są kategoriami, a nie konkretnymi obiektami gry:

```csharp
public abstract class Enemy
{
}

// Enemy enemy = new Enemy(); // błąd
Enemy enemy = new Goblin();   // poprawnie
```

Metoda abstrakcyjna nie ma implementacji i wymusza ją w klasie konkretnej:

```csharp
public abstract class Enemy
{
    protected abstract string Name { get; }
}

public class Goblin : Enemy
{
    protected override string Name { get { return "goblin"; } }
}
```

| Element | Implementacja w bazie? | Potomek musi nadpisać? |
|---|:---:|:---:|
| zwykła metoda | tak | nie może bez `virtual` |
| `virtual` | tak | nie |
| `abstract` | nie | tak w klasie konkretnej |

---

## 8. DungeonRider: `MapElement`

Kod startowy to kopia końcowego rozwiązania 11:

```powershell
dotnet build .\examples\12-dungeon-rider-starter\src\DungeonRider\DungeonRider.slnx
dotnet run --project .\examples\12-dungeon-rider-starter\src\DungeonRider\DungeonRider.App\DungeonRider.App.csproj
```

Dodajemy wspólną bazę:

```csharp
public abstract class MapElement : IMapElement
{
    public int X { get; private set; }
    public int Y { get; private set; }
    public char Symbol { get; protected set; }
    public bool IsActive { get; protected set; }

    protected MapElement(int x, int y, char symbol)
    {
        X = x;
        Y = y;
        Symbol = symbol;
        IsActive = true;
    }

    protected void Deactivate()
    {
        IsActive = false;
    }
}
```

Klasa nadal implementuje `IMapElement`, więc `DungeonGame` może nadal korzystać z
`List<IMapElement>` i nie wymaga zmian.

```csharp
public class LockedChest : MapElement, IInteractable, IBlockingElement
{
    public LockedChest(int x, int y)
        : base(x, y, 'L')
    {
    }
}
```

Dziedziczenie dostarcza implementację, a interfejsy opisują role. Mechanizmy się
uzupełniają, a nie wykluczają.

---

## 9. Przedmioty: metoda szablonowa

Każdy przedmiot wpływa na gracza, tworzy komunikat i znika z mapy. Różni się tylko
konkretny efekt. `Collectible` przechowuje stały przebieg:

```csharp
public abstract class Collectible : MapElement, IInteractable
{
    protected Collectible(int x, int y, char symbol)
        : base(x, y, symbol)
    {
    }

    public string Interact(Player player)
    {
        string message = Collect(player);
        Deactivate();
        return message;
    }

    protected abstract string Collect(Player player);
}
```

Konkretny klucz zawiera tylko własne zachowanie:

```csharp
public class Key : Collectible
{
    public Key(int x, int y) : base(x, y, 'k')
    {
    }

    protected override string Collect(Player player)
    {
        player.AddKey();
        return "Podnosisz klucz.";
    }
}
```

`Interact` jest publiczne, bo wywołuje je gra przez interfejs. `Collect` jest
`protected`, ponieważ jest punktem rozszerzenia tylko dla potomków.

---

## 10. Przeciwnicy: wspólna walka

`Goblin` i `Skeleton` różnią się liczbami, symbolem oraz nazwą, lecz algorytm walki jest
identyczny. `Enemy` przechowuje zdrowie, zakres obrażeń i nagrody, `Attack()`,
`TakeDamage()` oraz cały przebieg `Interact(Player player)`.

Klasy pochodne przekazują konfigurację do bazy:

```csharp
public class Goblin : Enemy
{
    protected override string Name { get { return "goblin"; } }

    public Goblin(int x, int y)
        : base(x, y, 'G', 16, 2, 5, 4, 10)
    {
    }
}

public class Skeleton : Enemy
{
    protected override string Name { get { return "szkielet"; } }

    public Skeleton(int x, int y)
        : base(x, y, 'S', 22, 3, 7, 8, 16)
    {
    }
}
```

Pełna implementacja znajduje się w `examples/12-dungeon-rider-solution`.

### Bilans refaktoryzacji

Zyskujemy jedno miejsce dla algorytmu walki, krótkie klasy konkretne i jednego
właściciela wspólnych właściwości. Kosztem jest zależność potomków od bazy; dlatego
unikamy długich hierarchii i baz gromadzących niepowiązane obowiązki.

---

## 11. Dziedziczenie, interfejs czy kompozycja?

| Potrzeba | Najczęstszy wybór |
|---|---|
| wspólny kontrakt niepowiązanych klas | interfejs |
| wspólny stan i implementacja w relacji „jest rodzajem” | dziedziczenie |
| obiekt ma używać wymiennego współpracownika | kompozycja |

```csharp
public class Enemy
{
    private IAttackStrategy attackStrategy;

    public Enemy(IAttackStrategy attackStrategy)
    {
        this.attackStrategy = attackStrategy;
    }
}
```

Wróg **ma strategię ataku**, nie „jest strategią ataku”. Dlatego naturalna jest tu
kompozycja. Nie buduj hierarchii wyłącznie dla ponownego użycia kilku linii.

---

## 12. Najczęstsze błędy

### `super` zamiast `base`

```csharp
// super(x, y);       // Java — błąd w C#
// super.Attack();    // Java — błąd w C#

// C#:
: base(x, y)
base.Attack();
```

### Brak właściwego konstruktora bazowego

```csharp
public Gold(int x, int y)
    : base(x, y, '$')
{
}
```

### Zbyt szeroki `protected`

Nie zmieniaj wszystkich pól z `private` na `protected` „na zapas”. Udostępniaj potomkom
tylko operacje potrzebne do bezpiecznego rozszerzenia klasy.

### Mylenie konstruktorów

- `this(...)` — inny konstruktor tej samej klasy,
- `base(...)` — konstruktor klasy bazowej.

### Dziedziczenie tylko dla podobnych danych

Sam fakt, że dwie klasy mają `Name`, nie tworzy hierarchii. Najpierw sprawdź relację
pojęciową i wspólne reguły.

---

## 13. Ćwiczenie z kodem startowym

Pracuj na kopii `examples/12-dungeon-rider-starter`.

1. Dodaj abstrakcyjną klasę `MapElement` implementującą `IMapElement`.
2. Przenieś do niej `X`, `Y`, `Symbol`, `IsActive` i inicjalizację.
3. Dodaj chronioną metodę `Deactivate()`.
4. Przenieś klasy elementów na wspólną bazę.
5. Dodaj `Collectible` i wspólny przebieg zebrania przedmiotu.
6. Dodaj `Enemy` i przenieś wspólny kod `Goblin` oraz `Skeleton`.
7. Po każdym kroku zbuduj i uruchom grę.

### Kryteria ukończenia

- [ ] gra zachowuje dotychczasową funkcjonalność,
- [ ] właściwości elementu mapy nie powtarzają się w potomkach,
- [ ] każdy potomek wywołuje właściwy konstruktor bazowy,
- [ ] kod zewnętrzny nie może dowolnie dezaktywować elementu,
- [ ] przeciwnicy nie powtarzają algorytmu walki,
- [ ] `DungeonGame` nadal korzysta z interfejsów,
- [ ] starter i rozwiązanie budują się bez błędów.

---

## 14. Pytania kontrolne

1. Co oznacza `class Goblin : Enemy`?
2. Jaka jest różnica między `this` i `base`?
3. Jakiego słowa używamy w C# zamiast javowego `super`?
4. Kiedy wykonuje się konstruktor klasy bazowej?
5. Czym `protected` różni się od `private` i `public`?
6. Po co oznaczamy klasę jako `abstract`?
7. Czym różnią się `virtual` i `abstract`?
8. Dlaczego `DungeonGame` nadal korzysta z `IMapElement`?
9. Dlaczego `Player` nie musi dziedziczyć po `MapElement`?
10. Kiedy zamiast dziedziczenia wybrać kompozycję?

---

## Podsumowanie

Dziedziczenie zbiera wspólny stan i implementację w klasie bazowej, gdy klasy tworzą
prawdziwą relację „jest rodzajem”. `this` wskazuje bieżący obiekt, a `base` część
odziedziczoną; w C# to `base` zastępuje znane z Javy `super`. `protected` tworzy
kontrolowane punkty rozszerzenia dla potomków.

W DungeonRider interfejsy nadal opisują możliwości obiektów, a klasy bazowe usuwają
powtarzalną implementację. Dobry projekt łączy interfejsy, dziedziczenie i kompozycję
zgodnie z rolą każdego mechanizmu.
