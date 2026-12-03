---
layout: project
title: "Młynek — projekt zaliczeniowy"
game: Młynek
project: true
project_number: 12
difficulty: 4
challenge: "Obsługa różnych faz rozgrywki i wykrywanie młynków."
description: "Klasyczna gra planszowa dla dwóch osób, przechodząca przez fazę ustawiania, przesuwania i skakania pionków."
permalink: /projekt-zaliczeniowy/mlynek/
---

## Cel projektu

Przygotuj klasyczny Młynek dla dwóch graczy na jednej klawiaturze. Plansza ma 24 punkty połączone liniami, a każdy gracz rozpoczyna z dziewięcioma pionkami do ustawienia.

## Zasady gry

1. W fazie ustawiania gracze naprzemiennie kładą po jednym pionku na wolnym punkcie.
2. Po ustawieniu wszystkich pionków gracz przesuwa jeden pionek do sąsiedniego wolnego punktu po linii planszy.
3. Ułożenie trzech własnych pionków w oznaczonej linii tworzy młynek i pozwala usunąć jeden pionek przeciwnika. Pionek z młynka wolno usunąć tylko wtedy, gdy wszystkie pionki przeciwnika należą do młynków.
4. Gracz mający dokładnie trzy pionki może „skakać” na dowolne wolne pole.
5. Przegrywa osoba, która ma mniej niż trzy pionki albo nie może wykonać legalnego ruchu.

## Minimalny zakres

- czytelna plansza z jednoznacznymi numerami 24 punktów i widocznymi połączeniami;
- poprawna zmiana faz po ustawieniu wszystkich pionków;
- walidacja sąsiedztwa w fazie przesuwania i dowolnego celu w fazie skakania;
- wykrywanie wszystkich prawidłowych linii młynków;
- legalne usuwanie pionków i oba warunki przegranej.

## Sugerowany podział programu

Połączenia punktów przechowuj jako listy sąsiadów, a wszystkie możliwe młynki jako listę trójek indeksów. Wydziel metody do badania ruchów, wykrywania nowego młynka i wyboru pionka do usunięcia.

## Projekt jest gotowy, gdy…

Program poprawnie przechodzi między trzema fazami, nie pozwala usuwać chronionych pionków i wykrywa brak ruchu nawet przy więcej niż dwóch pionkach.
