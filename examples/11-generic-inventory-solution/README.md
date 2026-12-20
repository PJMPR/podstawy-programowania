# Ekwipunek bohatera — kod docelowy

Wersja po refaktoryzacji. Jedna klasa `Inventory<T>` obsługuje bronie i mikstury, a
ograniczenie `where T : GameItem` pozwala bezpiecznie wyświetlać nazwy przedmiotów.
Klasa `GameUtilities` pokazuje także metody generyczne, wnioskowanie argumentu typu i
ograniczenie metody generycznej.

```powershell
dotnet run --project .\src\GenericInventory\GenericInventory.App\GenericInventory.App.csproj
```

Program zachowuje działanie startera, ale wspólna implementacja ekwipunku występuje tylko
w jednym miejscu.

Solucja `src/GenericInventory/GenericInventory.slnx` zawiera aplikację konsolową
`GenericInventory.App` oraz bibliotekę z logiką gry `GenericInventory.Core`.

## Dodatkowe przykłady

- Namespace `GenericInventory.Core.Storage` pokazuje deklarowanie generycznego
  interfejsu `IStorage<T>`, klasy `MemoryStorage<T>` oraz metody
  `StorageUtilities.Copy<T>`. Ten sam argument typu `T` gwarantuje, że kopiowanie
  odbywa się pomiędzy magazynami przechowującymi ten sam typ danych.
- Namespace `GenericInventory.Core.Conversion` pokazuje interfejs z dwoma
  parametrami typów `IConverter<TSource, TResult>`, jego konkretną implementację
  oraz metodę `ConvertAll<TSource, TResult>`. Przykład demonstruje również
  wnioskowanie obu argumentów typów na podstawie parametrów metody.
