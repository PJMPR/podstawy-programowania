---
layout: material
title: "Wyrażenia lambda w C# — przekazywanie zachowania jako danych"
kind: lecture
week: 12
summary: "Zrozumienie wyrażeń lambda, delegatów i metod przekazujących zachowanie na przykładach bez lambd oraz z lambdami."
published: true
content_ready: true
slide_mode: true
---

## Cel wykładu

Po wykładzie student powinien rozumieć, że lambda nie jest „krótszą metodą”, lecz
sposobem zapisania zachowania, które można przekazać do innej metody. Dzięki temu
algorytm może pozostać stały, a szczegółowa reguła — na przykład sposób filtrowania
przedmiotów — może być podana z zewnątrz.

Najważniejsze pytanie brzmi nie „jak zapisać lambdę?”, ale:

> Który fragment zachowania powinien być parametrem metody?

## Zagadnienia do rozwinięcia

- metoda jako opis czynności,
- delegat jako zmienna przechowująca odwołanie do metody,
- wyrażenie lambda jako zapis funkcji bez osobnej nazwy,
- składnia parametrów i operator `=>`,
- zgodność typów zamiast „magii” lambd,
- `Action`, `Func<TResult>` i `Predicate<T>`,
- przekazywanie reguł do metod,
- `List<T>.Find`, `FindAll`, `Sort` i `ForEach`,
- właściwości automatyczne i właściwości obliczane,
- delegat przechowywany we właściwości,
- zmienne przechwytywane przez lambdę i czytelność kodu.

> Wykład używa lambd przede wszystkim do pokazania przekazywania zachowania. Właściwości
> `get` i `set` służą do kontroli danych, a delegat przechowywany we właściwości pozwala
> skonfigurować regułę lub akcję.

---

## 1. Dane można przekazać. Czy można przekazać regułę?

Metoda może otrzymać dane jako parametry:

```csharp
public static int Add(int first, int second)
{
    return first + second;
}

int result = Add(2, 3);
```

Wartości `2` i `3` są danymi wejściowymi. Sama metoda zawsze wykonuje jednak tę samą
operację dodawania. Czasem chcemy, aby metoda wykonywała stały schemat, ale korzystała
z reguły wybranej przez kod wywołujący.

Przykład: mamy listę przedmiotów i chcemy wyświetlić tylko te, które spełniają warunek.
Warunek może być różny: przedmioty drogie, mikstury, broń albo przedmioty ważące mniej
niż określoną wartość.

```csharp
public class Item
{
    public string Name { get; }
    public int Price { get; }

    public Item(string name, int price)
    {
        Name = name;
        Price = price;
    }
}
```

### Kilka metod, gdy nie przekazujemy zachowania

Najprostszy kod może mieć osobne metody dla każdej reguły:

```csharp
public static void ShowExpensiveItems(List<Item> items)
{
    for (int i = 0; i < items.Count; i++)
    {
        if (items[i].Price >= 100)
        {
            Console.WriteLine(items[i].Name);
        }
    }
}

public static void ShowCheapItems(List<Item> items)
{
    for (int i = 0; i < items.Count; i++)
    {
        if (items[i].Price < 100)
        {
            Console.WriteLine(items[i].Name);
        }
    }
}
```

Schemat obu metod jest taki sam. Zmienia się tylko warunek. Możemy zachować jeden
algorytm wyświetlania, a warunek przekazać jako parametr.

---

## 2. Delegat — typ, który opisuje metodę

Delegat opisuje, jakie parametry ma metoda i jaki typ zwraca. To podobne do kontraktu
interfejsu, ale dotyczy pojedynczej operacji.

```csharp
public delegate bool ItemFilter(Item item);
```

Ten delegat oznacza:

- metoda przyjmuje jeden argument typu `Item`,
- metoda zwraca `bool`,
- `bool` mówi, czy element spełnia warunek.

Możemy napisać zwykłe, nazwane metody pasujące do delegata:

```csharp
public static bool IsExpensive(Item item)
{
    return item.Price >= 100;
}

public static bool IsCheap(Item item)
{
    return item.Price < 100;
}
```

