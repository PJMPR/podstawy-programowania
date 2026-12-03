---
layout: material
title: "Laboratorium 11 — parametry ref i out"
kind: lab
week: 11
summary: "Przekazywanie argumentów przez referencję oraz różnice między typami wartościowymi i referencyjnymi."
published: false
content_ready: false
---

## Cel laboratorium

Podczas tego laboratorium nauczysz się przekazywać argumenty do metod za pomocą słów
kluczowych `ref` i `out`. Zobaczysz również, dlaczego skutki wywołania metody zależą od
tego, czy przekazana zmienna przechowuje wartość, czy referencję do obiektu.

Po laboratorium potrafisz:

- wyjaśnić, jak domyślnie przekazywane są argumenty w C#,
- zastosować `ref`, gdy metoda ma odczytać i zmienić istniejącą zmienną,
- zastosować `out`, gdy metoda ma przekazać dodatkowy wynik,
- odróżnić zmianę obiektu od zmiany zmiennej wskazującej na obiekt,
- przewidzieć rezultat wywołania metody dla typu wartościowego i referencyjnego.

---

# Wprowadzenie teoretyczne — `ref` i `out` w metodach C#

## 1. Co metoda otrzymuje bez `ref` i `out`?

W C# argumenty są domyślnie przekazywane **przez wartość**. Parametr metody otrzymuje
kopię zawartości zmiennej użytej podczas wywołania.

Dla typu wartościowego, na przykład `int`, kopiowana jest sama liczba:

```csharp
void AddPoint(int score)
{
    score++;
}

int playerScore = 10;
AddPoint(playerScore);

Console.WriteLine(playerScore); // 10
```

Parametr `score` jest osobną zmienną lokalną. Metoda zwiększa jego wartość, ale nie zmienia
zmiennej `playerScore` znajdującej się poza metodą.

```text
playerScore: 10  ──kopia──>  score: 10
                              score: 11

po zakończeniu metody playerScore nadal ma wartość 10
```

Jeśli metoda ma tylko obliczyć nową wartość, najczęściej najczytelniej jest ją zwrócić:

```csharp
int AddPoint(int score)
{
    return score + 1;
}

playerScore = AddPoint(playerScore);
```

`ref` i `out` stosujemy wtedy, gdy sygnatura metody ma informować, że metoda pracuje
bezpośrednio na zmiennej przekazanej przez kod wywołujący.

## 2. Parametr `ref` — praca na istniejącej zmiennej

Słowo kluczowe `ref` pozwala metodzie odczytać i zmienić zmienną należącą do kodu
wywołującego. Metoda uzyskuje dostęp do tej samej zmiennej zamiast do niezależnej kopii.

`ref` zapisujemy zarówno w deklaracji metody, jak i podczas jej wywołania:

```csharp
void AddPoint(ref int score)
{
    score++;
}

int playerScore = 10;
AddPoint(ref playerScore);

Console.WriteLine(playerScore); // 11
```

Zapis `ref` przy wywołaniu jest celowo widoczny. Osoba czytająca kod od razu wie, że metoda
może zmienić zmienną `playerScore`.

### Zmienna przekazywana przez `ref` musi mieć wartość

Metoda może odczytać parametr `ref` jeszcze przed jego zmianą. Z tego powodu argument musi
zostać wcześniej zainicjalizowany:

```csharp
void Double(ref int number)
{
    number *= 2;
}

int value = 7;
Double(ref value);

Console.WriteLine(value); // 14
```

Poniższy kod się nie skompiluje:

```csharp
int value;
// Double(ref value); // błąd: value nie ma jeszcze wartości
```

### Kilka parametrów `ref`

Metoda może zmienić więcej niż jedną zmienną. Klasycznym przykładem jest zamiana wartości:

```csharp
void Swap(ref int first, ref int second)
{
    int temporary = first;
    first = second;
    second = temporary;
}

int left = 3;
int right = 8;

Swap(ref left, ref right);

Console.WriteLine(left);  // 8
Console.WriteLine(right); // 3
```

