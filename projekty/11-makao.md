---
layout: project
title: "Makao — projekt zaliczeniowy"
game: Makao
project: true
project_number: 11
difficulty: 4
challenge: "Obsługa kart funkcyjnych, żądań i zależności między akcjami."
description: "Rozbudowana gra karciana dla gracza i komputera z kartami funkcyjnymi, żądaniami i karami."
permalink: /projekt-zaliczeniowy/makao/
---

## Cel projektu

Zaimplementuj spójny, opisany wariant Makao dla gracza i komputera. Ponieważ reguły domowe różnią się między sobą, poniższy zestaw jest obowiązującą specyfikacją projektu.

## Zasady gry

1. Każdy otrzymuje po pięć kart. Kartę można zagrać, gdy zgadza się kolorem lub figurą z kartą na stole.
2. Dwójka nakłada karę dobrania 2 kart, trójka — 3 kart. Przeciwnik może odpowiedzieć kolejną dwójką lub trójką i przekazać powiększoną karę; w przeciwnym razie dobiera całość i traci turę.
3. Czwórka zatrzymuje przeciwnika na jedną turę; kolejne czwórki sumują pominięte tury.
4. Walet pozwala zażądać wartości od 5 do 10. Żądanie obowiązuje do zagrania żądanej wartości albo waleta zmieniającego żądanie.
5. As pozwala zażądać koloru. Król pik nakłada 5 kart na przeciwnika, król kier — 5 kart na zagrywającego; kara może być przekazywana odpowiednimi królami.
6. Gdy graczowi zostaje jedna karta, program ogłasza „Makao”. Wygrywa osoba, która pierwsza pozbędzie się kart po rozliczeniu efektu ostatniej karty.

## Minimalny zakres

- pełna talia 52 kart, rozdawanie i odtwarzanie stosu dobierania;
- walidacja zwykłego dopasowania oraz aktualnego żądania;
- osobny stan oczekującej kary, liczby pomijanych tur i żądania;
- komputer respektujący wszystkie reguły i wybierający legalną kartę;
- czytelny dziennik efektów, aby gracz rozumiał każdą zmianę stanu.

## Sugerowany podział programu

Rozdziel sprawdzanie, czy kartę wolno zagrać, od wykonywania jej efektu. Przechowuj stan tury w osobnych zmiennych i centralnie rozliczaj go przed przejściem do następnego gracza.

## Projekt jest gotowy, gdy…

Kary i żądania nie znikają przed rozliczeniem, ostatnia karta specjalna wykonuje swój efekt, a każdą decyzję komputera da się uzasadnić aktualnymi regułami.