Następnie metoda otrzymuje delegat:

```csharp
public static void ShowItems(List<Item> items, ItemFilter filter)
{
    for (int i = 0; i < items.Count; i++)
    {
        if (filter(items[i]))
        {
            Console.WriteLine(items[i].Name);
        }
    }
}
```

Wywołanie wygląda tak:

```csharp
ShowItems(items, IsExpensive);
ShowItems(items, IsCheap);
```

`ShowItems` nie zna szczegółu, czym jest „drogi” albo „tani” przedmiot. Umie przejść
po liście i wywołać otrzymaną regułę. Reguła została przekazana jako argument.

### Co dzieje się podczas wywołania?

```text
ShowItems(items, IsExpensive)
        |
        +-- przechodzi po elementach
        +-- dla każdego wywołuje filter(item)
                                |
                                +-- wykonuje IsExpensive(item)
```

Delegat nie przechowuje wyniku `true` albo `false`. Przechowuje informację, jak uruchomić
konkretną metodę. Wynik powstaje dopiero wtedy, gdy delegat zostanie wywołany.

---

## 3. Pierwsza lambda krok po kroku

Lambda jest krótkim zapisem funkcji. Najprostsza postać wygląda tak:

```csharp
Item item => item.Price >= 100
```

Czytamy ją: „dla elementu `item` zwróć informację, czy jego cena jest co najmniej 100”.
Operator `=>` oddziela parametry od działania lub wyniku.

Ta lambda zastępuje metodę:

```csharp
public static bool IsExpensive(Item item)
{
    return item.Price >= 100;
}
```

Możemy przekazać ją bezpośrednio do tej samej metody:

```csharp
ShowItems(items, item => item.Price >= 100);
ShowItems(items, item => item.Price < 100);
```

Nie zmienił się algorytm `ShowItems`. Zmieniliśmy tylko sposób zapisania i przekazania
reguły.

### Lambda z typami i bez typów

Jeżeli kompilator zna oczekiwany typ delegata, zwykle sam rozpoznaje typ parametru:

```csharp
ShowItems(items, item => item.Price >= 100);
```

W tym miejscu `item` jest typu `Item`, ponieważ drugi parametr `ShowItems` ma typ
`ItemFilter`. Można zapisać typ jawnie, choć zwykle nie ma takiej potrzeby:

```csharp
ShowItems(items, (Item item) => item.Price >= 100);
```

Oba zapisy oznaczają to samo. Wnioskowanie typu skraca kod, ale nie usuwa typów z
programu — kompilator nadal sprawdza ich zgodność.

### Różne formy lambdy

Jeżeli ciało składa się z jednego wyrażenia, wynik jest zwracany automatycznie:

```csharp
Item item => item.Price >= 100
```

Jeżeli potrzebujemy kilku instrukcji, używamy klamer i `return`:

```csharp
Item item =>
{
    Console.WriteLine($"Sprawdzam: {item.Name}");
    return item.Price >= 100;
}
```

Lambda może mieć kilka parametrów:

```csharp
(int first, int second) => first + second
```

Przy jednym parametrze można pominąć nawiasy. Przy zerze albo kilku parametrach nawiasy
są wymagane:

```csharp
() => Console.WriteLine("Tura gracza")
(first, second) => first + second
```

---

## 4. Lambda nie jest samodzielnym typem

Lambda potrzebuje kontekstu: musi być przypisana do delegata albo przekazana w miejsce,
w którym kompilator oczekuje delegata.

```csharp
ItemFilter filter = item => item.Price >= 100;

bool result = filter(new Item("Miecz", 120));
Console.WriteLine(result); // True
```

Możemy myśleć o tym tak:

```text
ItemFilter filter
        |
        +-- przechowuje regułę: item => item.Price >= 100

filter(item)
        |
        +-- uruchamia regułę dla konkretnego item
```

W praktyce lambda może zostać zamieniona na delegat pasującego typu. Dlatego poniższe
wywołania są możliwe:

```csharp
ItemFilter namedFilter = IsExpensive;
ItemFilter lambdaFilter = item => item.Price >= 100;
```