Bez `ref` metoda zamieniłaby wyłącznie lokalne kopie, a `left` i `right` pozostałyby bez
zmian.

## 3. Parametr `out` — przekazanie wyniku z metody

Parametr `out` służy do przekazania wartości **z metody do kodu wywołującego**. Zmienna
przekazywana jako argument nie musi mieć wcześniejszej wartości, ale metoda musi przypisać
wartość do parametru `out` przed zakończeniem.

```csharp
void GetStartingPosition(out int x, out int y)
{
    x = 2;
    y = 5;
}

int playerX;
int playerY;

GetStartingPosition(out playerX, out playerY);
Console.WriteLine($"Pozycja: ({playerX}, {playerY})");
```

`out` również zapisujemy w dwóch miejscach: w deklaracji metody i przy jej wywołaniu.
Zmienne można zadeklarować bezpośrednio podczas wywołania:

```csharp
GetStartingPosition(out int playerX, out int playerY);
Console.WriteLine($"Pozycja: ({playerX}, {playerY})");
```

### `out` w metodach typu `Try...`

W bibliotece .NET często spotkasz metody, których nazwa zaczyna się od `Try`. Zwracają one
`bool` informujący, czy operacja się udała, a właściwy wynik przekazują przez `out`.

```csharp
Console.Write("Podaj liczbę punktów: ");
string? text = Console.ReadLine();

if (int.TryParse(text, out int score))
{
    Console.WriteLine($"Wczytano: {score}");
}
else
{
    Console.WriteLine("To nie jest poprawna liczba całkowita.");
}
```

Wartość zwracana przez `TryParse` informuje o powodzeniu, a parametr `score` przechowuje
wynik konwersji. Po wywołaniu zmienna `score` jest przypisana niezależnie od wyniku metody.

Własna metoda może korzystać z tego samego wzorca:

```csharp
bool TryDivide(int dividend, int divisor, out int result)
{
    if (divisor == 0)
    {
        result = 0;
        return false;
    }

    result = dividend / divisor;
    return true;
}
```

Każda ścieżka kończąca metodę przypisuje wartość do `result`. Bez przypisania w gałęzi
obsługującej dzielenie przez zero kod nie skompilowałby się.

## 4. Najważniejsza różnica między `ref` i `out`

Oba słowa kluczowe przekazują zmienną przez referencję, ale opisują inny zamiar metody.

| Pytanie | `ref` | `out` |
|---|---|---|
| Czy argument musi mieć wartość przed wywołaniem? | tak | nie |
| Czy metoda może od razu odczytać parametr? | tak | nie, najpierw musi go przypisać |
| Czy metoda musi przypisać wartość przed zakończeniem? | nie | tak |
| Typowy cel | modyfikacja istniejącej wartości | przekazanie dodatkowego wyniku |
| Przykład | `Swap(ref a, ref b)` | `int.TryParse(text, out number)` |

Praktyczna reguła:

- użyj `ref`, gdy metoda ma pracować na **już istniejącej wartości**,
- użyj `out`, gdy zmienna ma otrzymać **wynik wytworzony przez metodę**.

## 5. Typ wartościowy a typ referencyjny

Podział na typy wartościowe i referencyjne określa, co znajduje się w zmiennej i co zostaje
skopiowane podczas zwykłego przekazania argumentu.

### Typ wartościowy

Zmienna typu wartościowego przechowuje bezpośrednio swoją wartość. Do tej grupy należą
między innymi typy liczbowe, `bool`, `char`, typy wyliczeniowe `enum` i struktury `struct`.

```csharp
int first = 10;
int second = first;

second = 25;

Console.WriteLine(first);  // 10
Console.WriteLine(second); // 25
```

`second` otrzymuje kopię liczby. Późniejsza zmiana jednej zmiennej nie wpływa na drugą.

### Typ referencyjny

Zmienna typu referencyjnego przechowuje referencję wskazującą na obiekt. Do typów
referencyjnych należą między innymi klasy, tablice, delegaty i `string`.

