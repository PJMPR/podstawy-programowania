---
layout: material
title: "Laboratorium 12 — Arena Bohaterów: interfejsy i podstawy dziedziczenia"
kind: lab
week: 12
summary: "Ćwiczymy interfejsy i wprowadzamy podstawy dziedziczenia w małej konsolowej grze bitewnej."
published: true
content_ready: true
---

<aside class="material-callout callout-note">
<strong>Nowy projekt</strong>
<p>Nie rozwijamy tutaj DungeonRider. Zaczynamy od niezależnego projektu <strong>Arena Bohaterów</strong>.</p>
</aside>

## Cel laboratorium

Na arenie bohater walczy z kilkoma przeciwnikami. Każda postać ma nazwę i zdrowie, ale może
atakować oraz reagować na obrażenia na własny sposób. Powtarzający się stan przeniesiemy do
klasy bazowej, a możliwości obiektów nadal będziemy opisywać interfejsami.

```text
powtarzające się klasy → klasa bazowa → klasy pochodne → interfejsy → wspólna pętla walki
```

Po laboratorium potrafisz:

- utworzyć prostą klasę bazową i klasy pochodne,
- wywołać konstruktor bazowy przez `base(...)`,
- korzystać z `protected`, `virtual` i `override`,
- odróżnić dziedziczenie implementacji od implementowania interfejsu,
- obsłużyć różne obiekty przez wspólny typ.

---

# Wprowadzenie — interfejs i klasa bazowa

## Interfejs opisuje możliwość

Interfejs odpowiada na pytanie: **co obiekt potrafi zrobić?**

```csharp
public interface IAttacker
{
    int Attack();
}
```

Różne, nawet niepowiązane klasy mogą implementować `IAttacker`. Kod walki nie musi znać ich
szczegółów.

## Klasa bazowa współdzieli stan i kod

Dziedziczenie odpowiada na pytanie: **czym jest obiekt?** Bohater i przeciwnik są rodzajami
postaci, więc mogą odziedziczyć nazwę, zdrowie i obsługę obrażeń.

```csharp
public class GameCharacter
{
    public string Name { get; }
    public int Health { get; protected set; }

    public GameCharacter(string name, int health)
    {
        Name = name;
        Health = health;
    }
}
```

`protected set` pozwala zmieniać zdrowie w klasie bazowej i klasach pochodnych, ale nie z
`Program.cs`.

## `base`, `virtual`, `override` i `new`

```csharp
public class Hero : GameCharacter
{
    public Hero(string name, int health) : base(name, health) { }

    public override int Attack()
    {
        return 6;
    }
}
```

`base(name, health)` uruchamia konstruktor klasy bazowej. Konstruktorów nie dziedziczymy.
Metodę można przesłonić przez `override` tylko wtedy, gdy w klasie bazowej jest oznaczona
jako `virtual`.

### Metoda bez dodatkowego słowa

Zwykła metoda bez `virtual` ma jedną implementację przygotowaną przez klasę bazową. Klasa
pochodna ją dziedziczy i może z niej korzystać, ale nie może jej przesłonić przez `override`.

```csharp
public class GameCharacter
{
    public void ShowName()
    {
        Console.WriteLine("Postać");
    }
}

public class Hero : GameCharacter
{
}
```

`Hero` nie deklaruje `ShowName()`, ale dziedziczy tę metodę. Wywołanie `hero.ShowName()`
uruchomi kod z `GameCharacter`.

Jeżeli klasa pochodna zadeklaruje metodę o tej samej nazwie i parametrach bez `override` oraz
bez `new`, kompilator zgłosi ostrzeżenie. Taka metoda ukrywa metodę bazową, ale zapis nie mówi
tego jasno. Nie stosujemy tego wariantu — wybieramy świadomie `override` albo `new`.

### `virtual` i `override` — zmiana odziedziczonego zachowania

`virtual` zapisujemy przy metodzie w klasie bazowej. Oznacza ono: „klasa pochodna może
przygotować własną wersję tej metody”. `override` zapisujemy przy metodzie w klasie pochodnej.
Oznacza ono: „to jest nowa wersja metody wirtualnej odziedziczonej z klasy bazowej”.