Obie zmienne mają ten sam typ `ItemFilter`. Pierwsza wskazuje na metodę nazwaną, druga
na funkcję zapisaną bez osobnej nazwy.

Nie należy utożsamiać lambdy z natychmiastowym wykonaniem kodu:

```csharp
ItemFilter filter = item => item.Price >= 100; // reguła jest zapamiętana
bool isValid = filter(item);                  // reguła zostaje wykonana tutaj
```

---

## 5. Gotowe typy: `Action`, `Func` i `Predicate`

W wielu przypadkach nie musimy tworzyć własnego delegata. .NET udostępnia trzy często
używane rodziny typów.

### `Action` — działanie bez wyniku

`Action` opisuje metodę, która nic nie zwraca:

```csharp
Action showTurn = () => Console.WriteLine("Tura gracza");
showTurn();
```

`Action<T>` przyjmuje jeden argument:

```csharp
Action<Item> showItem = item => Console.WriteLine(item.Name);
showItem(new Item("Mikstura", 20));
```

Możliwe są także `Action<T1, T2>` i kolejne warianty.

### `Func` — działanie zwracające wynik

W `Func` ostatni typ w nawiasach ostrych oznacza typ wyniku:

```csharp
Func<int, int, int> add = (first, second) => first + second;
int result = add(2, 3);
```

Czytamy `Func<int, int, int>` jako: dwa argumenty typu `int`, wynik typu `int`.

```csharp
Func<Item, bool> isExpensive = item => item.Price >= 100;
```

To odpowiednik delegata `ItemFilter`.

### `Predicate<T>` — warunek zwracający `bool`

`Predicate<T>` jest przeznaczony do sprawdzania warunku:

```csharp
Predicate<Item> filter = item => item.Price >= 100;
```

Jest bardzo podobny do `Func<Item, bool>`. W metodach kolekcji często spotkamy właśnie
`Predicate<T>`, ponieważ nazwa opisuje jego rolę.

### Jak wybrać typ?

| Potrzeba | Typ | Przykład |
|---|---|---|
| wykonaj czynność, nic nie zwracaj | `Action<T>` | `Action<Item>` |
| przyjmij dane i zwróć wynik | `Func<T, TResult>` | `Func<Item, int>` |
| sprawdź warunek `true`/`false` | `Predicate<T>` | `Predicate<Item>` |

Gdy zachowanie jest częścią konkretnej domeny i ma znaczącą nazwę, własny delegat może
być czytelniejszy:

```csharp
public delegate bool CanEnterRoom(Player player, Room room);
```

`Func<Player, Room, bool>` jest krótsze, ale `CanEnterRoom` lepiej dokumentuje zamiar.

---

## 6. Przekazywanie reguły do własnej metody

Zbudujmy metodę, która oblicza wartość według dowolnej reguły:

```csharp
public static int CountItems(List<Item> items, Predicate<Item> condition)
{
    int count = 0;

    for (int i = 0; i < items.Count; i++)
    {
        if (condition(items[i]))
        {
            count++;
        }
    }

    return count;
}
```

Bez lambdy musielibyśmy tworzyć osobne metody:

```csharp
public static bool IsExpensive(Item item)
{
    return item.Price >= 100;
}

int expensiveCount = CountItems(items, IsExpensive);
```

Z lambdą reguła znajduje się przy wywołaniu:

```csharp
int expensiveCount = CountItems(items, item => item.Price >= 100);
int shortNameCount = CountItems(items, item => item.Name.Length < 6);
```

Korzyść nie polega wyłącznie na mniejszej liczbie wierszy. Metoda `CountItems` ma jedną
odpowiedzialność — liczy elementy spełniające warunek — i można ją użyć z dowolnym
warunkiem bez modyfikowania jej kodu.

---

## 7. Lambdy i listy: gotowe operacje

Klasa `List<T>` przyjmuje delegaty w kilku metodach. Wersja bez lambdy może wyglądać
tak:

```csharp
public static bool IsExpensive(Item item)
{
    return item.Price >= 100;
}

Item firstExpensive = items.Find(IsExpensive);
```

