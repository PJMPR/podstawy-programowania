# Ekwipunek bohatera — kod docelowy

Wersja po refaktoryzacji. Jedna klasa `Inventory<T>` obsługuje bronie i mikstury, a
ograniczenie `where T : GameItem` pozwala bezpiecznie wyświetlać nazwy przedmiotów.

```powershell
dotnet run --project .\GenericInventorySolution.csproj
```

Program zachowuje działanie startera, ale wspólna implementacja ekwipunku występuje tylko
w jednym miejscu.