```csharp
public class GameCharacter
{
    public virtual int Attack()
    {
        return 1;
    }
}

public class Hero : GameCharacter
{
    public override int Attack()
    {
        return 6;
    }
}
```

Przy `virtual` i `override` o wykonanej wersji decyduje rzeczywisty obiekt:

```csharp
GameCharacter character = new Hero();
int damage = character.Attack();
```

Zmienna ma typ `GameCharacter`, ale przechowuje obiekt `Hero`, dlatego wynikiem jest `6`.
Takie zachowanie nazywamy polimorfizmem. Dzięki niemu kod walki może pracować na typie
`GameCharacter`, a każda postać może atakować inaczej.

### `new` — świadome ukrycie metody

`new` nie przesłania metody. Informuje jedynie, że metoda klasy pochodnej świadomie ukrywa
metodę o tej samej nazwie z klasy bazowej. O wykonanej wersji decyduje wtedy typ zmiennej,
a nie rzeczywisty typ obiektu.

```csharp
public class GameCharacter
{
    public void ShowType()
    {
        Console.WriteLine("Postać");
    }
}

public class Hero : GameCharacter
{
    public new void ShowType()
    {
        Console.WriteLine("Bohater");
    }
}
```

```csharp
Hero hero = new Hero();
GameCharacter character = hero;

hero.ShowType();
character.ShowType();
```

Pierwsze wywołanie wypisze `Bohater`, a drugie `Postać`. `new` stosujemy rzadko, ponieważ
wynik zależny od typu zmiennej może być zaskakujący. W grze chcemy, aby wykonywał się atak
rzeczywistej postaci, dlatego używamy `virtual` i `override`, a nie `new`.

| Przypadek | Klasa bazowa | Klasa pochodna | Co decyduje o wybranej metodzie? | Wywołanie przez zmienną typu bazowego |
|---|---|---|---|---|
| zwykłe dziedziczenie | metoda bez `virtual` | brak własnej metody | istnieje tylko odziedziczona wersja | wykona metodę klasy bazowej |
| przesłanianie | metoda z `virtual` | metoda z `override` | rzeczywisty typ obiektu | wykona metodę rzeczywistego obiektu |
| świadome ukrywanie | metoda z `virtual` lub bez niego | metoda z `new` | typ zmiennej | wykona metodę klasy bazowej |
| niejawne ukrywanie | metoda z `virtual` lub bez niego | ta sama metoda bez `override` i `new` | typ zmiennej | wykona metodę klasy bazowej, ale kompilator zgłosi ostrzeżenie |

Przykładowo, jeżeli zmienna typu `GameCharacter` przechowuje obiekt `Hero`, to `override`
uruchomi metodę bohatera, natomiast `new` uruchomi metodę `GameCharacter`:

| Kod w `Hero` | `Hero hero = new Hero(); hero.ShowType();` | `GameCharacter character = hero; character.ShowType();` |
|---|---|---|
| `override` | wersja z `Hero` | wersja z `Hero` |
| `new` | wersja z `Hero` | wersja z `GameCharacter` |

Najprostsza reguła dla tego laboratorium: wspólne zachowanie, które nie ma się zmieniać,
pozostaw bez `virtual`. Zachowanie, które różne postacie realizują inaczej, oznacz jako
`virtual` w klasie bazowej i `override` w klasach pochodnych.

| Potrzeba | Klasa bazowa | Interfejs |
|---|---|---|
| wspólna nazwa i zdrowie | tak | nie |
| gotowa implementacja `TakeDamage` | tak | nie |
| kontrakt „potrafi atakować” | może realizować | tak |
| kilka niezależnych możliwości | jedna klasa bazowa | wiele interfejsów |

Nie zastępujemy interfejsów dziedziczeniem. Oba mechanizmy rozwiązują inne problemy.

