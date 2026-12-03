---
layout: project
title: "Chińczyk — projekt zaliczeniowy"
game: "Chińczyk (Ludo)"
project: true
project_number: 8
difficulty: 3
challenge: "Poruszanie pionkami, zbijanie i obsługa pól specjalnych."
description: "Uproszczona wersja gry planszowej dla człowieka i komputera, z wyprowadzaniem pionków, zbijaniem i metą."
permalink: /projekt-zaliczeniowy/chinczyk/
---

## Cel projektu

Przygotuj dwuosobową wersję Chińczyka: gracz kontra komputer. Każdy ma cztery pionki, które muszą przejść wspólną trasę i dotrzeć do własnych pól końcowych.

## Zasady gry

1. Pionek wychodzi z bazy po wyrzuceniu 6. Szóstka daje dodatkowy rzut.
2. Gracz wybiera jeden z pionków, który może wykonać wylosowany ruch.
3. Wejście na pole zajęte przez pojedynczy pionek przeciwnika odsyła go do bazy. Pola startowe mogą być bezpieczne.
4. Po ukończeniu pełnego okrążenia pionek wchodzi na własną ścieżkę mety. Dojście do ostatniego pola wymaga dokładnego rzutu.
5. Wygrywa strona, która jako pierwsza doprowadzi wszystkie cztery pionki do mety.

## Minimalny zakres

- losowanie kostki i reguła dodatkowego rzutu po szóstce;
- określanie listy legalnych pionków do ruchu;
- wyprowadzanie z bazy, ruch po trasie, zbijanie i wejście na metę;
- komputer wybierający legalny pionek według prostej strategii;
- czytelny opis pozycji wszystkich pionków po każdej turze.

## Sugerowany podział programu

Pozycję pionka zapisuj jako etap (baza, trasa, meta, ukończony) i indeks pola. Wydziel metody do przeliczania pozycji na wspólną planszę, badania legalności, wykonywania ruchu oraz zbijania.

## Projekt jest gotowy, gdy…

Pionki obu stron prawidłowo przechodzą przez różne pola startowe, nie wychodzą poza metę, a brak legalnego ruchu nie blokuje dalszej gry.