```csharp
class Player
{
    public int Health { get; set; }
}

Player first = new Player { Health = 100 };
Player second = first;

second.Health = 60;

Console.WriteLine(first.Health);  // 60
Console.WriteLine(second.Health); // 60
```

Skopiowana została referencja, a nie cały obiekt. Obie zmienne wskazują na tego samego
gracza.

```text
first  ──────┐
             ├──> obiekt Player { Health = 60 }
second ──────┘
```

<aside class="material-callout callout-note">
<strong>Typ prosty a typ wartościowy</strong>
<p>Określenie „typ prosty” bywa używane potocznie dla liczb, <code>bool</code> i <code>char</code>. Precyzyjny termin w C# to <strong>typ wartościowy</strong>. Nie każdy typ wartościowy jest prosty — własna struktura <code>struct</code> także jest typem wartościowym.</p>
</aside>

## 6. Typ referencyjny bez `ref`

Argument typu referencyjnego bez słowa `ref` nadal jest przekazywany **przez wartość**.
Kopiowana jest jednak referencja do obiektu, a nie sam obiekt.

Dlatego metoda może zmienić stan obiektu bez użycia `ref`:

```csharp
void TakeDamage(Player player, int damage)
{
    player.Health -= damage;
}

Player hero = new Player { Health = 100 };
TakeDamage(hero, 30);

Console.WriteLine(hero.Health); // 70
```

Parametr `player` i zmienna `hero` zawierają dwie kopie tej samej referencji. Zmiana
`player.Health` dotyczy wspólnego obiektu, dlatego jest widoczna po zakończeniu metody.

Metoda bez `ref` nie może natomiast podmienić zmiennej `hero`, aby wskazywała na inny obiekt:

```csharp
void ReplacePlayer(Player player)
{
    player = new Player { Health = 200 };
}

Player hero = new Player { Health = 100 };
ReplacePlayer(hero);

Console.WriteLine(hero.Health); // 100
```

Przypisanie zmienia tylko lokalną kopię referencji przechowywaną w parametrze `player`.
Zmienna `hero` nadal wskazuje na pierwszy obiekt.

## 7. Typ referencyjny z `ref`

Jeżeli metoda ma zmienić samą zmienną referencyjną, czyli sprawić, aby wskazywała na inny
obiekt, parametr musi otrzymać modyfikator `ref`:

```csharp
void ReplacePlayer(ref Player player)
{
    player = new Player { Health = 200 };
}

Player hero = new Player { Health = 100 };
ReplacePlayer(ref hero);

Console.WriteLine(hero.Health); // 200
```

| Operacja w metodzie | Czy wymaga `ref`? | Co zostaje zmienione? |
|---|---|---|
| `player.Health = 50` | nie | stan obiektu |
| `player = new Player()` | tak, jeśli zmiana ma być widoczna poza metodą | zmienna wskazująca na obiekt |

`ref` nie jest wymagane tylko dlatego, że parametr ma typ referencyjny. Jest potrzebne,
gdy metoda ma zmienić zawartość samej zmiennej przekazanej jako argument.

## 8. `out` i typ referencyjny

Parametr `out` może mieć zarówno typ wartościowy, jak i referencyjny. Metoda może w ten
sposób utworzyć obiekt i przekazać jego referencję do kodu wywołującego:

```csharp
bool TryCreatePlayer(string? name, out Player? player)
{
    if (string.IsNullOrWhiteSpace(name))
    {
        player = null;
        return false;
    }

    player = new Player { Health = 100 };
    return true;
}
```

Metoda musi przypisać parametr `player` na każdej ścieżce — albo referencję do nowego
obiektu, albo `null`.

## 9. Porównanie wszystkich przypadków