> **Maciej:** Skoro tworzymy `GameCharacter`, to czy interfejs `IAttacker` nie jest już
> niepotrzebny? Możemy przecież dodać `Attack()` bezpośrednio do klasy bazowej.
>
> **Jan:** Możemy umieścić tam domyślną implementację, ale interfejs nadal nazywa konkretną
> możliwość: „ten obiekt potrafi atakować”. Klasa bazowa służy nam przede wszystkim do
> współdzielenia stanu i kodu postaci. Interfejs mówi kodowi wywołującemu, z jakiej
> możliwości chce skorzystać.
>
> **Maciej:** Czyli dziedziczenie stosujemy zawsze wtedy, gdy dwie klasy mają metodę o tej
> samej nazwie?
>
> **Jan:** Nie. Sama zgodność nazw nie wystarcza. Powinna istnieć sensowna relacja „jest
> rodzajem”. `Hero` jest rodzajem `GameCharacter`, podobnie `Slime`. Mikstura może mieć
> metodę `Use`, ale nie jest postacią, dlatego nie powinna po niej dziedziczyć.
>
> **Maciej:** A gdybym utworzył `HealthPotion : GameCharacter`, tylko po to, żeby łatwiej
> przechowywać wszystko na jednej liście?
>
> **Jan:** Wtedy mikstura dostałaby nazwę, zdrowie, `IsAlive` i atak, chociaż te elementy nie
> mają dla niej sensu. Wspólna lista nie jest wystarczającym powodem do dziedziczenia.
> Przedmioty lepiej opisać osobnym interfejsem, na przykład `IUsable`.
>
> **Maciej:** Dlaczego konstruktor `Hero` wywołuje `base(name, health)`? Czy odziedziczone
> właściwości nie ustawią się automatycznie?
>
> **Jan:** Właściwości są dziedziczone, ale konstruktor nie. Klasa bazowa odpowiada za
> utworzenie swojej części obiektu. `base(name, health)` przekazuje jej dane potrzebne do
> ustawienia nazwy i zdrowia.
>
> **Maciej:** Co się stanie, kiedy wywołam `Attack()` przez zmienną typu `GameCharacter`,
> ale obiekt będzie szkieletem?
>
> **Jan:** Jeżeli metoda bazowa jest `virtual`, a `Skeleton` używa `override`, wykona się
> wersja szkieleta. Dzięki temu `Battle.Fight` nie musi pytać, z jaką klasą walczy.
>
> **Maciej:** Czy każdą metodę klasy bazowej powinniśmy więc oznaczyć jako `virtual`?
>
> **Jan:** Nie. Tylko zachowanie, które klasy pochodne rzeczywiście mają zmieniać. Zbyt wiele
> metod wirtualnych utrudnia przewidzenie działania programu. W tym projekcie zaczynamy od
> `Attack()`, ponieważ różne postacie naprawdę atakują inaczej.

### Krótkie sprawdzenie

1. Dlaczego `Hero` może dziedziczyć po `GameCharacter`?
2. Czy mikstura powinna dziedziczyć po `GameCharacter`?
3. Co robi `base(name, health)`?
4. Czym różnią się `: GameCharacter` i `: IAttacker`?
5. Po co stosujemy `override`?
6. Co się stanie z metodą bez `virtual`, jeżeli klasa pochodna nie deklaruje własnej wersji?
7. Czym ukrycie przez `new` różni się od przesłonięcia przez `override`?

---

# Część 1. Punkt wyjścia — mała działająca walka

## Starter

```powershell
dotnet build .\examples\12-hero-arena-starter\src\HeroArena\HeroArena.slnx
dotnet run --project .\examples\12-hero-arena-starter\src\HeroArena\HeroArena.App\HeroArena.App.csproj
```

Starter zawiera jedną walkę bohatera ze szlamem. Klasy `Hero` i `Slime` są niezależne, ale
powtarzają `Name`, `Health`, `IsAlive` i `TakeDamage`. Kod działa — zmieniamy jego budowę,
a nie zasady gry.

### Diagram klas projektu startowego

Na diagramie linia przerywana z pustym trójkątem oznacza implementowanie interfejsu.
Powtórzone właściwości i metody są widoczne jednocześnie w `Hero` i `Slime`.

