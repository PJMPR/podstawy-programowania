# Ekwipunek bohatera — kod startowy

Działający projekt przed refaktoryzacją. `WeaponInventory` i `PotionInventory` celowo
powtarzają tę samą implementację dla dwóch różnych typów.

```powershell
dotnet run --project .\src\GenericInventory\GenericInventory.App\GenericInventory.App.csproj
```

Zadanie polega na zastąpieniu obu klas jedną klasą `Inventory<T>` bez zmiany zachowania
programu.

Solucja `src/GenericInventory/GenericInventory.slnx` zawiera aplikację konsolową
`GenericInventory.App` oraz bibliotekę z logiką gry `GenericInventory.Core`.
