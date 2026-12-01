---
layout: material
title: "Interfejsy w C# — kontrakty i polimorfizm"
kind: lecture
week: 10
summary: "Podstawy definiowania kontraktów, implementowania interfejsów i obsługi różnych obiektów przez wspólny typ w grze DungeonRider."
published: false
content_ready: false
---

## Cel wykładu

Interfejs pozwala opisać **wymagane zachowanie** obiektu bez narzucania sposobu jego
implementacji. Nauczymy się definiować kontrakt, implementować go w różnych klasach i
korzystać z obiektów przez wspólny typ interfejsu.

Wykład jest wprowadzeniem praktycznym: interfejs ma pomóc oddzielić kod, który mówi
**co** obiekt potrafi, od kodu, który decyduje **jak** to robi.

## Zakres wykładu — 90 minut

| Część | Czas |
|---|---:|
| Problem wielu niepowiązanych klas | 10 min |
| Definicja interfejsu i kontrakt | 15 min |
| Implementowanie interfejsu | 15 min |
| Używanie obiektu przez interfejs | 15 min |
| Polimorfizm na liście obiektów | 15 min |
| Interfejsy w DungeonRider | 15 min |
| Podsumowanie i pytania kontrolne | 5 min |

## Zagadnienia do rozwinięcia

- interfejs jako kontrakt zachowania,
- deklaracja `interface` i nazewnictwo `I...`,
- implementowanie interfejsu za pomocą `: IName`,
- publiczne metody i właściwości wymagane przez kontrakt,
- typ interfejsu jako typ zmiennej i parametru,
- polimorfizm: różne klasy obsługiwane przez wspólny interfejs,
- lista `List<IInteractable>` zawierająca różne obiekty,
- interfejs a klasa: możliwości i odpowiedzialności,
- kiedy interfejs upraszcza kod, a kiedy byłby zbędnym dodatkiem.

> Nie wprowadzamy jeszcze dziedziczenia klas, klas abstrakcyjnych, generycznych
> interfejsów ani zaawansowanych implementacji jawnych.

---

# 1. Problem: czego potrzebuje kod wywołujący?

Załóżmy, że gra ma skrzynię, drzwi i przeciwnika. Każdy z tych obiektów może reagować
na próbę interakcji, ale reakcja wygląda inaczej:

```csharp
Chest chest = new Chest();
Door door = new Door();
Enemy enemy = new Enemy();

chest.Interact();
door.Interact();
enemy.Interact();
```

Kod działa, lecz jeżeli chcemy przechowywać wszystkie obiekty interaktywne w jednej
liście, pojawia się pytanie: jaki typ ma mieć ta lista? `Chest`, `Door` i `Enemy` są
różnymi klasami. Nie chcemy też pisać osobnej pętli dla każdego rodzaju obiektu.

Interfejs pozwala nazwać wspólną możliwość:

```text
Chest  ─┐
Door   ─┼─ potrafi: Interact()
Enemy  ─┘
```

Kod gry nie musi znać szczegółów każdej klasy. Wystarczy, że wie, iż obiekt spełnia
kontrakt `IInteractable`.

---

# 2. Interfejs jako kontrakt

Interfejs deklarujemy słowem `interface`. Zwyczajowo nazwa interfejsu zaczyna się od
litery `I`:

```csharp
public interface IInteractable
{
    string Name { get; }
    string Interact();
}
```

Ten zapis mówi: każdy typ, który będzie implementował `IInteractable`, musi udostępnić
`Name` oraz metodę `Interact` bez parametrów, zwracającą `string`.

Interfejs opisuje wymaganie, ale nie przechowuje tutaj stanu konkretnej skrzyni ani
drzwi i nie zawiera instrukcji, co dokładnie ma wyświetlić metoda. To pozostaje
odpowiedzialnością klasy implementującej kontrakt.

Sygnatura w interfejsie określa nazwę metody, typy i kolejność parametrów oraz typ
zwracany. Jeżeli klasa zadeklaruje `: IInteractable`, ale nie zaimplementuje wszystkich
wymaganych elementów, kompilator zgłosi błąd.

---

# 3. Implementowanie interfejsu

Klasa wskazuje implementowany interfejs po dwukropku:

```csharp
public class Chest : IInteractable
{
    private bool isOpen;

    public string Name => "Skrzynia";

    public string Interact()
    {
        if (isOpen)
            return "Skrzynia jest już otwarta.";

        isOpen = true;
        return "Otwierasz skrzynię i znajdujesz skarb.";
    }
}
```

Inna klasa może implementować ten sam kontrakt w zupełnie inny sposób:

```csharp
public class Door : IInteractable
{
    private bool isOpen;

    public string Name => "Drzwi";

    public string Interact()
    {
        isOpen = !isOpen;
        return isOpen ? "Drzwi się otwierają." : "Drzwi się zamykają.";
    }
}
```

Obie klasy mają metodę `Interact`, ale zachowują się inaczej. Interfejs nie wymusza
jednego algorytmu — wymusza jedynie możliwość wywołania metody o określonej sygnaturze.

