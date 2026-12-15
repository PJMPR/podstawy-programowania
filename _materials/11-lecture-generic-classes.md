---
layout: material
title: "Klasy generyczne w C# — jeden kod dla wielu typów"
kind: lecture
week: 11
summary: "Tworzenie własnych klas generycznych na przykładzie ekwipunku przechowującego różne przedmioty w grze."
published: true
content_ready: true
slide_mode: true
---

## Od dwóch ekwipunków do jednego rozwiązania

W grze bohater zbiera bronie i mikstury. Najprostsza implementacja może zawierać dwie
osobne klasy:

```csharp
public class WeaponInventory
{
    private List<Weapon> items = new List<Weapon>();

    public void Add(Weapon item)
    {
        items.Add(item);
    }

    public Weapon Get(int index)
    {
        return items[index];
    }
}
```

```csharp
public class PotionInventory
{
    private List<Potion> items = new List<Potion>();

    public void Add(Potion item)
    {
        items.Add(item);
    }

    public Potion Get(int index)
    {
        return items[index];
    }
}
```

Obie klasy wykonują dokładnie te same czynności. Różnią się tylko typem przechowywanego
przedmiotu. Gdy dodamy klucze, zwoje i składniki, powstaną kolejne kopie tego samego kodu.

Klasa generyczna pozwala pozostawić typ jako parametr:

```csharp
public class Inventory<T>
{
    private List<T> items = new List<T>();

    public void Add(T item)
    {
        items.Add(item);
    }

    public T Get(int index)
    {
        return items[index];
    }
}
```

`T` oznacza typ, który zostanie wskazany podczas tworzenia konkretnego ekwipunku.

---

## 1. Co oznaczają nawiasy ostre?

W deklaracji `Inventory<T>` litera `T` jest **parametrem typu**. To umowna nazwa — można
użyć innej, ale `T` jest czytelne, gdy klasa potrzebuje jednego typu.

```text
Inventory<T>
          └── parametr typu

Inventory<Weapon>
          └──────┘ argument typu
```

Parametr typu działa wewnątrz klasy jak miejsce zarezerwowane na konkretny typ. Można go
użyć w polu, właściwości, parametrze metody i typie zwracanym:

```csharp
public class Inventory<T>
{
    private List<T> items = new List<T>();

    public int Count
    {
        get { return items.Count; }
    }

    public void Add(T item)
    {
        items.Add(item);
    }

    public T Get(int index)
    {
        return items[index];
    }
}
```

Sama deklaracja nie ustala jeszcze, czym jest `T`. Robi to kod tworzący obiekt.

---

## 2. Tworzenie obiektów klasy generycznej

Z jednej definicji klasy możemy utworzyć ekwipunki dla różnych typów:

```csharp
Inventory<Weapon> weapons = new Inventory<Weapon>();
Inventory<Potion> potions = new Inventory<Potion>();

weapons.Add(new Weapon("Żelazny miecz", 8));
potions.Add(new Potion("Mała mikstura", 12));
```

Dla `Inventory<Weapon>` kompilator traktuje `T` jak `Weapon`:

```csharp
public void Add(Weapon item)
public Weapon Get(int index)
```

Dla `Inventory<Potion>` ten sam kod działa tak, jakby `T` oznaczało `Potion`:

```csharp
public void Add(Potion item)
public Potion Get(int index)
```

```mermaid
flowchart TD
    D[Jedna definicja Inventory&lt;T&gt;]
    D --> W[Inventory&lt;Weapon&gt;]
    D --> P[Inventory&lt;Potion&gt;]
    W --> W1[Weapon]
    W --> W2[Weapon]
    P --> P1[Potion]
    P --> P2[Potion]
```

`Inventory<Weapon>` i `Inventory<Potion>` są dwoma różnymi typami. Każdy utworzony
obiekt ma również własną listę i własny stan.

---

## 3. Bezpieczeństwo typów

Do ekwipunku broni można dodać tylko broń:

```csharp
Inventory<Weapon> weapons = new Inventory<Weapon>();

weapons.Add(new Weapon("Topór", 10));

// Błąd kompilacji:
// weapons.Add(new Potion("Mikstura", 15));
```

