---
layout: project
title: "Reversi — projekt zaliczeniowy"
game: "Reversi (Othello)"
project: true
project_number: 9
difficulty: 3
challenge: "Analiza legalnych ruchów i przejmowanie pionków."
description: "Strategiczna gra na planszy 8 × 8, w której ruch otacza pionki przeciwnika i zmienia ich kolor."
permalink: /projekt-zaliczeniowy/reversi/
---

## Cel projektu

Zaimplementuj Reversi dla dwóch graczy na jednej klawiaturze. Plansza rozpoczyna się od czterech pionków w centrum. Celem jest posiadanie większej liczby pionków po zakończeniu gry.

## Zasady gry

1. Ruch jest legalny tylko wtedy, gdy nowy pionek zamyka co najmniej jeden nieprzerwany ciąg pionków przeciwnika pomiędzy nim a własnym pionkiem.
2. Otoczone pionki zmieniają kolor we wszystkich ośmiu kierunkach jednocześnie.
3. Jeżeli gracz nie ma legalnego ruchu, traci kolejkę. Gra kończy się, gdy obie strony kolejno nie mogą wykonać ruchu lub plansza jest pełna.
4. Zwycięża osoba z większą liczbą pionków; równa liczba oznacza remis.

## Minimalny zakres

- prawidłowe ustawienie początkowych czterech pionków;
- wskazywanie lub wypisywanie wszystkich legalnych ruchów aktywnego gracza;
- odwracanie pionków w każdym spełniającym warunki kierunku;
- automatyczne pomijanie kolejki bez legalnego ruchu;
- licznik pionków i prawidłowe zakończenie partii.

## Sugerowany podział programu

Użyj par tablic kierunków, np. przesunięć wiersza i kolumny. Ta sama metoda analizująca kierunek może służyć do sprawdzania legalności i zbierania pól do odwrócenia.

## Projekt jest gotowy, gdy…

Ruchy przy krawędziach nie powodują błędów, jeden ruch może przejąć kilka linii, a koniec gry nie zależy wyłącznie od zapełnienia planszy.