```mermaid
classDiagram
    direction LR

    class IAttacker {
        <<interface>>
        +Attack() int
    }

    class IDamageable {
        <<interface>>
        +TakeDamage(int amount) void
    }

    class Hero {
        +Name string
        +Health int
        +AttackPower int
        +IsAlive bool
        +Attack() int
        +TakeDamage(int amount) void
    }

    class Slime {
        +Name string
        +Health int
        +AttackPower int
        +IsAlive bool
        +Attack() int
        +TakeDamage(int amount) void
    }

    Hero ..|> IAttacker : implementuje
    Hero ..|> IDamageable : implementuje
    Slime ..|> IAttacker : implementuje
    Slime ..|> IDamageable : implementuje
```

```text
12-hero-arena-starter/src/HeroArena/
├── HeroArena.slnx
├── HeroArena.App/
│   ├── HeroArena.App.csproj
│   └── Program.cs
└── HeroArena.Core/
    ├── HeroArena.Core.csproj
    └── Game/
        ├── Battle.cs
        ├── Hero.cs
        ├── Slime.cs
        └── Interfaces/
            ├── IAttacker.cs
            └── IDamageable.cs
```

Czytaj pliki w kolejności: `Program.cs`, `Battle.cs`, interfejsy, `Hero`, `Slime`.

### Projekty, foldery i przestrzenie nazw

Solucja rozdziela uruchamianie programu od logiki gry:

| Projekt lub folder | Przestrzeń nazw | Zawartość |
|---|---|---|
| `HeroArena.App` | `HeroArena.App` | `Program.cs`, czyli punkt wejścia aplikacji |
| `HeroArena.Core/Game` | `HeroArena.Core.Game` | postacie i przebieg walki |
| `HeroArena.Core/Game/Interfaces` | `HeroArena.Core.Game.Interfaces` | interfejsy opisujące możliwości obiektów |
| `HeroArena.Core/Game/Items` | `HeroArena.Core.Game.Items` | przedmioty, na przykład mikstura |

W kolejnych zadaniach twórz pliki w podanych folderach i dodawaj odpowiadające im przestrzenie
nazw. Projekt `HeroArena.App` ma referencję do `HeroArena.Core`, dlatego może korzystać z klas
gry przez dyrektywy `using`. Projekt `HeroArena.Core` nie powinien odwoływać się do
`HeroArena.App`.

### Analiza przed zmianami

1. Co powtarza się w `Hero` i `Slime`?
2. Dlaczego `Battle` może wywołać `Attack()` przez `IAttacker`?
3. Które dane warto przenieść do klasy bazowej?
4. Która możliwość powinna pozostać interfejsem?
5. Dlaczego szlam jest postacią, ale mikstura nią nie jest?

---

# Część 2. Zadania 1–3 — razem z prowadzącym

Po każdym zadaniu uruchom projekt. Refaktoryzacja nie powinna zmienić zasad walki.

## Zadanie 1 — wspólna klasa `GameCharacter`

<div class="refactor-context">
<p><strong>Miejsce zmiany:</strong> nowy <code>HeroArena.Core/Game/GameCharacter.cs</code> oraz pliki <code>HeroArena.Core/Game/Hero.cs</code> i <code>Slime.cs</code>.</p>
<p><strong>Problem:</strong> obie klasy przechowują i zmieniają ten sam podstawowy stan.</p>
<p><strong>Cel:</strong> przenieść <code>Name</code>, <code>Health</code>, <code>IsAlive</code> i <code>TakeDamage</code> do klasy bazowej.</p>
<p><strong>Kontrola:</strong> nie ma kopii tych elementów, a program nadal działa.</p>
</div>

Utwórz `GameCharacter`, który implementuje `IDamageable`. W tym kroku klasa bazowa nie ma
jeszcze własnego konstruktora. Istniejące konstruktory klas pochodnych nadal przypisują
`Name` i `Health`, dlatego po wykonaniu zadania program cały czas się kompiluje.

### Kod do analizy, zmiany lub usunięcia

W plikach `Hero.cs` i `Slime.cs` znajdź powtarzające się elementy:

<p class="refactor-label refactor-before">Kod ze startera — ten sam stan w dwóch klasach</p>

```csharp
public string Name { get; }
public int Health { get; private set; }
public bool IsAlive
{
    get
    {
        return Health > 0;
    }
}

public void TakeDamage(int amount)
{
    if (amount < 0)
        return;

    Health -= amount;
    if (Health < 0)
        Health = 0;
}
```

