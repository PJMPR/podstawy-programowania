---
layout: project
title: "Blackjack (21) — projekt zaliczeniowy"
game: "Blackjack (21)"
project: true
project_number: 3
difficulty: 2
challenge: "Zarządzanie talią i obliczanie wartości kart."
description: "Karciana rozgrywka gracza z krupierem, w której należy zbliżyć się do 21 punktów bez przekroczenia tej wartości."
permalink: /projekt-zaliczeniowy/blackjack/
---

## Cel projektu

Zaimplementuj uproszczony Blackjack dla jednego gracza i komputerowego krupiera. Program korzysta z pełnej talii 52 kart, rozdaje karty i samodzielnie rozstrzyga wynik rundy.

## Zasady gry

1. Gracz i krupier otrzymują po dwie karty; jedna karta krupiera pozostaje ukryta do końca tury gracza.
2. Gracz wybiera „dobierz” albo „pas”. Przekroczenie 21 punktów oznacza natychmiastową przegraną.
3. Po spasowaniu gracza krupier dobiera karty, dopóki ma mniej niż 17 punktów.
4. Karty 2–10 mają wartość liczbową, figury 10, a as 11 lub 1 — program wybiera korzystną wartość bez przekroczenia 21.
5. Wygrywa ręka bliższa 21. Remis punktowy kończy rundę remisem.

## Minimalny zakres

- kompletna, tasowana talia bez zwracania kart w trakcie rundy;
- prezentacja nazw kart oraz aktualnej wartości ręki;
- poprawne przeliczanie jednego lub wielu asów;
- automatyczna tura krupiera i rozstrzygnięcie wszystkich wyników;
- statystyka wygranych, remisów i porażek w bieżącej sesji.

## Sugerowany podział programu

Przechowuj talię i ręce jako kolekcje kart. Wydziel metody do tworzenia i tasowania talii, dobierania karty, obliczania punktów, wyświetlania ręki oraz wykonywania tury krupiera.

## Projekt jest gotowy, gdy…

Żadna karta nie pojawia się dwa razy, asy są zawsze liczone poprawnie, a każda możliwa końcówka rundy daje jednoznaczny komunikat.