Błąd zostaje wykryty podczas kompilacji, a nie dopiero w czasie działania gry. Nie trzeba
sprawdzać typu przed każdym odczytem ani wykonywać rzutowania:

```csharp
Weapon firstWeapon = weapons.Get(0);
Console.WriteLine(firstWeapon.Damage);
```

Klasa generyczna łączy ponowne użycie kodu z informacją o konkretnym typie.

### Dlaczego nie `object`?

Można zbudować listę `List<object>`, lecz wtedy przyjmie ona dowolne obiekty:

```csharp
List<object> items = new List<object>();
items.Add(new Weapon("Miecz", 8));
items.Add("To nie jest przedmiot gry");
items.Add(123);
```

Po odczycie otrzymujemy `object` i musimy ustalać jego rzeczywisty typ. `Inventory<T>`
pilnuje jednorodności kolekcji i zwraca właściwy typ bez dodatkowych operacji.

---

## 4. Generyczna klasa i zwykłe metody

Nie każda metoda w klasie generycznej musi używać `T`. Klasa może łączyć metody zależne
od typu z metodami zwracającymi zwykłe wartości:

```csharp
public class Inventory<T>
{
    private List<T> items = new List<T>();
    private int capacity;

    public Inventory(int capacity)
    {
        this.capacity = capacity;
    }

    public bool Add(T item)
    {
        if (items.Count >= capacity)
        {
            return false;
        }

        items.Add(item);
        return true;
    }

    public T Get(int index)
    {
        return items[index];
    }

    public int GetCount()
    {
        return items.Count;
    }

    public bool IsFull()
    {
        return items.Count >= capacity;
    }
}
```

Konstruktor nie otrzymuje osobnego `<T>`. Parametr typu należy już do całej klasy:

```csharp
Inventory<Weapon> weapons = new Inventory<Weapon>(3);
```

### Rozmowa Maćka i Jana

> **Maciek:** Skoro klasa jest generyczna, to każda metoda też powinna zwracać `T`.
>
> **Jan:** `Get` zwraca przedmiot, więc używa `T`. Ale liczba przedmiotów nadal jest typu `int`, a odpowiedź „czy pełny?” — typu `bool`.
>
> **Maciek:** Czyli generyczność nie zastępuje zwykłych typów?
>
> **Jan:** Dokładnie. Parametru typu używamy tylko tam, gdzie operacja zależy od rodzaju przechowywanego elementu.

---

## 5. Co można zrobić z nieznanym `T`?

W ogólnej klasie `Inventory<T>` kompilator nie wie, czy `T` ma właściwość `Name`, metodę
`Use` albo jakiekolwiek elementy poza tymi dostępnymi dla każdego obiektu.

```csharp
public void ShowFirstItem()
{
    T item = items[0];

    // Niepoprawne: nie każdy możliwy T ma właściwość Name.
    // Console.WriteLine(item.Name);
}
```

Najprostsza klasa generyczna może tylko przechowywać, dodawać, usuwać i zwracać wartości.
Jeżeli ma korzystać ze wspólnych cech przedmiotów gry, musimy opisać wymaganie wobec `T`.

---

## 6. Ograniczenie `where`

W grze wszystkie przedmioty mają nazwę. Opiszemy ją w prostej klasie bazowej:

```csharp
public class GameItem
{
    public string Name { get; }

    public GameItem(string name)
    {
        Name = name;
    }
}
```

Broń i mikstura są przedmiotami gry:

```csharp
public class Weapon : GameItem
{
    public int Damage { get; }

    public Weapon(string name, int damage)
        : base(name)
    {
        Damage = damage;
    }
}
```

```csharp
public class Potion : GameItem
{
    public int Healing { get; }

    public Potion(string name, int healing)
        : base(name)
    {
        Healing = healing;
    }
}
```

Ograniczenie zapisujemy po nazwie klasy:

```csharp
public class Inventory<T> where T : GameItem
{
    private List<T> items = new List<T>();

    public void ShowItems()
    {
        for (int i = 0; i < items.Count; i++)
        {
            Console.WriteLine($"{i + 1}. {items[i].Name}");
        }
    }
}
```

`where T : GameItem` oznacza: argumentem typu może być `GameItem` albo klasa po nim
dziedzicząca. Dzięki tej informacji kompilator pozwala użyć `Name`.