Usuń ten fragment z obu klas. Nie usuwaj konstruktorów ani `AttackPower`. Następnie zmień
nagłówki klas tak, aby dziedziczyły po `GameCharacter`:

```csharp
public class Hero : GameCharacter, IAttacker
public class Slime : GameCharacter, IAttacker
```

### Kod do wklejenia

Utwórz plik `HeroArena.Core/Game/GameCharacter.cs`. Klasa korzysta z interfejsu znajdującego
się w sąsiedniej przestrzeni nazw, dlatego dodaj odpowiedni `using`:

<p class="refactor-label refactor-after">Nowa klasa bazowa — wspólny stan i obsługa obrażeń</p>

```csharp
using HeroArena.Core.Game.Interfaces;

namespace HeroArena.Core.Game;

public class GameCharacter : IDamageable
{
    public string Name { get; protected set; } = "";
    public int Health { get; protected set; }
    public bool IsAlive
    {
        get
        {
            return Health > 0;
        }
    }

    public void TakeDamage(int amount)
    {
        if (amount < 0)
            return;

        Health -= amount;
        if (Health < 0)
            Health = 0;
    }
}
```

Setter `protected` jest na razie potrzebny istniejącym konstruktorom `Hero` i `Slime`.
W następnym zadaniu przypisywanie wspólnych danych przeniesiemy do konstruktora bazowego.

### Szybki eksperyment

Ustaw szlamowi `3` zdrowia, a obrażenia bohatera na `5`. Zdrowie ma wynieść `0`, nie `-2`.

### Kryteria ukończenia

- [ ] `GameCharacter` przechowuje nazwę i zdrowie.
- [ ] Implementuje `IDamageable`.
- [ ] `Hero` i `Slime` po niej dziedziczą.
- [ ] Powtórzony kod został usunięty.

## Zadanie 2 — konstruktory i `base`

<div class="refactor-context">
<p><strong>Problem:</strong> klasa bazowa wymaga nazwy i zdrowia, lecz konstruktory nie są dziedziczone.</p>
<p><strong>Cel:</strong> przekazać wspólne dane do konstruktora bazowego.</p>
</div>

Dodaj konstruktor do `GameCharacter`, a następnie przekaż mu wspólne dane z konstruktorów
klas pochodnych. Po tej zmianie `Name` nie potrzebuje już `protected set`.

### Kod do analizy, zmiany lub usunięcia

W `Hero.cs` i `Slime.cs` konstruktory nadal bezpośrednio przypisują odziedziczone
właściwości:

<p class="refactor-label refactor-before">Kod po zadaniu 1 — przypisania do przeniesienia</p>

```csharp
public Hero(string name, int health, int attackPower)
{
    Name = name;
    Health = health;
    AttackPower = attackPower;
}
```

Usuń z konstruktorów klas pochodnych instrukcje `Name = name` oraz `Health = health`.
Nie usuwaj przypisania `AttackPower`, ponieważ jest to własny stan danej klasy.

### Kod do wklejenia

W `GameCharacter.cs` zmień właściwość `Name` i dodaj konstruktor:

<p class="refactor-label refactor-after">Klasa bazowa przejmuje tworzenie wspólnej części obiektu</p>

```csharp
public string Name { get; }
public int Health { get; protected set; }

public GameCharacter(string name, int health)
{
    Name = name;
    Health = health;
}
```

Następnie zmień konstruktory klas pochodnych. Dla `Hero`:

```csharp
public Hero(string name, int health, int attackPower) : base(name, health)
{
    AttackPower = attackPower;
}
```

Analogicznie popraw `Slime`: dopisz `: base(name, health)` i pozostaw w ciele tylko
przypisanie `AttackPower`.

### Szybki eksperyment

Utwórz dwóch bohaterów z różnymi danymi i wypisz ich stan.

### Kryteria ukończenia

- [ ] Obie klasy wywołują konstruktor bazowy.
- [ ] Wspólne właściwości są przypisywane tylko w `GameCharacter`.
- [ ] Siła ataku pozostaje w klasie pochodnej.

## Zadanie 3 — jedna pętla walki

<div class="refactor-context">
<p><strong>Problem:</strong> pętla zna konkretne klasy, choć potrzebuje tylko wspólnego stanu i ataku.</p>
<p><strong>Cel:</strong> połączyć typ klasy bazowej z kontraktami interfejsów.</p>
</div>

