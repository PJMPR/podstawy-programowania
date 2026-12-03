---
layout: project
title: "Yahtzee — projekt zaliczeniowy"
game: "Yahtzee (Kości)"
project: true
project_number: 6
difficulty: 3
challenge: "Rozpoznawanie kombinacji i naliczanie punktów."
description: "Gra w pięć kości, w której gracz planuje przerzuty i wypełnia tabelę punktowanych kombinacji."
permalink: /projekt-zaliczeniowy/yahtzee/
---

## Cel projektu

Przygotuj jednoosobową wersję Yahtzee. W każdej z 13 rund gracz rzuca pięcioma kośćmi, może zachować wybrane wyniki i maksymalnie dwa razy przerzucić pozostałe, a następnie zapisuje punkty w jednej niewykorzystanej kategorii.

## Zasady gry

Kategorie górne to jedynki–szóstki (suma wskazanych oczek). Kategorie dolne: trójka, kareta, full (25), mały strit (30), duży strit (40), Yahtzee — pięć takich samych (50) oraz szansa — suma wszystkich kości. Niespełniona kategoria daje 0 punktów. Każdej kategorii można użyć tylko raz.

## Minimalny zakres

- losowanie pięciu kości i wybór kości pozostawianych przed przerzutem;
- najwyżej trzy rzuty w rundzie;
- poprawne rozpoznawanie wszystkich 13 kategorii, także stritów z powtórzeniami;
- tabela kategorii z informacją o zdobytych i potencjalnych punktach;
- końcowe podsumowanie po 13 rundach;
- premia 35 punktów, jeżeli suma sekcji górnej wynosi co najmniej 63.

## Sugerowany podział programu

Zlicz wystąpienia każdej wartości w tablicy liczników. Osobne metody mogą obliczać punkty kategorii, sprawdzać strity, obsługiwać przerzuty i drukować tabelę wyników.

## Projekt jest gotowy, gdy…

Każda kategoria może zostać wybrana dokładnie raz, wynik końcowy zgadza się z tabelą, a nietypowe układy — na przykład 1, 2, 2, 3, 4 — są oceniane poprawnie.