```csharp
Inventory<Weapon> weapons = new Inventory<Weapon>(); // poprawnie
Inventory<Potion> potions = new Inventory<Potion>(); // poprawnie

// Błąd: string nie dziedziczy po GameItem.
// Inventory<string> names = new Inventory<string>();
```

Ograniczenie nie służy wyłącznie do blokowania typów. Przede wszystkim mówi, z jakich
elementów parametru `T` wolno korzystać wewnątrz klasy.

---

## 7. Pełny ekwipunek gry

Poniższa wersja ma ograniczoną pojemność, dodaje przedmioty, zwraca element o wskazanym
indeksie i wyświetla zawartość:

```csharp
public class Inventory<T> where T : GameItem
{
    private List<T> items;

    public int Capacity { get; }
    public int Count
    {
        get { return items.Count; }
    }

    public Inventory(int capacity)
    {
        Capacity = capacity;
        items = new List<T>();
    }

    public bool Add(T item)
    {
        if (items.Count >= Capacity)
        {
            return false;
        }

        items.Add(item);
        return true;
    }

    public T Get(int index)
    {
        return items[index];
    }

    public void ShowItems()
    {
        for (int i = 0; i < items.Count; i++)
        {
            Console.WriteLine($"{i + 1}. {items[i].Name}");
        }
    }
}
```

Użycie klasy pozostaje czytelne:

```csharp
Inventory<Weapon> weapons = new Inventory<Weapon>(2);
weapons.Add(new Weapon("Miecz strażnika", 8));
weapons.Add(new Weapon("Topór orka", 11));

Inventory<Potion> potions = new Inventory<Potion>(3);
potions.Add(new Potion("Mała mikstura", 10));

weapons.ShowItems();
potions.ShowItems();

Weapon selectedWeapon = weapons.Get(0);
Console.WriteLine($"Obrażenia: {selectedWeapon.Damage}");
```

Jedna definicja obsługuje różne rodzaje przedmiotów, ale nie miesza ich ze sobą.

---

## 8. `List<T>` jest klasą generyczną

Z `List<T>` korzystaliśmy już wcześniej:

```csharp
List<int> scores = new List<int>();
List<string> playerNames = new List<string>();
List<Enemy> enemies = new List<Enemy>();
```

Teraz zapis można odczytać precyzyjnie:

- `List<T>` jest definicją klasy generycznej,
- `List<int>` jest listą liczb całkowitych,
- `List<Enemy>` jest listą przeciwników,
- metoda `Add(T item)` przyjmuje element właściwego typu,
- odczyt z listy zwraca element właściwego typu.

Nasz `Inventory<T>` wykorzystuje `List<T>` wewnątrz, ale dodaje reguły domeny gry:
pojemność i możliwość wyświetlania nazw przedmiotów.

---

## 9. Dwa parametry typu

Klasa może mieć więcej niż jeden parametr typu. Przykładowa nagroda łączy przeciwnika
z przedmiotem, który po nim pozostaje:

```csharp
public class Reward<TEnemy, TItem>
{
    public TEnemy Enemy { get; }
    public TItem Item { get; }

    public Reward(TEnemy enemy, TItem item)
    {
        Enemy = enemy;
        Item = item;
    }
}
```

```csharp
Reward<Goblin, Weapon> reward =
    new Reward<Goblin, Weapon>(goblin, sword);
```

Nazwy `TEnemy` i `TItem` wyjaśniają rolę parametrów lepiej niż `T1` i `T2`. W prostym
ekwipunku jeden parametr wystarcza; nie dodajemy kolejnych bez konkretnej potrzeby.

---

## 10. Klasa generyczna a metoda generyczna

W klasie generycznej wybrany typ dotyczy całego obiektu:

```csharp
Inventory<Weapon> weapons = new Inventory<Weapon>(3);
```

W metodzie generycznej parametr typu dotyczy pojedynczego wywołania:

```csharp
public static void ShowValue<T>(T value)
{
    Console.WriteLine(value);
}

ShowValue<int>(10);
ShowValue<string>("Klucz do lochu");
```

W tym wykładzie głównym narzędziem jest klasa generyczna. Metoda pokazuje tylko, że
parametr typu może należeć do mniejszego fragmentu programu.

---

## 11. Najczęstsze błędy