Niech `GameCharacter` implementuje teraz oba kontrakty. Wspólna metoda walki będzie mogła
odczytać stan postaci z klasy bazowej, a wywołanie `Attack()` wybierze zachowanie właściwe
dla rzeczywistego obiektu.

### Kod do analizy, zmiany lub usunięcia

W `Hero.cs` i `Slime.cs` metoda ataku nie przesłania jeszcze metody bazowej:

<p class="refactor-label refactor-before">Kod przed zmianą — zwykła metoda klasy</p>

```csharp
public int Attack()
{
    return AttackPower;
}
```

W `Battle.cs` metoda nadal wymienia konkretne klasy:

```csharp
public static void Fight(Hero hero, Slime slime)
```

Zmień nazwy parametrów na ogólne `first` i `second`. W całej metodzie zastąp odpowiednio
`hero` przez `first` oraz `slime` przez `second`.

### Kod do wklejenia

Zmień nagłówek `GameCharacter` i dodaj domyślną metodę ataku:

<p class="refactor-label refactor-after">Klasa bazowa realizuje oba kontrakty</p>

```csharp
using HeroArena.Core.Game.Interfaces;

namespace HeroArena.Core.Game;

public class GameCharacter : IAttacker, IDamageable
{
    public string Name { get; }
    public int Health { get; protected set; }
    public bool IsAlive
    {
        get
        {
            return Health > 0;
        }
    }

    public GameCharacter(string name, int health)
    {
        Name = name;
        Health = health;
    }

    public virtual int Attack()
    {
        return 1;
    }

    public void TakeDamage(int amount)
    {
        if (amount < 0)
            return;

        Health -= amount;
        if (Health < 0)
            Health = 0;
    }
}
```

W `Hero` i `Slime` dopisz `override`:

```csharp
public override int Attack()
{
    return AttackPower;
}
```

Klasy pochodne nie muszą już osobno deklarować `IAttacker` w nagłówku, ponieważ kontrakt
realizuje `GameCharacter`. Nagłówki mogą wyglądać tak:

```csharp
public class Hero : GameCharacter
public class Slime : GameCharacter
```

Na końcu zmień sygnaturę metody walki:

```csharp
public static void Fight(GameCharacter first, GameCharacter second)
```

### Szybki eksperyment

Zamień kolejność argumentów `Battle.Fight`. Pierwszy powinien zaatakować szlam.

### Kryteria ukończenia

- [ ] `GameCharacter` implementuje `IAttacker` i `IDamageable`.
- [ ] Bazowy `Attack()` jest `virtual`.
- [ ] Klasy pochodne używają `override`.
- [ ] `Battle.Fight` nie wymienia `Hero` ani `Slime`.

### Diagram klas po wspólnej refaktoryzacji

Linia ciągła z pustym trójkątem oznacza dziedziczenie. `Hero` i `Slime` dziedziczą wspólny
stan oraz zachowanie z `GameCharacter`. Klasa bazowa realizuje dwa kontrakty, dlatego klasy
pochodne także mogą być używane jako `IAttacker` i `IDamageable`.

```mermaid
classDiagram
    direction LR

    class IAttacker {
        <<interface>>
        +Attack() int
    }

    class IDamageable {
        <<interface>>
        +TakeDamage(int amount) void
    }

    class GameCharacter {
        +Name string
        +Health int
        +IsAlive bool
        +GameCharacter(string name, int health)
        +Attack() int
        +TakeDamage(int amount) void
    }

    class Hero {
        +AttackPower int
        +Hero(string name, int health, int attackPower)
        +Attack() int
    }

    class Slime {
        +AttackPower int
        +Slime(string name, int health, int attackPower)
        +Attack() int
    }

    class Battle {
        <<static>>
        +Fight(GameCharacter first, GameCharacter second) void
    }

    GameCharacter ..|> IAttacker : implementuje
    GameCharacter ..|> IDamageable : implementuje
    Hero --|> GameCharacter : dziedziczy
    Slime --|> GameCharacter : dziedziczy
    Battle ..> GameCharacter : prowadzi walkę
```

