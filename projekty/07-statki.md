---
layout: project
title: "Statki — projekt zaliczeniowy"
game: Statki
project: true
project_number: 7
difficulty: 3
challenge: "Rozmieszczanie statków, wykrywanie trafień i zatopień."
description: "Pojedynek gracza z komputerem na dwóch ukrytych planszach, obejmujący rozmieszczanie floty i prowadzenie ostrzału."
permalink: /projekt-zaliczeniowy/statki/
---

## Cel projektu

Zaimplementuj grę gracza przeciwko komputerowi na planszach 10 × 10. Każda strona posiada flotę statków o długościach 5, 4, 3, 3 i 2. Celem jest zatopienie całej floty przeciwnika.

## Zasady gry

1. Statki są ustawiane poziomo lub pionowo, mieszczą się na planszy i nie nakładają się. Przyjmij i wyraźnie opisz, czy mogą się stykać.
2. Gracz i komputer wykonują po jednym strzale na zmianę.
3. Wynik strzału to pudło, trafienie albo zatopienie. Nie można ponownie strzelić w to samo pole.
4. Plansza przeciwnika pokazuje wyłącznie oddane strzały, nie położenie nieodkrytych statków.
5. Partia kończy się po zatopieniu ostatniego statku jednej ze stron.

## Minimalny zakres

- ręczne rozmieszczenie floty gracza z pełną walidacją;
- losowe, poprawne rozmieszczenie floty komputera;
- dwie czytelnie oznaczone plansze gracza: własna i ostrzału;
- wykrywanie trafienia i zatopienia konkretnego statku;
- komputer losujący wyłącznie pola, których wcześniej nie ostrzelał.

## Sugerowany podział programu

Oddziel plansze rozmieszczenia od plansz strzałów. Przygotuj metody do sprawdzania, czy statek można ustawić, nanoszenia statku, wykonywania strzału, badania zatopienia i wyboru ruchu komputera.

## Projekt jest gotowy, gdy…

Każda flota ma prawidłowy skład, ukryte statki komputera nigdy nie są ujawniane, a gra poprawnie kończy się po zatopieniu ostatniej jednostki.