Ta sama operacja z lambdą:

```csharp
Item firstExpensive = items.Find(item => item.Price >= 100);
```

`Find` przechodzi po liście i zwraca pierwszy element, dla którego reguła zwróci
`true`.

### `FindAll`

Bez lambdy:

```csharp
public static bool IsAffordable(Item item)
{
    return item.Price <= 50;
}

List<Item> affordableItems = items.FindAll(IsAffordable);
```

Z lambdą:

```csharp
List<Item> affordableItems = items.FindAll(item => item.Price <= 50);
```

### `ForEach`

Bez lambdy:

```csharp
public static void PrintItem(Item item)
{
    Console.WriteLine($"{item.Name}: {item.Price} zł");
}

items.ForEach(PrintItem);
```

Z lambdą:

```csharp
items.ForEach(item => Console.WriteLine($"{item.Name}: {item.Price} zł"));
```

`ForEach` przyjmuje `Action<T>`, czyli działanie wykonywane dla każdego elementu.

### `Sort`

Możemy przekazać regułę porównywania dwóch elementów:

```csharp
items.Sort((first, second) => first.Price - second.Price);
```

Lambda otrzymuje dwa elementy i zwraca liczbę:

- mniejszą od zera, gdy `first` powinien być wcześniej,
- zero, gdy kolejność jest równoważna,
- większą od zera, gdy `second` powinien być wcześniej.

Czytelniejszy wariant, który nie opiera się na odejmowaniu liczb, używa `CompareTo`:

```csharp
items.Sort((first, second) => first.Price.CompareTo(second.Price));
```

Sortowanie od najdroższego:

```csharp
items.Sort((first, second) => second.Price.CompareTo(first.Price));
```

---

## 8. Lambdy a właściwości `get` i `set`

Właściwość opisuje dostęp do danych obiektu. Najczęściej ma akcesor `get`, który odczytuje
wartość, oraz `set`, który ją zmienia:

```csharp
public class Player
{
    private int health;

    public int Health
    {
        get
        {
            return health;
        }
        set
        {
            health = value;
        }
    }
}
```

`get` i `set` nie są lambdami. Są specjalnymi częściami składni właściwości. Lambda może
jednak zostać użyta jako wartość przechowywana przez właściwość, na przykład jako reguła
walidacji albo akcja wykonywana po użyciu przedmiotu.

### Właściwość bez walidacji

Zwykły zapis z polem i metodami wymaga większej ilości kodu:

```csharp
private string name;

public string GetName()
{
    return name;
}

public void SetName(string value)
{
    name = value;
}
```

Właściwość skupia odczyt i zapis pod jedną nazwą:

```csharp
public string Name
{
    get { return name; }
    set { name = value; }
}
```

Można używać krótszego zapisu automatycznej właściwości:

```csharp
public string Name { get; set; }
```

### Skrócony zapis `get` i `set`

Jeżeli akcesor zawiera tylko jedną instrukcję, można zapisać go wyrażeniowo za pomocą
`=>`. Jest to skrót zapisu właściwości, ale nie jest to lambda.

Pełny zapis właściwości:

```csharp
private string name;

public string Name
{
    get
    {
        return name;
    }
    set
    {
        name = value;
    }
}
```

Skrócony zapis tych samych akcesorów:

```csharp
private string name;

public string Name
{
    get => name;
    set => name = value;
}
```

Można również skrócić samą właściwość tylko do odczytu:

```csharp
public string Description => $"{Name} ({Price} zł)";
```

To jest skrót tego kodu:

```csharp
public string Description
{
    get
    {
        return $"{Name} ({Price} zł)";
    }
}
```

Nie przekazujemy tutaj funkcji do innej metody. Przy każdym odczycie `Description`
wykonywany jest zapisany kod i zwracany jest tekst.

### Skrót właściwości a prawdziwa lambda

Te dwa zapisy wyglądają podobnie, ale mają różne znaczenie:

```csharp
// Skrócona właściwość: odczyt obliczonej wartości
public int TotalPrice => Price + Tax;

// Lambda: funkcja przechowywana we właściwości
public Func<int, bool> CanBuy { get; set; }
CanBuy = gold => gold >= Price;
```

W pierwszym przykładzie `TotalPrice` zwraca konkretną liczbę. W drugim `CanBuy` zwraca
funkcję, którą można później wywołać:

```csharp
bool result = CanBuy(120);
```

### Skrócony zapis konstruktora

Podobny zapis `=>` można zastosować w konstruktorze, jeżeli konstruktor wykonuje tylko
jedną instrukcję:

Pełny zapis:

```csharp
public Player(string name)
{
    Name = name;
}
```

Skrócony zapis:

```csharp
public Player(string name) => Name = name;
```

To również nie jest lambda. Jest to **konstruktor wyrażeniowy** — `=>` oznacza, że po
utworzeniu obiektu zostanie wykonana jedna instrukcja przypisania.

Jeżeli konstruktor musi wykonać kilka czynności, zwykły zapis jest czytelniejszy:

```csharp
public Player(string name, int health)
{
    Name = name;

    if (health < 0)
    {
        Health = 0;
    }
    else
    {
        Health = health;
    }
}
```

Lambda może natomiast zostać przypisana wewnątrz konstruktora do właściwości będącej
delegatem:

```csharp
public class Spell
{
    public string Name { get; }
    public Func<int, int> CalculateDamage { get; }

    public Spell(string name, int baseDamage)
    {
        Name = name;
        CalculateDamage = intelligence => baseDamage + intelligence * 2;
    }
}
```

W tym przykładzie `CalculateDamage` jest właściwością przechowującą lambdę, a lambda
przechwytuje parametr konstruktora `baseDamage`. Każdy obiekt `Spell` może więc mieć
własną regułę obliczania obrażeń.

```csharp
Spell fireball = new Spell("Kula ognia", 10);
int damage = fireball.CalculateDamage(4); // 18
```

Najważniejsze rozróżnienie:

- `public Player(string name) => Name = name;` — skrócony konstruktor,
- `CalculateDamage = intelligence => ...;` — lambda przypisana do właściwości,
- `CalculateDamage(4)` — wykonanie funkcji przechowywanej we właściwości.

### Właściwość przechowująca regułę jako lambdę

Jeżeli właściwość ma przechowywać zachowanie, jej typem może być `Func` albo `Action`:

```csharp
public class ShopItem
{
    public string Name { get; }
    public int Price { get; }

    public Func<int, bool> CanBuy { get; set; }

    public ShopItem(string name, int price)
    {
        Name = name;
        Price = price;
        CanBuy = gold => gold >= Price;
    }
}
```

`CanBuy` jest właściwością, ale jej wartością nie jest `true` albo `false`. Wartością
jest funkcja, która otrzymuje liczbę sztuk złota i zwraca `bool`.

```csharp
ShopItem sword = new ShopItem("Miecz", 100);

bool canBuy = sword.CanBuy(120);
Console.WriteLine(canBuy); // True
```

W tym przykładzie lambda została przypisana w konstruktorze do właściwości `CanBuy`.
Później można ją zastąpić inną regułą:

```csharp
sword.CanBuy = gold => gold >= sword.Price && gold <= 500;
```

Algorytm sklepu może korzystać z właściwości bez wiedzy, jaka reguła znajduje się w środku:

```csharp
public static void TryBuy(ShopItem item, int gold)
{
    if (item.CanBuy(gold))
    {
        Console.WriteLine($"Możesz kupić: {item.Name}");
    }
    else
    {
        Console.WriteLine("Za mało złota albo zakup jest niedozwolony.");
    }
}
```

### Właściwość z walidacją w `set`

Lambda nie jest potrzebna do każdego `set`. Gdy reguła jest ważną częścią modelu,
czytelny setter może zawierać zwykłe instrukcje:

```csharp
private int health;

public int Health
{
    get { return health; }
    set
    {
        if (value < 0)
        {
            health = 0;
        }
        else if (value > 100)
        {
            health = 100;
        }
        else
        {
            health = value;
        }
    }
}
```

