---
layout: project
title: "Mastermind — projekt zaliczeniowy"
game: Mastermind
project: true
project_number: 2
difficulty: 1
challenge: "Porównywanie kombinacji i ocena odpowiedzi."
description: "Gra logiczna polegająca na odgadnięciu ukrytej sekwencji kolorów na podstawie informacji zwrotnej."
permalink: /projekt-zaliczeniowy/mastermind/
---

## Cel projektu

Program losuje tajny kod złożony z czterech elementów. Gracz ma ograniczoną liczbę prób, aby go odgadnąć. Po każdej próbie otrzymuje precyzyjną informację, ile elementów podał na właściwym miejscu, a ile występuje w kodzie, lecz na innej pozycji.

## Zasady gry

1. Kod składa się z czterech wartości wybieranych spośród sześciu dostępnych symboli lub kolorów.
2. Gracz podaje pełną kombinację w każdej turze.
3. Program najpierw zlicza trafienia na właściwych pozycjach, a następnie poprawne symbole na złych pozycjach. Jednego elementu kodu nie wolno policzyć dwa razy.
4. Wygrana następuje po odgadnięciu całego kodu. Po wykorzystaniu 10 prób program ujawnia rozwiązanie.

## Minimalny zakres

- losowanie kodu i czytelna legenda dozwolonych symboli;
- poprawna obsługa powtarzających się elementów;
- historia wszystkich prób wraz z ich oceną;
- walidacja długości i zawartości odpowiedzi;
- wybór nowej gry po zakończeniu partii.

## Sugerowany podział programu

Osobno zaimplementuj generowanie kodu, wczytywanie odpowiedzi, ocenianie kombinacji oraz drukowanie historii. Przy ocenianiu przydadzą się pomocnicze tablice oznaczające już wykorzystane pozycje.

## Projekt jest gotowy, gdy…

Ocena jest prawidłowa również dla kodów z powtórzeniami, historia nie zdradza rozwiązania, a użytkownik zawsze wie, ile prób mu pozostało.