`{ get; }` przy właściwości pozwala ją odczytać przez interfejs, ale nie wymaga
udostępnienia publicznego zapisu. Konkretna klasa może przechowywać wartość w polu,
wyliczać ją albo zwracać stałą.

---

# 4. Zmienna typu interfejsu

Obiekt klasy `Chest` możemy przypisać do zmiennej typu `IInteractable`:

```csharp
IInteractable target = new Chest();
Console.WriteLine($"{target.Name}: {target.Interact()}");
```

Zmienna `target` zna tylko kontrakt. Możemy przez nią wywołać `Name` i `Interact`, ale
nie korzystamy z elementów, których nie ma w `IInteractable`:

```csharp
// Poprawnie: element z kontraktu.
target.Interact();

// Niepoprawnie, jeżeli Open jest metodą tylko klasy Chest:
// target.Open();
```

W zapisie `IInteractable target = new Chest()` `Chest` jest rzeczywistym typem
utworzonego obiektu, a `IInteractable` typem referencji, przez którą go oglądamy.
Obiekt nadal zachowuje się jak skrzynia — tylko kod korzysta z niego przez mniejszy,
wspólny kontrakt.

To ograniczenie jest zaletą. Kod obsługujący interakcję nie musi znać klasy `Chest` i
nie zależy od jej szczegółów.

---

# 5. Polimorfizm na liście obiektów

Najważniejszą praktyczną korzyść widać przy kolekcji:

```csharp
List<IInteractable> objects = new List<IInteractable>
{
    new Chest(),
    new Door(),
    new Exit()
};

foreach (IInteractable obj in objects)
{
    Console.WriteLine($"{obj.Name}: {obj.Interact()}");
}
```

Lista ma jeden typ, ale przechowuje obiekty różnych klas. W każdej iteracji wywołanie
`Interact()` uruchamia implementację należącą do rzeczywistego obiektu.

```text
IInteractable.Interact()
        │
        ├── Chest.Interact()
        ├── Door.Interact()
        └── Exit.Interact()
```

To jest polimorfizm w praktycznym znaczeniu. Kod pętli pozostaje taki sam, nawet gdy
dodamy później `Lever` albo `Trap`. Nowa klasa implementuje interfejs, a istniejąca
pętla nie musi znać jej nazwy.

Interfejs jest również dobrym typem parametru:

```csharp
public static void ShowInteraction(IInteractable target)
{
    Console.WriteLine(target.Interact());
}

ShowInteraction(new Chest());
ShowInteraction(new Door());
```

Nie potrzebujemy osobnych przeciążeń dla każdego rodzaju obiektu, ponieważ wspólny
kontrakt wystarcza do działania metody.

---

# 6. Interfejs w DungeonRider

W grze możemy potraktować elementy reagujące na wejście gracza jako obiekty
interaktywne. Dla tej części wprowadzimy osobny, bardziej szczegółowy kontrakt.
Pozwala on przekazać obiekt `Player` do interakcji:

```csharp
public interface IPlayerInteractable
{
    string Interact(Player player);
}
```

Skrzynia może zmienić stan gracza:

```csharp
public class TreasureChest : IPlayerInteractable
{
    private bool isCollected;

    public string Interact(Player player)
    {
        if (isCollected)
            return "Skrzynia jest pusta.";

        isCollected = true;
        player.CollectTreasure();
        return "Zebrano skarb.";
    }
}
```

Drzwi mogą sprawdzić inną regułę:

```csharp
public class LockedDoor : IPlayerInteractable
{
    public string Interact(Player player)
    {
        if (!player.HasKey)
            return "Drzwi są zamknięte. Potrzebujesz klucza.";

        return "Drzwi się otwierają.";
    }
}
```

Kod gry może przechowywać oba obiekty bez sprawdzania ich konkretnych klas:

```csharp
List<IPlayerInteractable> interactables = new List<IPlayerInteractable>
{
    new TreasureChest(),
    new LockedDoor()
};

foreach (IPlayerInteractable interactable in interactables)
{
    Console.WriteLine(interactable.Interact(player));
}
```

W realnej grze lista może być filtrowana według pozycji na mapie. Ważna jest granica
odpowiedzialności: `DungeonGame` wybiera obiekt znajdujący się pod graczem, a sam
obiekt decyduje, jak przebiega jego interakcja.

> Jeżeli `Player.CollectedTreasures` ma `private set`, skrzynia nie powinna zwiększać
> tej właściwości bezpośrednio. Wtedy lepsza jest publiczna metoda `CollectTreasure()`.
> Interfejs nie znosi zasad hermetyzacji — powinien z nimi współpracować.

```csharp
public class Player
{
    public int CollectedTreasures { get; private set; }
    public bool HasKey { get; private set; }

    public void CollectTreasure()
    {
        CollectedTreasures++;
    }

    public void CollectKey()
    {
        HasKey = true;
    }
}
```

---

# 7. Interfejs a klasa