Jeżeli walidacja ma być konfigurowalna, można przekazać ją jako lambdę do właściwości:

```csharp
public class Setting<T>
{
    private T value;

    public Func<T, bool> IsValid { get; set; }

    public T Value
    {
        get { return value; }
        set
        {
            if (!IsValid(value))
            {
                throw new ArgumentException("Niepoprawna wartość.");
            }

            this.value = value;
        }
    }
}
```

Użycie:

```csharp
Setting<int> level = new Setting<int>();
level.IsValid = number => number >= 1 && number <= 10;
level.Value = 3;  // poprawnie
// level.Value = 20; // wyjątek, bo lambda zwróci false
```

Tutaj `Value` ma stały mechanizm odczytu i zapisu, a `IsValid` dostarcza zmienną regułę.
To jest najważniejsze połączenie właściwości z lambdą: właściwość przechowuje lub
wykorzystuje delegat, a lambda dostarcza konkretną funkcję.

---

## 9. Przykład z gry: akcja fazy rozgrywki

Delegat może opisywać także działanie, a nie tylko warunek kolekcji.

Bez przekazywania akcji można mieć dużą metodę z warunkami:

```csharp
public void PlayTurn(string command)
{
    if (command == "attack")
    {
        Attack();
    }
    else if (command == "heal")
    {
        Heal();
    }
    else if (command == "leave")
    {
        LeaveRoom();
    }
}
```

Możemy zbudować metodę, która wykonuje wybraną akcję:

```csharp
public static void RunAction(string label, Action action)
{
    Console.WriteLine($"Akcja: {label}");
    action();
}
```

Teraz kod wywołujący przekazuje zachowanie:

```csharp
RunAction("Atak", () => Attack());
RunAction("Leczenie", () => Heal());
RunAction("Wyjście", () => LeaveRoom());
```

Jeśli metoda nie potrzebuje dodatkowej pracy, można przekazać metodę bez lambdy:

```csharp
RunAction("Atak", Attack);
```

Lambda jest szczególnie przydatna, gdy chcemy przekazać małe zachowanie tylko w jednym
miejscu albo gdy musimy dodać argumenty:

```csharp
int damage = 8;
RunAction("Atak", () => DealDamage(damage));
```

---

## 10. Przechwytywanie danych przez lambdę we właściwości

Lambda może korzystać ze zmiennej znajdującej się poza jej parametrami. Dotyczy to także
wartości obiektu, gdy lambda jest zapisana w konstruktorze albo metodzie klasy.

```csharp
public class Weapon
{
    public int BaseDamage { get; }
    public int BonusDamage { get; set; }

    public Func<int, int> CalculateDamage { get; }

    public Weapon(int baseDamage)
    {
        BaseDamage = baseDamage;
        CalculateDamage = strength => BaseDamage + BonusDamage + strength;
    }
}
```

Właściwość `CalculateDamage` przechowuje lambdę. Lambda korzysta z `BaseDamage` i
`BonusDamage` należących do konkretnego obiektu:

```csharp
Weapon sword = new Weapon(8);
sword.BonusDamage = 2;

int damage = sword.CalculateDamage(3); // 13
```

Warto zauważyć, że lambda nie zapisała wyniku `8 + 2 + 3` podczas tworzenia obiektu.
Przechowuje regułę, a wynik oblicza dopiero przy wywołaniu `CalculateDamage`.

Możemy również utworzyć właściwość ustawianą z zewnątrz:

```csharp
public Func<int, bool> CanUse { get; set; }

CanUse = level => level >= 5;
```

Jeżeli reguła zależy od zmiennej lokalnej, lambda ją przechwytuje:

```csharp
int requiredLevel = 5;
weapon.CanUse = level => level >= requiredLevel;
```

Lambda „widzi” `requiredLevel`, mimo że nie otrzymuje go jako parametru. Nazywamy to
**przechwyceniem zmiennej**. Gdy `requiredLevel` zmieni się przed wywołaniem lambdy,
zmieni się również wynik:

```csharp
requiredLevel = 10;
bool canUse = weapon.CanUse(7); // False
```

