---
layout: project
title: "Domino — projekt zaliczeniowy"
game: Domino
project: true
project_number: 5
difficulty: 2
challenge: "Dopasowywanie kamieni i walidacja ruchów."
description: "Turowa gra dla człowieka i komputera polegająca na dokładaniu pasujących kamieni do obu końców łańcucha."
permalink: /projekt-zaliczeniowy/domino/
---

## Cel projektu

Zaimplementuj uproszczone domino dla gracza i komputera. Gra korzysta ze standardowego zestawu 28 kamieni od 0–0 do 6–6. Zwycięża uczestnik, który jako pierwszy pozbędzie się wszystkich kamieni.

## Zasady gry

1. Kamienie są tasowane; gracz i komputer otrzymują po siedem, a pozostałe tworzą stos dobierania.
2. Kamień można dołożyć z lewej lub prawej strony, jeżeli odpowiednia liczba oczek pasuje do końca łańcucha. Kamień wolno odwrócić.
3. Jeżeli uczestnik nie ma legalnego ruchu, dobiera ze stosu do czasu znalezienia pasującego kamienia lub wyczerpania stosu.
4. Komputer wybiera dowolny legalny ruch według opisanej w programie strategii.
5. Gdy nikt nie może wykonać ruchu, wygrywa osoba z mniejszą sumą oczek na ręce.

## Minimalny zakres

- utworzenie pełnego zestawu bez duplikatów i jego tasowanie;
- wyświetlanie ręki gracza oraz łańcucha na stole;
- wybór kamienia, strony i ewentualne odwrócenie kamienia;
- komputer wykonujący wyłącznie legalne ruchy;
- obsługa zwycięstwa przez wyłożenie ręki oraz zablokowania gry.

## Sugerowany podział programu

Kamień możesz reprezentować parą dwóch liczb. Wydziel metody do generowania zestawu, sprawdzania dopasowania, dokładania z każdej strony, dobierania i obliczania sumy oczek.

## Projekt jest gotowy, gdy…

Łańcuch ma zawsze zgodne sąsiednie wartości, żaden kamień nie jest użyty ponownie, a komputer nie pomija dostępnego ruchu.
