# 🎮 Projekt zaliczeniowy – Podstawy Programowania

Celem projektu jest samodzielne zaprojektowanie i zaimplementowanie gry konsolowej w języku C# z wykorzystaniem mechanizmów języka poznanych podczas zajęć.

Ten sam projekt realizowany jest również w ramach przedmiotu **Warsztat Programisty**, jednak każdy z przedmiotów posiada niezależne kryteria oceniania.

## Wymagania podstawowe

Niezależnie od oceny, na którą realizowany jest projekt, musi on zawierać:

- Grę konsolową zaimplementowaną w języku C# i środowisku .NET.
- Kompletną i działającą mechanikę rozgrywki.
- Określone zasady rozpoczęcia, przebiegu i zakończenia rozgrywki.
- Wykorzystanie klas, obiektów i metod.
- Wykorzystanie kolekcji do przechowywania danych.
- Logiczny podział kodu na klasy i pliki.
- Interakcję z użytkownikiem za pośrednictwem konsoli.
- Kod źródłowy umieszczony w udostępnionym repozytorium.
- Dokumentację projektu w pliku `README.md`, przygotowaną zgodnie z udostępnionym szablonem.

Student może wybrać jeden z zaproponowanych tematów lub zaproponować własną grę po uzgodnieniu tematu z prowadzącym.

## 🎓 Kryteria oceniania

Kryteria mają charakter kumulatywny. Oznacza to, że uzyskanie wyższej oceny wymaga również spełnienia wszystkich kryteriów przewidzianych dla ocen niższych.

### Ocena 3.0 (dostateczny)

- Spełnienie wszystkich wymagań podstawowych.
- Poprawne wykorzystanie zmiennych i typów danych.
- Wykorzystanie instrukcji warunkowych i pętli.
- Wykorzystanie metod wraz z parametrami i wartościami zwracanymi.
- Wykorzystanie klas i obiektów.
- Wykorzystanie kolekcji do przechowywania danych związanych z rozgrywką.

### Ocena 3.5 (dostateczny plus)

- Spełnienie wymagań na ocenę 3.0.
- Poprawne wykorzystanie enkapsulacji.
- Wykorzystanie konstruktorów i właściwości (`properties`).
- Odpowiednie zastosowanie modyfikatorów dostępu.
- Walidacja danych wprowadzanych przez użytkownika.

### Ocena 4.0 (dobry)

- Spełnienie wymagań na ocenę 3.5.
- Podział rozwiązania (`Solution`) na minimum dwa projekty:
  - projekt aplikacji konsolowej,
  - projekt biblioteki klas.
- Poprawne zdefiniowanie zależności pomiędzy projektami.
- Oddzielenie logiki rozgrywki od obsługi interfejsu konsolowego.
- Wykorzystanie minimum jednego dodatkowego mechanizmu języka C# z przedstawionej poniżej listy.

### Ocena 4.5 (dobry plus)

- Spełnienie wymagań na ocenę 4.0.
- Wykorzystanie minimum dwóch dodatkowych mechanizmów języka C#.
- Ograniczenie powtarzającego się kodu.
- Wydzielenie powtarzalnych operacji do odpowiednich metod lub klas.
- Czytelny podział odpowiedzialności pomiędzy klasami.

### Ocena 5.0 (bardzo dobry)

- Spełnienie wymagań na ocenę 4.5.
- Wykorzystanie minimum trzech dodatkowych mechanizmów języka C#.
- Obsługa sytuacji wyjątkowych z wykorzystaniem mechanizmów obsługi wyjątków.
- Poprawne działanie programu w przypadkach brzegowych.
- Spójne i uzasadnione wykorzystanie poznanych mechanizmów języka C#.

## 🧩 Dodatkowe mechanizmy języka C#

Student samodzielnie wybiera mechanizmy odpowiednie dla realizowanego projektu:

- Interfejsy i polimorfizm.
- Dziedziczenie i klasy abstrakcyjne.
- Własne klasy lub metody generyczne.
- Delegaty i wyrażenia lambda.
- Zdarzenia (`events`).
- LINQ.
- Własne metody rozszerzające (`extension methods`).

Wykorzystane mechanizmy muszą mieć uzasadnienie wynikające z funkcjonalności lub struktury programu. Nie powinny być implementowane wyłącznie w celu spełnienia kryteriów oceniania.

