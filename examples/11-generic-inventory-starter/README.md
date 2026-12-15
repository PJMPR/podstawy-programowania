# Ekwipunek bohatera — kod startowy

Działający projekt przed refaktoryzacją. `WeaponInventory` i `PotionInventory` celowo
powtarzają tę samą implementację dla dwóch różnych typów.

```powershell
dotnet run --project .\GenericInventoryStarter.csproj
```

Zadanie polega na zastąpieniu obu klas jedną klasą `Inventory<T>` bez zmiany zachowania
programu.