| Rodzaj parametru | Co otrzymuje metoda? | Czy zmiana jest widoczna poza metodą? |
|---|---|---|
| typ wartościowy bez `ref` | kopię wartości | nie |
| typ wartościowy z `ref` | dostęp do zmiennej wywołującego | tak |
| typ wartościowy z `out` | miejsce na wynik | tak, metoda musi przypisać wynik |
| typ referencyjny bez `ref` | kopię referencji | zmiana obiektu: tak; podmiana referencji: nie |
| typ referencyjny z `ref` | dostęp do zmiennej przechowującej referencję | tak, również podmiana obiektu |
| typ referencyjny z `out` | miejsce na wynikową referencję | tak, metoda musi ją przypisać |

## 10. Kiedy nie używać `ref` i `out`?

Możliwość zmiany argumentu nie oznacza, że każda metoda powinna z niej korzystać. Zwykła
wartość zwracana jest często prostsza:

```csharp
int Heal(int health, int amount)
{
    return health + amount;
}

health = Heal(health, 20);
```

Rozważ `ref` lub `out`, gdy:

- metoda z założenia modyfikuje kilka istniejących zmiennych,
- potrzebujesz zwrócić informację o powodzeniu i dodatkowy wynik,
- realizujesz czytelny wzorzec `Try...`,
- zmiana zmiennej wywołującego jest istotną częścią działania metody.

Nie używaj ich tylko po to, aby uniknąć jednej instrukcji przypisania. Metoda zmieniająca
argument ma efekt uboczny, który powinien być uzasadniony i widoczny w jej sposobie użycia.

## Typowe błędy

### Brak `ref` albo `out` przy wywołaniu

```csharp
int score = 10;
// AddPoint(score); // błąd: parametr metody jest oznaczony jako ref
AddPoint(ref score);
```

Modyfikator musi występować po obu stronach: w deklaracji metody i w wywołaniu.

### Przekazanie niezainicjalizowanej zmiennej przez `ref`

```csharp
int number;
// Double(ref number); // błąd
```

`ref` pozwala czytać dotychczasową wartość, więc zmienna musi ją wcześniej otrzymać.

### Brak przypisania parametru `out`

```csharp
bool TryGetReward(bool won, out int gold)
{
    if (!won)
    {
        gold = 0;
        return false;
    }

    gold = 25;
    return true;
}
```

Każda możliwa ścieżka zakończenia metody musi przypisać parametr `out`.

### Dodawanie `ref` do każdego parametru klasy

```csharp
void TakeDamage(Player player, int damage)
{
    player.Health -= damage;
}
```

Do zmiany właściwości obiektu `ref` nie jest potrzebne. Byłoby potrzebne dopiero wtedy,
gdy metoda miałaby podmienić zmienną `player` po stronie wywołującego.

## Krótkie sprawdzenie

1. Dlaczego zwykła metoda `AddPoint(int score)` nie zmienia zmiennej przekazanej jako argument?
2. Dlaczego argument przekazywany przez `ref` musi być wcześniej zainicjalizowany?
3. Jakiego przypisania kompilator wymaga od metody z parametrem `out`?
4. Co zwraca `int.TryParse`, a co przekazuje przez parametr `out`?
5. Dlaczego zmiana właściwości obiektu jest widoczna bez użycia `ref`?
6. Dlaczego przypisanie `player = new Player()` bez `ref` nie podmienia zmiennej wywołującego?
7. Kiedy zwykły `return` będzie czytelniejszy od parametru `ref`?

## Podsumowanie

- Bez modyfikatora argument jest przekazywany przez wartość.
- `ref` udostępnia metodzie istniejącą, wcześniej zainicjalizowaną zmienną.
- `out` służy do przekazania wyniku i wymaga przypisania wartości w metodzie.
- Dla typu wartościowego kopiowana jest wartość.
- Dla typu referencyjnego kopiowana jest referencja do obiektu.
- Stan obiektu można zmienić bez `ref`, ale podmiana zmiennej wskazującej na obiekt wymaga
  `ref` albo `out`.
- `ref` i `out` warto stosować wtedy, gdy jasno opisują sposób przepływu danych w metodzie.

---

# Zadania laboratoryjne

Treść zadań zostanie uzupełniona w kolejnym etapie przygotowania laboratorium.
