---
layout: project
title: "Memory — projekt zaliczeniowy"
game: Memory
project: true
project_number: 1
difficulty: 1
challenge: "Odkrywanie kart, wyszukiwanie par."
description: "Gra pamięciowa, w której gracz odkrywa po dwie zakryte karty i próbuje odnaleźć wszystkie pary."
permalink: /projekt-zaliczeniowy/memory/
---

## Cel projektu

Przygotuj grę dla jednego gracza rozgrywaną na prostokątnej planszy. Każdy symbol występuje dokładnie dwa razy, a wszystkie karty na początku są zakryte. Celem jest odkrycie wszystkich par w jak najmniejszej liczbie prób.

## Zasady gry

1. Program losowo rozmieszcza pary symboli i wyświetla zakrytą planszę z numerami wierszy i kolumn.
2. Gracz wskazuje dwie różne, jeszcze nieodkryte karty.
3. Program pokazuje oba symbole. Jeżeli są identyczne, para pozostaje odkryta; w przeciwnym razie karty ponownie zostają zakryte.
4. Gra kończy się po odnalezieniu wszystkich par. Program podaje liczbę wykonanych prób.

## Minimalny zakres

- plansza co najmniej 4 × 4 i co najmniej osiem różnych par;
- tasowanie kart przed każdą partią;
- sprawdzanie zakresu współrzędnych oraz blokada wyboru tej samej lub już odkrytej karty;
- licznik prób i komunikat końcowy;
- możliwość rozpoczęcia nowej partii bez ponownego uruchamiania programu.

## Sugerowany podział programu

Wydziel metody do tworzenia i tasowania talii, wyświetlania planszy, pobierania poprawnych współrzędnych, porównywania kart oraz sprawdzania końca gry. Stan odkrytych pól możesz przechowywać w osobnej tablicy wartości logicznych.

## Projekt jest gotowy, gdy…

Nie można podejrzeć zakrytych symboli, każdy błędny wybór jest obsłużony, pary pozostają widoczne, a gra zawsze może dojść do poprawnego zakończenia.
