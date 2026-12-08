# DungeonRider — rozwiązanie: dziedziczenie

Końcowy przykład refaktoryzacji kodu z `12-dungeon-rider-starter`.

- `MapElement` przechowuje wspólną pozycję, symbol i aktywność,
- `Collectible` realizuje wspólny przebieg zebrania przedmiotu,
- `Enemy` zawiera wspólną walkę, zdrowie, atak i nagrodę,
- klasy konkretne przekazują dane do konstruktorów bazowych i nadpisują wyłącznie
  zachowanie, które naprawdę je różni.

W przykładzie celowo pozostają interfejsy. Dziedziczenie współdzieli implementację,
a interfejsy nadal opisują role używane przez `DungeonGame`.

```powershell
dotnet build .\src\DungeonRider\DungeonRider.slnx
dotnet run --project .\src\DungeonRider\DungeonRider.App\DungeonRider.App.csproj
```
