---
layout: page
title: Projekt zaliczeniowy
description: Wybierz grę, którą przygotujesz jako projekt końcowy
permalink: /projekt-zaliczeniowy/
wide: true
---

<div class="projects-intro">
  <p>Celem projektu jest samodzielne zaprojektowanie i zaimplementowanie gry konsolowej w języku C# z wykorzystaniem mechanizmów poznanych podczas zajęć.</p>
  <p>Ten sam projekt jest realizowany również w ramach przedmiotu <strong>Warsztat Programisty</strong>, jednak każdy z przedmiotów ma niezależne kryteria oceniania.</p>
</div>

## Zasady zaliczenia

Niezależnie od planowanej oceny projekt musi spełniać wszystkie wymagania podstawowe:

- być kompletną i działającą grą konsolową przygotowaną w C# i środowisku .NET;
- mieć jasno określone zasady rozpoczęcia, przebiegu i zakończenia rozgrywki;
- wykorzystywać klasy, obiekty, metody oraz kolekcje do przechowywania danych;
- mieć logiczny podział kodu na klasy i pliki oraz obsługiwać interakcję przez konsolę;
- znajdować się w repozytorium udostępnionym w ramach zadania w **Classroom50**;
- zawierać uzupełnioną dokumentację `README.md` przygotowaną według udostępnionego szablonu.

Student może wybrać jeden z poniższych tematów albo zaproponować własną grę po wcześniejszym uzgodnieniu jej z prowadzącym. Projekt należy rozwijać systematycznie — historia repozytorium powinna odzwierciedlać rzeczywisty proces pracy.

## Kryteria oceniania

<div class="grading-callout">
  <strong>Kryteria są kumulatywne</strong>
  <p>Wyższa ocena wymaga spełnienia wszystkich kryteriów przewidzianych dla ocen niższych. Brak wymagań na ocenę 3.0 oznacza ocenę niedostateczną.</p>
</div>

<div class="grading-grid">
  <section class="grading-card">
    <span class="grading-mark">3.0</span>
    <h3>Dostateczny</h3>
    <ul>
      <li>Wszystkie wymagania podstawowe.</li>
      <li>Zmienne, typy danych, instrukcje warunkowe i pętle.</li>
      <li>Metody z parametrami i wartościami zwracanymi.</li>
      <li>Klasy, obiekty i kolekcje związane z rozgrywką.</li>
    </ul>
  </section>
  <section class="grading-card">
    <span class="grading-mark">3.5</span>
    <h3>Dostateczny plus</h3>
    <ul>
      <li>Wszystkie wymagania na ocenę 3.0.</li>
      <li>Poprawna enkapsulacja.</li>
      <li>Konstruktory, właściwości i odpowiednie modyfikatory dostępu.</li>
      <li>Walidacja danych wprowadzanych przez użytkownika.</li>
    </ul>
  </section>
  <section class="grading-card">
    <span class="grading-mark">4.0</span>
    <h3>Dobry</h3>
    <ul>
      <li>Wszystkie wymagania na ocenę 3.5.</li>
      <li>Solution z minimum dwoma projektami: aplikacją konsolową i biblioteką klas.</li>
      <li>Poprawne zależności oraz oddzielenie logiki gry od interfejsu.</li>
      <li>Minimum jeden dodatkowy mechanizm C#.</li>
    </ul>
  </section>
  <section class="grading-card">
    <span class="grading-mark">4.5</span>
    <h3>Dobry plus</h3>
    <ul>
      <li>Wszystkie wymagania na ocenę 4.0.</li>
      <li>Minimum dwa dodatkowe mechanizmy C#.</li>
      <li>Ograniczenie powtarzającego się kodu.</li>
      <li>Czytelny podział odpowiedzialności pomiędzy klasami.</li>
    </ul>
  </section>
  <section class="grading-card">
    <span class="grading-mark">5.0</span>
    <h3>Bardzo dobry</h3>
    <ul>
      <li>Wszystkie wymagania na ocenę 4.5.</li>
      <li>Minimum trzy dodatkowe mechanizmy C#.</li>
      <li>Obsługa sytuacji wyjątkowych.</li>
      <li>Poprawne przypadki brzegowe oraz spójne, uzasadnione rozwiązania.</li>
    </ul>
  </section>
</div>

### Zestawienie wymagań