To jest wygodne dla konfigurowalnych reguł, ale wymaga ostrożności. Jeżeli zachowanie
zależy od wielu zmiennych albo ma kilka etapów, lepiej utworzyć zwykłą, nazwaną metodę.

---

## 11. Najczęstsze błędy

### Lambda bez oczekiwanego typu

Nie można traktować lambdy jak wartości typu `object` bez informacji o jej sygnaturze:

```csharp
// Niepoprawnie lub niepraktycznie:
// object rule = item => item.Price > 0;
```

Trzeba wskazać delegata:

```csharp
Func<Item, bool> rule = item => item.Price > 0;
```

### Niezgodny typ wyniku

Jeżeli oczekiwany jest `bool`, lambda musi zwrócić `bool`:

```csharp
Predicate<Item> rule = item => item.Price >= 100; // poprawnie
// Predicate<Item> wrong = item => item.Name;     // błąd typu
```

### Zbyt duża lambda

Poniższy zapis może działać, ale jest trudny do czytania:

```csharp
Predicate<Item> isValuableLoot = item =>
    item.Price > 100 && item.Name.Length > 5 && item.Name[0] != 'X';
```

Jeśli warunek ma własne pojęcie w domenie gry, warto nadać mu nazwę:

```csharp
public static bool IsValuableLoot(Item item)
{
    return item.Price > 100
        && item.Name.Length > 5
        && item.Name[0] != 'X';
}

List<Item> valuableLoot = items.FindAll(IsValuableLoot);
```

Nazwa `IsValuableLoot` wyjaśnia zamiar lepiej niż długa instrukcja umieszczona w środku
innej operacji.

### Mylenie lambdy z wywołaniem metody

```csharp
// Przekazanie metody:
RunAction("Atak", Attack);

// Wywołanie metody od razu, a nie przekazanie jej:
// RunAction("Atak", Attack());
```

Drugi zapis jest poprawny tylko wtedy, gdy `Attack()` zwraca `Action`, co w typowym
przypadku nie jest zamiarem. Nawiasy oznaczają wykonanie teraz; brak nawiasów oznacza
przekazanie metody jako zachowania.

### Zwracanie `null` z `Find`

`Find` może nie znaleźć elementu. Trzeba uwzględnić ten przypadek:

```csharp
Item found = items.Find(item => item.Name == "Miecz");

if (found == null)
{
    Console.WriteLine("Nie znaleziono przedmiotu.");
}
```

---

## 12. Jak rozpoznać dobre zastosowanie lambdy?

Lambda pasuje do kodu, gdy:

- zachowanie jest krótkie,
- jest używane w jednym miejscu,
- metoda wykonująca algorytm jest ogólna,
- reguła jest czytelna przy wywołaniu,
- typ delegata jasno opisuje oczekiwane zachowanie.

Lepsza będzie metoda nazwana, gdy:

- reguła jest długa,
- ma własne pojęcie w domenie programu,
- jest używana w kilku miejscach,
- wymaga komentarza, wyjątków albo kilku etapów,
- potrzebujemy testować ją niezależnie.

Praktyczna zasada:

> Lambda skraca zapis lokalnej reguły. Nie powinna ukrywać ważnej logiki programu.

---

## Praca z kodem

1. Utwórz klasę `Item` z właściwościami `Name` i `Price` oraz przykładową listę przedmiotów.
2. Napisz `ShowExpensiveItems` i `ShowCheapItems` jako dwie osobne metody.
3. Zastąp je jedną metodą `ShowItems(List<Item>, Predicate<Item>)`.
4. Dodaj nazwane metody `IsExpensive` i `IsCheap`, a następnie przekaż je do `ShowItems`.
5. Zastąp nazwane metody lambdami zapisanymi bezpośrednio przy wywołaniu.
6. Dodaj `CountItems` i policz przedmioty tańsze od wartości podanej przez użytkownika.
7. Posortuj listę po cenie przez `Sort` i lambdę porównującą dwa elementy.
8. Dodaj właściwość obliczaną `Description` i porównaj ją z pełnym zapisem `get`.
9. Dodaj właściwość `CanBuy` typu `Func<int, bool>` i przypisz jej lambdę.
10. Utwórz klasę `Setting<T>` z właściwościami `Value` i `IsValid`, a następnie skonfiguruj
    walidację lambdą.