Porównaj oba diagramy. Po refaktoryzacji elementy wspólne występują tylko raz, natomiast
klasy pochodne zachowują własną siłę i sposób wykonania ataku.

---

# Część 3. Zadania 4–6 — samodzielnie na zajęciach

## Zadanie 4 — nowy przeciwnik `Skeleton`

W `HeroArena.Core/Game` dodaj plik `Skeleton.cs` w przestrzeni nazw `HeroArena.Core.Game`.
Utwórz klasę `Skeleton` dziedziczącą po `GameCharacter`. Konstruktor używa `base`, a
`Attack()` jest przesłonięty. Jeżeli bohater pokonał szlam, walczy ze szkieletem.

### Szybki eksperyment

Przekaż szkielet do istniejącego `Battle.Fight` bez zmiany tej metody.

### Kryteria ukończenia

- [ ] Klasa dziedziczy po `GameCharacter`.
- [ ] Konstruktor używa `base`.
- [ ] Atak używa `override`.
- [ ] Istniejąca pętla walki obsługuje nowy typ przeciwnika bez dodatkowych zmian.

## Zadanie 5 — leczenie przez `IHealable`

W `HeroArena.Core/Game/Interfaces` utwórz `IHealable.cs` w przestrzeni nazw
`HeroArena.Core.Game.Interfaces`. Interfejs zawiera `Heal(int amount)`. Tylko `Hero`
implementuje ten interfejs. Dodaj `MaximumHealth`; leczenie nie może przekroczyć maksimum.
Pomiędzy walkami ulecz bohatera o `5` przez zmienną typu `IHealable`.

`Hero.cs` ma już dyrektywę `using HeroArena.Core.Game.Interfaces;`. W `Program.cs` dodaj ją,
aby aplikacja mogła zadeklarować zmienną typu `IHealable`.

### Szybki eksperyment

Ulecz bohatera o `100` i o `-5`. Pierwsza próba kończy się na maksimum, druga nic nie zmienia.

### Kryteria ukończenia

- [ ] Interfejs opisuje tylko leczenie.
- [ ] Implementuje go bohater, nie przeciwnicy.
- [ ] Leczenie respektuje zakres od bieżącego zdrowia do maksimum.

## Zadanie 6 — lista przeciwników

Utwórz `List<GameCharacter>` ze szlamem i szkieletem. Jedna pętla `foreach` wywołuje walki,
leczy bohatera po wygranej i przerywa turniej po jego porażce.

Listę i pętlę umieść w `HeroArena.App/Program.cs`. Typy postaci są dostępne dzięki istniejącej
dyrektywie `using HeroArena.Core.Game;`.

### Szybki eksperyment

Dodaj drugi szlam o innych parametrach bez dodawania nowej pętli.

### Kryteria ukończenia

- [ ] Lista ma typ `List<GameCharacter>`.
- [ ] Zawiera różne klasy pochodne.
- [ ] Jedna pętla obsługuje turniej.
- [ ] Wszystkie obiekty na liście są obsługiwane przez wspólny typ `GameCharacter`.

---

# Część 4. Zadania 7–10 — praca domowa

## Zadanie 7 — mikstura i `IUsable`

W `HeroArena.Core/Game/Interfaces` utwórz `IUsable.cs` w przestrzeni nazw
`HeroArena.Core.Game.Interfaces`. Interfejs zawiera `string Use(Hero hero)`, dlatego plik
wymaga również `using HeroArena.Core.Game;`.

W `HeroArena.Core/Game/Items` utwórz jednorazową `HealthPotion` w przestrzeni nazw
`HeroArena.Core.Game.Items`. Dodaj `using HeroArena.Core.Game;` oraz
`using HeroArena.Core.Game.Interfaces;`. Mikstura nie dziedziczy po `GameCharacter`, bo nie
jest postacią. W `Program.cs` dodaj `using HeroArena.Core.Game.Items;` i — jeżeli nie został
dodany wcześniej — `using HeroArena.Core.Game.Interfaces;`.

### Szybki eksperyment

Użyj tego samego obiektu dwa razy. Drugie użycie nie może ponownie uleczyć.

### Kryteria ukończenia