Interfejs i klasa rozwiązują różne problemy:

| Pytanie | Interfejs | Klasa |
|---|---|---|
| Co opisuje? | wymagane możliwości | stan i implementację obiektu |
| Czy tworzymy `new`? | nie | tak, jeśli jest konkretną klasą |
| Czy ma stan instancji? | nie w tym podstawowym zastosowaniu | tak |
| Czy wiele klas może go używać? | tak | każda klasa może go implementować |
| Przykład | `IInteractable` | `TreasureChest` |

Interfejs wybieramy, gdy różne, potencjalnie niepowiązane klasy mają oferować tę samą
możliwość. Klasa jest właściwym miejscem na dane i kod konkretnego obiektu.

Nie warto tworzyć interfejsu tylko dlatego, że program ma jedną klasę i jedną metodę.
Interfejs jest użyteczny, gdy daje wspólny kontrakt kilku implementacjom albo oddziela
kod korzystający z możliwości od kodu, który je realizuje.

## Jeden typ może implementować kilka interfejsów

Obiekt może mieć kilka niezależnych możliwości:

```csharp
public interface IDamageable
{
    void TakeDamage(int amount);
}

public class Enemy : IInteractable, IDamageable
{
    public string Name => "Wróg";

    public string Interact() => "Wróg warczy.";

    public void TakeDamage(int amount)
    {
        Console.WriteLine($"Wróg otrzymał {amount} obrażeń.");
    }
}
```

Interfejsy opisują małe, konkretne role, a nie całe drzewo klas.

---

# 8. Najczęstsze błędy

## Brak implementacji wymaganej metody

```csharp
public class Door : IInteractable
{
    // Błąd: brak Interact z właściwą sygnaturą.
}
```

Rozwiązanie: zaimplementuj wszystkie wymagane elementy. Sygnatura musi się zgadzać
dokładnie — `string Interact()` i `void Interact()` to różne metody.

## Próba utworzenia interfejsu

```csharp
// Niepoprawnie:
// IInteractable target = new IInteractable();
```

Interfejs opisuje kontrakt, a nie konkretny obiekt. Tworzymy klasę implementującą
interfejs, na przykład `new Chest()`.

## Zbyt konkretny typ parametru

Jeżeli metoda potrzebuje wyłącznie `Interact`, parametr powinien mieć typ
`IInteractable`, a nie `Chest`. Wtedy obsłuży także drzwi, wyjście i nowe klasy.

## Interfejs jako worek na wszystko

Nie dodawaj do `IInteractable` metod związanych tylko z jedną klasą, na przykład
`OpenInventory()` używanej wyłącznie przez skrzynię. Kontrakt powinien być mały i
zrozumiały dla wszystkich jego implementacji.

---

# 9. Ćwiczenie sprawdzające

Utwórz interfejs `ICollectible` z metodą:

```csharp
string Collect(Player player);
```

Następnie przygotuj dwie klasy:

- `Coin`, która zwiększa liczbę monet gracza,
- `Key`, która informuje o zebraniu klucza.

Na końcu umieść obiekty w `List<ICollectible>` i wywołaj `Collect` w pętli.

### Kryteria ukończenia

- [ ] Interfejs ma poprawną nazwę i sygnaturę metody.
- [ ] Obie klasy implementują interfejs.
- [ ] Każda klasa ma własną implementację `Collect`.
- [ ] Lista ma typ `List<ICollectible>`.
- [ ] Pętla działa bez sprawdzania, czy obiekt jest `Coin`, czy `Key`.
- [ ] Stan gracza zmienia się przez jego publiczną metodę, a nie przez publiczne pole.

## Pytania kontrolne

1. Co opisuje interfejs: stan obiektu czy wymagane zachowanie?
2. Co musi zrobić klasa po zapisie `: IInteractable`?
3. Dlaczego `IInteractable target = new Chest()` jest poprawne?
4. Jaką korzyść daje `List<IInteractable>`?
5. Czy interfejs można utworzyć za pomocą `new`?
6. Dlaczego metoda przyjmująca `IInteractable` jest mniej zależna od szczegółów klas?
7. Kiedy interfejs byłby zbędnym dodatkiem?
8. Jak zachować hermetyzację, gdy interakcja ma zmienić stan gracza?

## Podsumowanie

Interfejs jest kontraktem: mówi, jakie operacje obiekt udostępnia, ale nie narzuca
konkretnego algorytmu. Klasy `Chest`, `Door` i `Exit` mogą implementować ten sam
`IInteractable`, a kod gry może obsługiwać je wspólnie przez typ interfejsu.

Najważniejszy wzorzec z wykładu:

```csharp
IInteractable target = new Chest();
List<IInteractable> targets = new List<IInteractable> { new Chest(), new Door() };

foreach (IInteractable item in targets)
    Console.WriteLine(item.Interact());
```

Korzystamy ze wspólnego kontraktu, przechowujemy szczegóły w konkretnych klasach i
otrzymujemy kod łatwiejszy do rozszerzania o kolejne rodzaje obiektów.