Każdy punkt powyższej listy traktowany jest jako jeden dodatkowy mechanizm.

## 📊 Zestawienie wymagań

| Kryterium | 3.0 | 3.5 | 4.0 | 4.5 | 5.0 |
|---|:---:|:---:|:---:|:---:|:---:|
| Działająca gra konsolowa | ✔️ | ✔️ | ✔️ | ✔️ | ✔️ |
| Zmienne, typy danych, instrukcje warunkowe i pętle | ✔️ | ✔️ | ✔️ | ✔️ | ✔️ |
| Klasy i obiekty | ✔️ | ✔️ | ✔️ | ✔️ | ✔️ |
| Metody | ✔️ | ✔️ | ✔️ | ✔️ | ✔️ |
| Kolekcje | ✔️ | ✔️ | ✔️ | ✔️ | ✔️ |
| Dokumentacja README.md | ✔️ | ✔️ | ✔️ | ✔️ | ✔️ |
| Enkapsulacja | — | ✔️ | ✔️ | ✔️ | ✔️ |
| Konstruktory i właściwości | — | ✔️ | ✔️ | ✔️ | ✔️ |
| Walidacja danych | — | ✔️ | ✔️ | ✔️ | ✔️ |
| Minimalna liczba projektów .NET | 1 | 1 | 2 | 2 | 2 |
| Oddzielenie logiki od interfejsu | — | — | ✔️ | ✔️ | ✔️ |
| Dodatkowe mechanizmy C# | 0 | 0 | 1 | 2 | 3 |
| Ograniczenie powtarzającego się kodu | — | — | — | ✔️ | ✔️ |
| Podział odpowiedzialności klas | — | — | — | ✔️ | ✔️ |
| Obsługa wyjątków | — | — | — | — | ✔️ |
| Obsługa przypadków brzegowych | — | — | — | — | ✔️ |

Wszystkie podane wartości liczbowe oznaczają wymagane minimum.

## 📝 Dokumentacja projektu

Dokumentacja musi zostać przygotowana w pliku **README.md** na podstawie udostępnionego szablonu.

Powinna zawierać:

- Nazwę i opis projektu.
- Zasady rozgrywki.
- Opis zaimplementowanych funkcjonalności.
- Zrzuty ekranu przedstawiające działanie gry.
- Opis struktury rozwiązania i poszczególnych projektów.
- Opis najważniejszych klas i ich odpowiedzialności.
- Opis wykorzystanych dodatkowych mechanizmów języka C# wraz z uzasadnieniem ich zastosowania.
- Instrukcję kompilacji i uruchomienia aplikacji.

Sekcje dotyczące elementów niewymaganych na wybraną ocenę można pominąć, jeżeli nie zostały one zaimplementowane. Dokumentacja może być wspólna dla obu przedmiotów.

## ⚖️ Ogólne zasady oceniania

- Ocena nie jest uzależniona od stopnia skomplikowania wybranej gry.
- Nie jest oceniana liczba linii kodu ani liczba utworzonych klas.
- Nie jest wymagane wykorzystanie wzorców projektowych ani znajomość zasad SOLID.
- Dodatkowe mechanizmy języka C# powinny być wykorzystywane w sposób uzasadniony.
- Student powinien rozumieć przygotowany kod i potrafić wyjaśnić zastosowane rozwiązania.
- Podczas prezentacji projektu prowadzący może poprosić studenta o wyjaśnienie wybranego fragmentu kodu lub wprowadzenie niewielkiej modyfikacji.
- Niespełnienie wymagań przewidzianych na ocenę 3.0 skutkuje oceną niedostateczną z przedmiotu.

## 🚀 Oddanie projektu

Projekt należy zrealizować w repozytorium udostępnionym w ramach zadania (assignment) w **Classroom50**.

Repozytorium zawiera szablon dokumentacji `README.md`, który należy uzupełnić zgodnie z tematyką oraz zakresem realizowanego projektu.

Wszystkie pliki kodu źródłowego, pliki konfiguracyjne, dokumentację oraz pozostałe pliki związane z projektem należy umieścić w udostępnionym repozytorium.

Projekt należy realizować systematycznie. Historia repozytorium powinna odzwierciedlać rzeczywisty proces jego wytwarzania.

Ten sam projekt oraz repozytorium stanowią podstawę zaliczenia przedmiotu Warsztat Programisty, zgodnie z odrębnymi kryteriami oceniania.