- [ ] Mikstura implementuje `IUsable`.
- [ ] Nie dziedziczy po postaci.
- [ ] Leczy przez metodę bohatera i działa raz.

## Zadanie 8 — atak specjalny bohatera

Co trzeci atak bohatera zadaje podwójne obrażenia. Reguła ma znaleźć się w przesłoniętej
metodzie `Attack()`, bez zmian w `Battle.Fight`.

Zmianę wykonaj w `HeroArena.Core/Game/Hero.cs`; nie przenoś tej reguły do projektu aplikacji.

### Szybki eksperyment

Wykonaj sześć ataków. Dokładnie trzeci i szósty wynik powinny być podwojone.

### Kryteria ukończenia

- [ ] Bohater liczy ataki.
- [ ] Co trzeci jest silniejszy.
- [ ] Pętla walki nie zna tej reguły.

## Zadanie 9 — opancerzony ork i `IArmored`

W `HeroArena.Core/Game/Interfaces` utwórz `IArmored.cs` z właściwością `Armor` w przestrzeni
nazw `HeroArena.Core.Game.Interfaces`. W `HeroArena.Core/Game` utwórz klasę
`ArmoredOrc : GameCharacter, IArmored` w przestrzeni nazw `HeroArena.Core.Game`; plik klasy
wymaga `using HeroArena.Core.Game.Interfaces;`. Oznacz bazowe `TakeDamage` jako `virtual` i
przesłoń je. Pancerz zmniejsza dodatnie obrażenia, ale cios zadaje co najmniej `1`.

### Szybki eksperyment

Zaakuj orka siłą mniejszą, równą i większą od pancerza.

### Kryteria ukończenia

- [ ] Ork dziedziczy wspólny stan.
- [ ] Pancerz opisuje osobny interfejs.
- [ ] `TakeDamage` używa `override`.
- [ ] Istniejąca metoda `Battle.Fight` obsługuje również orka.

## Zadanie 10 — losowa drużyna i wynik

Zbuduj listę trzech losowo wybranych przeciwników: szlamów, szkieletów lub orków. Po turnieju
wypisz liczbę pokonanych przeciwników i wynik. Do losowania rodzaju przeciwnika wykorzystaj
`Random.Shared.Next`.

Losowanie drużyny i prezentację wyniku umieść w `HeroArena.App/Program.cs`. Klasy konkretnych
przeciwników pozostają w projekcie `HeroArena.Core`.

### Szybki eksperyment

Uruchom program trzy razy i porównaj drużyny.

### Kryteria ukończenia

- [ ] Lista zawiera trzy losowe obiekty.
- [ ] Jedna pętla obsługuje wszystkie typy.
- [ ] Licznik rośnie tylko po zwycięstwie.
- [ ] Program zawsze wypisuje wynik końcowy.

---

## Pytania kontrolne

1. Jaki problem rozwiązuje `GameCharacter`, a jaki `IAttacker`?
2. Czy konstruktor klasy bazowej jest dziedziczony?
3. Do czego służy `base(...)`?
4. Czym `protected set` różni się od `private set`?
5. Dlaczego metoda bazowa musi być `virtual`, aby użyć `override`?
6. Dlaczego mikstura implementuje interfejs, ale nie dziedziczy po postaci?
7. Co decyduje, która wersja `Attack()` wykona się w `Battle.Fight`?

## Co oddać

- solucję `HeroArena.slnx` z projektami `HeroArena.App` i `HeroArena.Core` po zadaniach 1–6,
- `GameCharacter`, `Hero`, `Slime` i `Skeleton`,
- `IAttacker`, `IDamageable` i `IHealable`,
- jedną pętlę turnieju pracującą na `List<GameCharacter>`,
- kod umieszczony w przestrzeniach nazw zgodnych z folderami projektu,
- odpowiedź: „Dlaczego potrzebujemy jednocześnie klasy bazowej i interfejsów?”.

Zadania 7–10 są pracą domową.

## Podsumowanie

Interfejsy opisują możliwości obiektów, a dziedziczenie współdzieli podstawowy stan i kod
postaci. Dzięki `virtual` i `override` jedna pętla walki obsługuje różne zachowania bez
sprawdzania konkretnych klas.