<div class="grading-table-wrap" role="region" aria-label="Porównanie wymagań dla poszczególnych ocen" tabindex="0">
  <table class="grading-table">
    <thead>
      <tr>
        <th scope="col">Kryterium</th>
        <th scope="col">3.0</th>
        <th scope="col">3.5</th>
        <th scope="col">4.0</th>
        <th scope="col">4.5</th>
        <th scope="col">5.0</th>
      </tr>
    </thead>
    <tbody>
      <tr><th scope="row">Działająca gra konsolowa</th><td>✓</td><td>✓</td><td>✓</td><td>✓</td><td>✓</td></tr>
      <tr><th scope="row">Zmienne, typy danych, instrukcje warunkowe i pętle</th><td>✓</td><td>✓</td><td>✓</td><td>✓</td><td>✓</td></tr>
      <tr><th scope="row">Klasy i obiekty</th><td>✓</td><td>✓</td><td>✓</td><td>✓</td><td>✓</td></tr>
      <tr><th scope="row">Metody</th><td>✓</td><td>✓</td><td>✓</td><td>✓</td><td>✓</td></tr>
      <tr><th scope="row">Kolekcje</th><td>✓</td><td>✓</td><td>✓</td><td>✓</td><td>✓</td></tr>
      <tr><th scope="row">Dokumentacja README.md</th><td>✓</td><td>✓</td><td>✓</td><td>✓</td><td>✓</td></tr>
      <tr><th scope="row">Enkapsulacja</th><td>—</td><td>✓</td><td>✓</td><td>✓</td><td>✓</td></tr>
      <tr><th scope="row">Konstruktory i właściwości</th><td>—</td><td>✓</td><td>✓</td><td>✓</td><td>✓</td></tr>
      <tr><th scope="row">Walidacja danych</th><td>—</td><td>✓</td><td>✓</td><td>✓</td><td>✓</td></tr>
      <tr><th scope="row">Minimalna liczba projektów .NET</th><td>1</td><td>1</td><td>2</td><td>2</td><td>2</td></tr>
      <tr><th scope="row">Oddzielenie logiki od interfejsu</th><td>—</td><td>—</td><td>✓</td><td>✓</td><td>✓</td></tr>
      <tr><th scope="row">Dodatkowe mechanizmy C#</th><td>0</td><td>0</td><td>1</td><td>2</td><td>3</td></tr>
      <tr><th scope="row">Ograniczenie powtarzającego się kodu</th><td>—</td><td>—</td><td>—</td><td>✓</td><td>✓</td></tr>
      <tr><th scope="row">Podział odpowiedzialności klas</th><td>—</td><td>—</td><td>—</td><td>✓</td><td>✓</td></tr>
      <tr><th scope="row">Obsługa wyjątków</th><td>—</td><td>—</td><td>—</td><td>—</td><td>✓</td></tr>
      <tr><th scope="row">Obsługa przypadków brzegowych</th><td>—</td><td>—</td><td>—</td><td>—</td><td>✓</td></tr>
    </tbody>
  </table>
</div>

<p class="grading-table-note">Wszystkie podane wartości liczbowe oznaczają wymagane minimum.</p>

### Dodatkowe mechanizmy języka C#

Jako dodatkowy mechanizm można wykorzystać: **interfejsy i polimorfizm**, **dziedziczenie i klasy abstrakcyjne**, **własne klasy lub metody generyczne**, **delegaty i wyrażenia lambda**, **zdarzenia**, **LINQ** albo **własne metody rozszerzające**. Każda pozycja jest liczona jako jeden mechanizm i musi mieć uzasadnienie w funkcjonalności lub strukturze programu — nie powinna być dodawana wyłącznie w celu spełnienia kryterium.

### Dokumentacja projektu

Plik `README.md` powinien zawierać nazwę i opis projektu, zasady gry, listę funkcjonalności, zrzuty ekranu, opis struktury rozwiązania i odpowiedzialności najważniejszych klas, omówienie wykorzystanych dodatkowych mechanizmów wraz z uzasadnieniem oraz instrukcję kompilacji i uruchomienia. Sekcje dotyczące elementów niewymaganych na wybraną ocenę można pominąć.

### Ogólne zasady oceniania

- Ocena nie zależy od stopnia skomplikowania wybranej gry, liczby linii kodu ani liczby klas.
- Wzorce projektowe i znajomość zasad SOLID nie są wymagane.
- Student powinien rozumieć przygotowany kod i umieć wyjaśnić zastosowane rozwiązania.
- Podczas prezentacji prowadzący może poprosić o omówienie fragmentu kodu lub wprowadzenie niewielkiej modyfikacji.

## Wybierz temat projektu

Kliknij kafelek, aby poznać zasady gry, minimalny zakres projektu i wskazówki dotyczące implementacji.

<p class="projects-note"><strong>Skala trudności</strong> opisuje złożoność reguł i algorytmów — nie wpływa automatycznie na ocenę projektu.</p>

{% assign projects = site.pages | where: "project", true | sort: "project_number" %}
<div class="projects-grid">
{% for project in projects %}
  <a class="project-card difficulty-{{ project.difficulty }}" href="{{ project.url | relative_url }}">
    <span class="project-card-number">{{ project.project_number | prepend: '0' | slice: -2, 2 }}</span>
    <span class="project-card-heading">
      <strong>{{ project.game }}</strong>
      <span class="project-card-difficulty" aria-label="Trudność: {{ project.difficulty }} na 5">{{ project.difficulty }}/5</span>
    </span>
    <span class="project-card-challenge">{{ project.challenge }}</span>
    <span class="project-card-action">Zobacz opis <span aria-hidden="true">→</span></span>
  </a>
{% endfor %}
</div>
