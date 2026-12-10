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
<strong>Nowy, mały projekt</strong>
<p>Nie rozwijamy tutaj DungeonRider. Zaczynamy od niezależnego projektu <strong>Arena Bohaterów</strong>, aby skupić się wyłącznie na interfejsach i podstawach dziedziczenia. Kod startowy znajduje się w <code>examples/12-hero-arena-starter</code>, a docelowy w <code>examples/12-hero-arena-solution</code>.</p>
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

<aside class="material-callout callout-note">
<strong>Ograniczenia</strong>
<p>Używaj zwykłych klas, interfejsów, list, pętli, metod i instrukcji warunkowych. Bez LINQ, lambd, delegatów, <code>record</code>, generycznych interfejsów i rozbudowanych hierarchii.</p>
</aside>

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

## `base`, `virtual` i `override`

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

| Potrzeba | Klasa bazowa | Interfejs |
|---|---|---|
| wspólna nazwa i zdrowie | tak | nie |
| gotowa implementacja `TakeDamage` | tak | nie |
| kontrakt „potrafi atakować” | może realizować | tak |
| kilka niezależnych możliwości | jedna klasa bazowa | wiele interfejsów |

Nie zastępujemy interfejsów dziedziczeniem. Oba mechanizmy rozwiązują inne problemy.

### Krótkie sprawdzenie

1. Dlaczego `Hero` może dziedziczyć po `GameCharacter`?
2. Czy mikstura powinna dziedziczyć po `GameCharacter`?
3. Co robi `base(name, health)`?
4. Czym różnią się `: GameCharacter` i `: IAttacker`?
5. Po co stosujemy `override`?

---

# Część 1. Punkt wyjścia — mała działająca walka

## Starter

```powershell
dotnet build .\examples\12-hero-arena-starter\HeroArena.csproj
dotnet run --project .\examples\12-hero-arena-starter\HeroArena.csproj
```

Starter zawiera jedną walkę bohatera ze szlamem. Klasy `Hero` i `Slime` są niezależne, ale
powtarzają `Name`, `Health`, `IsAlive` i `TakeDamage`. Kod działa — zmieniamy jego budowę,
a nie zasady gry.

```text
12-hero-arena-starter/
├── Program.cs
├── Battle.cs
├── IAttacker.cs
├── IDamageable.cs
├── Hero.cs
└── Slime.cs
```

Czytaj pliki w kolejności: `Program.cs`, `Battle.cs`, interfejsy, `Hero`, `Slime`.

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
<p><strong>Miejsce zmiany:</strong> nowy <code>GameCharacter.cs</code>, klasy <code>Hero</code> i <code>Slime</code>.</p>
<p><strong>Problem:</strong> obie klasy przechowują i zmieniają ten sam podstawowy stan.</p>
<p><strong>Cel:</strong> przenieść <code>Name</code>, <code>Health</code>, <code>IsAlive</code> i <code>TakeDamage</code> do klasy bazowej.</p>
<p><strong>Kontrola:</strong> nie ma kopii tych elementów, a program nadal działa.</p>
</div>

Utwórz `GameCharacter`, który implementuje `IDamageable`. `TakeDamage` ma ignorować wartości
ujemne i nie pozwalać, aby zdrowie spadło poniżej zera. Następnie zmień nagłówki:

```csharp
public class Hero : GameCharacter, IAttacker
public class Slime : GameCharacter, IAttacker
```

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

Konstruktory przyjmują nazwę, zdrowie i siłę ataku. Użyj listy inicjalizacyjnej:

```csharp
public Hero(string name, int health, int attackPower) : base(name, health)
{
    AttackPower = attackPower;
}
```

Nie deklaruj ponownie `Name` ani `Health` w klasach pochodnych.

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

Niech `GameCharacter` implementuje `IAttacker` i udostępnia `public virtual int Attack()`.
W `Hero` i `Slime` użyj `override`. Zmień `Battle.Fight`, aby oba parametry miały typ
`GameCharacter`.

### Szybki eksperyment

Zamień kolejność argumentów `Battle.Fight`. Pierwszy powinien zaatakować szlam.

### Kryteria ukończenia

- [ ] `GameCharacter` implementuje `IAttacker` i `IDamageable`.
- [ ] Bazowy `Attack()` jest `virtual`.
- [ ] Klasy pochodne używają `override`.
- [ ] `Battle.Fight` nie wymienia `Hero` ani `Slime`.

---

# Część 3. Zadania 4–6 — samodzielnie na zajęciach

## Zadanie 4 — nowy przeciwnik `Skeleton`

Dodaj `Skeleton` dziedziczący po `GameCharacter`. Konstruktor używa `base`, a `Attack()` jest
przesłonięty. Jeżeli bohater pokonał szlam, walczy ze szkieletem.

