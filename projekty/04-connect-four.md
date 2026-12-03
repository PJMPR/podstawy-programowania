---
layout: project
title: "Connect Four — projekt zaliczeniowy"
game: "Connect Four (Cztery w rzędzie)"
project: true
project_number: 4
difficulty: 2
challenge: "Analiza planszy w różnych kierunkach."
description: "Gra dla dwóch osób, które wrzucają pionki do kolumn i próbują ułożyć cztery w jednej linii."
permalink: /projekt-zaliczeniowy/connect-four/
---

## Cel projektu

Przygotuj konsolową wersję gry dla dwóch graczy korzystających z jednej klawiatury. Plansza ma 7 kolumn i 6 wierszy, a pionki opadają na najniższe wolne pole wybranej kolumny.

## Zasady gry

1. Gracze na zmianę wybierają kolumnę, do której chcą wrzucić swój pionek.
2. Nie można wykonać ruchu w zapełnionej kolumnie ani poza planszą.
3. Wygrywa osoba, która jako pierwsza ułoży cztery własne pionki poziomo, pionowo lub po skosie.
4. Jeżeli plansza zostanie zapełniona bez zwycięzcy, następuje remis.

## Minimalny zakres

- czytelne rysowanie planszy i numerów kolumn po każdym ruchu;
- automatyczne wyznaczenie wiersza, na który opada pionek;
- wykrywanie zwycięstwa w czterech kierunkach;
- zmiana aktywnego gracza wyłącznie po poprawnym ruchu;
- wykrywanie remisu i możliwość rewanżu.

## Sugerowany podział programu

Użyj tablicy dwuwymiarowej. Przygotuj osobne metody do wyświetlania planszy, wykonywania ruchu, sprawdzania pełnej kolumny oraz liczenia sąsiednich pionków w zadanym kierunku.

## Projekt jest gotowy, gdy…

Program rozpoznaje również linie przy krawędziach planszy i oba kierunki przekątnych, nie odczytuje pól poza tablicą i poprawnie wykrywa remis.
