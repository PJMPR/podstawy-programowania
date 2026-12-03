---
layout: project
title: "Warcaby — projekt zaliczeniowy"
game: Warcaby
project: true
project_number: 13
difficulty: 4
challenge: "Walidacja ruchów, obowiązkowe i wielokrotne bicie, damki."
description: "Warcaby dla dwóch osób z obowiązkowym biciem, sekwencjami wielokrotnych bić i promocją na damkę."
permalink: /projekt-zaliczeniowy/warcaby/
---

## Cel projektu

Zaimplementuj warcaby dla dwóch graczy na planszy 8 × 8. Każda strona rozpoczyna z 12 pionkami ustawionymi na ciemnych polach. Obowiązuje poniższy, uproszczony wariant reguł.

## Zasady gry

1. Zwykły pionek porusza się o jedno pole po skosie do przodu. Bije po skosie pionek przeciwnika, przeskakując na wolne pole bezpośrednio za nim; bicie jest dozwolone także do tyłu.
2. Jeżeli jakikolwiek pionek gracza może bić, zwykły ruch jest zabroniony.
3. Po biciu ten sam pionek musi kontynuować bicie, dopóki istnieje kolejna możliwość.
4. Pionek docierający do ostatniego rzędu staje się damką. Damka porusza się po skosie o dowolną liczbę pustych pól i bije pojedynczy napotkany pionek, lądując na dowolnym pustym polu za nim.
5. Wygrywa gracz, który zbije wszystkie pionki przeciwnika albo pozbawi go legalnych ruchów.

## Minimalny zakres

- prawidłowe ustawienie 24 pionków i czytelna prezentacja współrzędnych;
- generowanie legalnych ruchów z uwzględnieniem globalnego obowiązku bicia;
- usuwanie zbitego pionka i wymuszanie kolejnych bić tym samym pionkiem;
- promocja pionka oraz ruchy i bicia damki;
- wykrywanie zwycięstwa przez zbicie lub zablokowanie przeciwnika.

## Sugerowany podział programu

Oddziel generowanie ruchów od ich wykonywania. Przygotuj metody zwracające możliwe zwykłe ruchy i bicia konkretnego pionka, a przed turą zbierz bicia wszystkich pionków, aby wymusić właściwy wybór.

## Projekt jest gotowy, gdy…

Nie da się ominąć obowiązkowego ani kolejnego bicia, damka nie przeskakuje przez dwa pionki naraz, a gra kończy się również wtedy, gdy przeciwnik nadal ma pionki, lecz nie może się ruszyć.