### Szybki eksperyment

Przekaż szkielet do istniejącego `Battle.Fight` bez zmiany tej metody.

### Kryteria ukończenia

- [ ] Klasa dziedziczy po `GameCharacter`.
- [ ] Konstruktor używa `base`.
- [ ] Atak używa `override`.
- [ ] Pętla walki nie sprawdza klasy przeciwnika.

## Zadanie 5 — leczenie przez `IHealable`

Utwórz `IHealable` z `Heal(int amount)`. Tylko `Hero` implementuje ten interfejs. Dodaj
`MaximumHealth`; leczenie nie może przekroczyć maksimum. Pomiędzy walkami ulecz bohatera o
`5` przez zmienną typu `IHealable`.

### Szybki eksperyment

Ulecz bohatera o `100` i o `-5`. Pierwsza próba kończy się na maksimum, druga nic nie zmienia.

### Kryteria ukończenia

- [ ] Interfejs opisuje tylko leczenie.
- [ ] Implementuje go bohater, nie przeciwnicy.
- [ ] Leczenie respektuje zakres od bieżącego zdrowia do maksimum.

## Zadanie 6 — lista przeciwników

Utwórz `List<GameCharacter>` ze szlamem i szkieletem. Jedna pętla `foreach` wywołuje walki,
leczy bohatera po wygranej i przerywa turniej po jego porażce.

### Szybki eksperyment

Dodaj drugi szlam o innych parametrach bez dodawania nowej pętli.

### Kryteria ukończenia

- [ ] Lista ma typ `List<GameCharacter>`.
- [ ] Zawiera różne klasy pochodne.
- [ ] Jedna pętla obsługuje turniej.
- [ ] Nie używa `is`, rzutowania ani sprawdzania nazw klas.

---

# Część 4. Zadania 7–10 — praca domowa

## Zadanie 7 — mikstura i `IUsable`

Utwórz `IUsable` z `string Use(Hero hero)` oraz jednorazową `HealthPotion`. Mikstura nie
dziedziczy po `GameCharacter`, bo nie jest postacią.

### Szybki eksperyment

Użyj tego samego obiektu dwa razy. Drugie użycie nie może ponownie uleczyć.

### Kryteria ukończenia

- [ ] Mikstura implementuje `IUsable`.
- [ ] Nie dziedziczy po postaci.
- [ ] Leczy przez metodę bohatera i działa raz.

## Zadanie 8 — atak specjalny bohatera

Co trzeci atak bohatera zadaje podwójne obrażenia. Reguła ma znaleźć się w przesłoniętej
metodzie `Attack()`, bez zmian w `Battle.Fight`.

### Szybki eksperyment

Wykonaj sześć ataków. Dokładnie trzeci i szósty wynik powinny być podwojone.

### Kryteria ukończenia

- [ ] Bohater liczy ataki.
- [ ] Co trzeci jest silniejszy.
- [ ] Pętla walki nie zna tej reguły.

## Zadanie 9 — opancerzony ork i `IArmored`

Utwórz `IArmored` z `Armor` i klasę `ArmoredOrc : GameCharacter, IArmored`. Oznacz bazowe
`TakeDamage` jako `virtual` i przesłoń je. Pancerz zmniejsza dodatnie obrażenia, ale cios zadaje
co najmniej `1`.

### Szybki eksperyment

Zaakuj orka siłą mniejszą, równą i większą od pancerza.

### Kryteria ukończenia

- [ ] Ork dziedziczy wspólny stan.
- [ ] Pancerz opisuje osobny interfejs.
- [ ] `TakeDamage` używa `override`.
- [ ] `Battle.Fight` nie ma specjalnego przypadku dla orka.

## Zadanie 10 — losowa drużyna i wynik

Zbuduj listę trzech losowo wybranych przeciwników: szlamów, szkieletów lub orków. Po turnieju
wypisz liczbę pokonanych przeciwników i wynik. Użyj pętli oraz `Random.Shared.Next`, bez LINQ.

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

- projekt po zadaniach 1–6,
- `GameCharacter`, `Hero`, `Slime` i `Skeleton`,
- `IAttacker`, `IDamageable` i `IHealable`,
- jedną pętlę turnieju pracującą na `List<GameCharacter>`,
- odpowiedź: „Dlaczego potrzebujemy jednocześnie klasy bazowej i interfejsów?”.

Zadania 7–10 są pracą domową. Kompletna wersja znajduje się w
`examples/12-hero-arena-solution`.

## Podsumowanie

Interfejsy opisują możliwości obiektów, a dziedziczenie współdzieli podstawowy stan i kod
postaci. Dzięki `virtual` i `override` jedna pętla walki obsługuje różne zachowania bez
sprawdzania konkretnych klas.