11. Dodaj akcję `RunAction(string, Action)` i użyj jej dla ataku oraz leczenia.
12. Przenieś długą regułę zapisaną w lambdzie do nazwanej metody i porównaj czytelność.

## Podsumowanie

- Lambda jest krótkim zapisem funkcji, a nie specjalnym typem danych.
- Lambda musi pasować do oczekiwanego delegata.
- Delegat opisuje parametry i wynik metody oraz pozwala przekazać zachowanie jako argument.
- `Action` służy do działań bez wyniku, `Func` do funkcji zwracających wynik, a `Predicate`
  do warunków zwracających `bool`.
- Metoda może przechowywać stały algorytm i otrzymywać zmienną regułę z zewnątrz.
- Właściwość może przechowywać delegat, na przykład `Func<int, bool>` albo `Action`.
- `get` i `set` nie są lambdami, ale mogą korzystać z delegatów przechowywanych we
  właściwościach.
- Właściwość wyrażeniowa z `=>` jest skróconym zapisem `get`, a nie lambdą przekazaną jako
  argument.
- Konstruktor może mieć skrócony zapis wyrażeniowy, a jego ciało może przypisać lambdę do
  właściwości typu `Func` lub `Action`.
- Lambda może korzystać ze zmiennych z otoczenia; nazywa się to przechwyceniem zmiennej.
- Krótka lambda poprawia lokalną czytelność, ale złożoną regułę lepiej nazwać metodą.

## Ściąga

```csharp
// Nazwana metoda i delegat
public static bool IsExpensive(Item item)
{
    return item.Price >= 100;
}

public static int CountItems(List<Item> items, Predicate<Item> condition)
{
    int count = 0;

    for (int i = 0; i < items.Count; i++)
    {
        if (condition(items[i]))
        {
            count++;
        }
    }

    return count;
}

int namedCount = CountItems(items, IsExpensive);

// Ta sama reguła jako lambda
int lambdaCount = CountItems(items, item => item.Price >= 100);

// Gotowe typy delegatów
Action<Item> print = item => Console.WriteLine(item.Name);
Func<Item, int> getPrice = item => item.Price;
Predicate<Item> isCheap = item => item.Price < 50;

// Lambda przechowywana we właściwości
public Func<int, bool> CanBuy { get; set; }
CanBuy = gold => gold >= 100;
bool canBuy = CanBuy(120);

// Właściwość obliczana — to nie jest lambda
public string Description => $"{Name} ({Price} zł)";

// Właściwość z konfigurowalną walidacją
public Func<int, bool> IsValid { get; set; }
IsValid = level => level >= 1 && level <= 10;
```

## Pytania kontrolne

1. Czym różnią się dane przekazywane do metody od zachowania przekazywanego do metody?
2. Co opisuje delegat `Predicate<Item>`?
3. Co oznacza operator `=>` w lambdzie?
4. Dlaczego lambda potrzebuje kontekstu typu delegata?
5. Czym różnią się `Action`, `Func` i `Predicate`?
6. Jaki jest odpowiednik `item => item.Price >= 100` zapisany jako zwykła metoda?
7. Co robi `FindAll` i jaki rodzaj zachowania przyjmuje?
8. Jak przekazać do `Sort` regułę sortowania po cenie?
9. Co oznacza przechwycenie zmiennej przez lambdę?
10. Kiedy nazwany predykat jest czytelniejszy od lambdy?
11. Czym różnią się `Attack` i `Attack()` przy przekazywaniu akcji?
12. Czym różni się właściwość wyrażeniowa `Description => ...` od właściwości typu
    `Func<int, bool>` przechowującej lambdę?
13. Czym różni się konstruktor `Player(string name) => Name = name;` od lambdy przypisanej
    w konstruktorze do właściwości `CalculateDamage`?
