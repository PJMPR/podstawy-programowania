---
layout: material
title: "Wyrażenia lambda w C# — przekazywanie zachowania jako danych"
kind: lecture
week: 12
summary: "Zrozumienie wyrażeń lambda, delegatów i metod przekazujących zachowanie na przykładach bez lambd oraz z lambdami."
published: false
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

## Zakres wykładu — 90 minut

| Część | Czas |
|---|---:|
| Problem: zmienne dane i zmienne zachowanie | 10 min |
| Delegat jako typ opisujący metodę | 15 min |
| Pierwsza lambda krok po kroku | 15 min |
| `Action`, `Func` i `Predicate` | 15 min |
| Kolekcje: filtrowanie, sortowanie i wyszukiwanie | 20 min |
| Lambdy w programie gry i najczęstsze pułapki | 10 min |
| Podsumowanie | 5 min |

## Zagadnienia do rozwinięcia

- metoda jako opis czynności,
- delegat jako zmienna przechowująca odwołanie do metody,
- wyrażenie lambda jako zapis funkcji bez osobnej nazwy,
- składnia parametrów i operator `=>`,
- zgodność typów zamiast „magii” lambd,
- `Action`, `Func<TResult>` i `Predicate<T>`,
- przekazywanie reguł do metod,
- `List<T>.Find`, `FindAll`, `Sort` i `ForEach`,
- lambdy w LINQ jako kolejny krok,
- zmienne przechwytywane przez lambdę i czytelność kodu.

> Wykład używa lambd przede wszystkim do pokazania przekazywania zachowania. LINQ
> pojawia się jako praktyczne zastosowanie, ale nie jest celem samym w sobie.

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

## 8. LINQ: ten sam pomysł w większej liczbie operacji

Po dodaniu `using System.Linq;` możemy używać metod LINQ. One również przyjmują
delegaty, najczęściej zapisane jako lambdy.

### Filtrowanie bez LINQ

```csharp
List<Item> expensiveItems = new List<Item>();

for (int i = 0; i < items.Count; i++)
{
    if (items[i].Price >= 100)
    {
        expensiveItems.Add(items[i]);
    }
}
```

### Filtrowanie z LINQ i lambdą

```csharp
List<Item> expensiveItems = items
    .Where(item => item.Price >= 100)
    .ToList();
```

`Where` opisuje, które elementy zostawić, a `ToList` tworzy z wyniku nową listę.

### Wybieranie konkretnych wartości

Bez LINQ:

```csharp
List<string> names = new List<string>();

for (int i = 0; i < items.Count; i++)
{
    names.Add(items[i].Name);
}
```

Z LINQ:

```csharp
List<string> names = items
    .Select(item => item.Name)
    .ToList();
```

`Select` zamienia każdy element na inną wartość. Lambda opisuje sposób tej zamiany.

### Łączenie operacji

```csharp
List<string> namesOfExpensiveItems = items
    .Where(item => item.Price >= 100)
    .OrderBy(item => item.Name)
    .Select(item => item.Name)
    .ToList();
```

Czytamy ten kod jako opis procesu:

1. wybierz drogie przedmioty,
2. uporządkuj je po nazwie,
3. pobierz same nazwy,
4. utwórz listę wynikową.

Nie oznacza to, że każdą pętlę należy zastąpić LINQ. Przy prostym kodzie pętla może
być bardziej zrozumiała. Lambda i LINQ są pomocą wtedy, gdy opis operacji staje się
czytelniejszy niż ręczne zarządzanie indeksami i listą wynikową.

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

## 10. Zmienne przechwytywane przez lambdę

Lambda może korzystać ze zmiennej znajdującej się poza jej parametrami:

```csharp
int maximumPrice = 100;

List<Item> affordableItems = items
    .Where(item => item.Price <= maximumPrice)
    .ToList();
```

Lambda „widzi” `maximumPrice`, mimo że nie otrzymuje go jako parametru. Nazywamy to
**przechwyceniem zmiennej**.

Jest to wygodne, gdy reguła zależy od danych bieżącej sytuacji gry:

```csharp
int playerGold = 75;

List<Item> buyableItems = items
    .Where(item => item.Price <= playerGold)
    .ToList();
```

Trzeba jednak pamiętać, że lambda przechwytuje zmienną, a nie tylko jej chwilową kopię.
Jeżeli zmienna zmieni się przed wykonaniem lambdy, wynik może być inny niż oczekiwany.
Dlatego warto unikać skomplikowanych lambd zależnych od wielu zmiennych i dla większej
logiki utworzyć zwykłą, nazwaną metodę.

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
items.Where(item => item.Price > 100 && item.Name.Length > 5 && item.Name[0] != 'X');
```

Jeśli warunek ma własne pojęcie w domenie gry, warto nadać mu nazwę:

```csharp
public static bool IsValuableLoot(Item item)
{
    return item.Price > 100
        && item.Name.Length > 5
        && item.Name[0] != 'X';
}

List<Item> valuableLoot = items.Where(IsValuableLoot).ToList();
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
8. Wersję filtrowania z pętlą przepisz na `Where(...).ToList()`.
9. Dodaj akcję `RunAction(string, Action)` i użyj jej dla ataku oraz leczenia.
10. Przenieś długą regułę filtrowania z lambdy do nazwanej metody i porównaj czytelność.

## Podsumowanie

- Lambda jest krótkim zapisem funkcji, a nie specjalnym typem danych.
- Lambda musi pasować do oczekiwanego delegata.
- Delegat opisuje parametry i wynik metody oraz pozwala przekazać zachowanie jako argument.
- `Action` służy do działań bez wyniku, `Func` do funkcji zwracających wynik, a `Predicate`
  do warunków zwracających `bool`.
- Metoda może przechowywać stały algorytm i otrzymywać zmienną regułę z zewnątrz.
- `Find`, `FindAll`, `Sort`, `Where`, `Select` i `ForEach` przyjmują zachowanie, często
  zapisane jako lambda.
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

// Kolekcje
List<Item> result = items
    .Where(item => item.Price >= 100)
    .OrderBy(item => item.Name)
    .ToList();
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
12. Dlaczego nie każdą pętlę należy automatycznie zamieniać na LINQ?