### Pominięcie argumentu typu

```csharp
// Niepoprawnie:
// Inventory inventory = new Inventory();

Inventory<Weapon> inventory = new Inventory<Weapon>(3);
```

Kompilator musi wiedzieć, czym jest `T` dla danego obiektu.

### Mieszanie różnych typów

```csharp
Inventory<Weapon> weapons = new Inventory<Weapon>(3);
// weapons.Add(new Potion("Mikstura", 10));
```

Oddzielne typy ekwipunków są celową ochroną, a nie ograniczeniem do obejścia.

### Używanie elementów, których `T` nie gwarantuje

Bez ograniczenia kompilator nie pozwoli użyć `item.Name`. Dodaj `where T : GameItem`
tylko wtedy, gdy klasa rzeczywiście potrzebuje cech `GameItem`.

### Tworzenie klasy generycznej bez potrzeby

Jeżeli klasa zawsze opisuje wyłącznie gracza, `Player<T>` nie daje korzyści. Generyczność
jest przydatna, gdy ten sam algorytm lub struktura naprawdę działa dla kilku typów.

### Zastępowanie czytelnych klas jednym „pudełkiem”

`Inventory<T>` ma jedną odpowiedzialność: przechowuje określony rodzaj przedmiotów.
Nie powinna równocześnie prowadzić walki, zapisywać gry i sterować mapą.

---

## 12. Praca z kodem

Kod startowy znajduje się w
[`examples/11-generic-inventory-starter`](https://github.com/pjatk-prg/podstawy-programowania/tree/main/examples/11-generic-inventory-starter).
Jest działającą grą z dwiema powtarzającymi się klasami ekwipunku.

1. Porównaj `WeaponInventory` i `PotionInventory`.
2. Utwórz klasę `Inventory<T>` z listą `List<T>`.
3. Przenieś do niej konstruktor, `Add`, `Get` i `ShowItems`.
4. Zastąp dwa stare typy przez `Inventory<Weapon>` i `Inventory<Potion>`.
5. Dodaj ograniczenie `where T : GameItem`, aby `ShowItems` mogło używać `Name`.
6. Usuń klasy, które nie są już potrzebne.
7. Uruchom program i sprawdź zachowanie pełnego ekwipunku.

Kod docelowy znajduje się w
[`examples/11-generic-inventory-solution`](https://github.com/pjatk-prg/podstawy-programowania/tree/main/examples/11-generic-inventory-solution).

---

## Podsumowanie

- `T` jest parametrem typu.
- Konkretny argument typu podajemy w nawiasach ostrych, na przykład `Inventory<Weapon>`.
- Jedna klasa generyczna może obsługiwać wiele typów bez kopiowania implementacji.
- Kompilator pilnuje, jaki typ można dodać i jaki typ zostanie zwrócony.
- `T` może być typem pola, właściwości, parametru i wyniku metody.
- `where T : GameItem` ogranicza dozwolone typy i udostępnia elementy klasy bazowej.
- `List<T>` jest przykładem klasy generycznej z biblioteki .NET.
- Generyczność stosujemy wtedy, gdy ta sama struktura lub operacja ma sens dla wielu typów.

## Ściąga

```csharp
public class Inventory<T> where T : GameItem
{
    private List<T> items = new List<T>();

    public void Add(T item)
    {
        items.Add(item);
    }

    public T Get(int index)
    {
        return items[index];
    }
}

Inventory<Weapon> weapons = new Inventory<Weapon>();
weapons.Add(new Weapon("Miecz", 8));
Weapon weapon = weapons.Get(0);
```

## Pytania kontrolne

1. Co oznacza `T` w deklaracji `Inventory<T>`?
2. Czym różni się parametr typu od argumentu typu?
3. Dlaczego `Inventory<Weapon>` nie przyjmie obiektu `Potion`?
4. Jaki typ zwraca `Get` dla obiektu `Inventory<Potion>`?
5. Dlaczego w ogólnej klasie `Inventory<T>` nie można od razu użyć `item.Name`?
6. Co daje ograniczenie `where T : GameItem`?
7. Dlaczego `List<Enemy>` jest przykładem użycia klasy generycznej?
8. Kiedy dwie podobne klasy warto zastąpić jedną klasą generyczną?
