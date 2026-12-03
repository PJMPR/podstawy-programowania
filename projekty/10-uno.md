---
layout: project
title: "UNO — projekt zaliczeniowy"
game: UNO
project: true
project_number: 10
difficulty: 3
challenge: "Obsługa kart specjalnych i kolejności tur."
description: "Karciana gra gracza z komputerem, obejmująca dopasowywanie kolorów i wartości oraz działanie kart specjalnych."
permalink: /projekt-zaliczeniowy/uno/
---

## Cel projektu

Przygotuj uproszczoną wersję UNO dla gracza i komputera. Celem jest pozbycie się wszystkich kart przez dopasowywanie koloru, numeru lub symbolu do karty leżącej na stosie odrzuconych.

## Zasady gry

1. Każdy rozpoczyna z siedmioma kartami. W swojej turze zagrywa jedną pasującą kartę albo dobiera jedną ze stosu.
2. Karty specjalne: „stop” pomija turę przeciwnika, „zmiana kierunku” w grze dwuosobowej również działa jak „stop”, „+2” zmusza przeciwnika do dobrania dwóch kart i utraty tury.
3. „Zmiana koloru” pozwala wybrać aktywny kolor, a „+4” dodatkowo każe przeciwnikowi dobrać cztery karty. Nie implementuj dokładania kar, chyba że opiszesz je jako rozszerzenie.
4. Jeżeli stos dobierania się skończy, należy przetasować odrzucone karty z wyjątkiem wierzchniej.
5. Wygrywa osoba, która jako pierwsza nie ma kart.

## Minimalny zakres

- poprawnie zbudowana i tasowana talia z kartami liczbowymi i specjalnymi;
- wyświetlanie ręki gracza oraz aktywnego koloru;
- sprawdzanie legalności każdej zagrywanej karty;
- realizacja skutków wszystkich wymienionych kart specjalnych;
- komputer wybierający legalną kartę lub dobierający;
- odtwarzanie stosu dobierania i rozpoznawanie zwycięstwa.

## Sugerowany podział programu

Kartę opisz kolorem i symbolem. Wydziel metody do budowania talii, sprawdzania dopasowania, stosowania efektu, wyboru koloru przez komputer oraz ponownego tasowania kart.

## Projekt jest gotowy, gdy…

Efekt każdej karty wykonywany jest dokładnie raz, aktywny kolor po dzikiej karcie jest respektowany, a kart nie można utracić podczas przetasowania.
