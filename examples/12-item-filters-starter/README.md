# Filtry przedmiotów — kod startowy do wykładu 12

Działający projekt przed wprowadzeniem delegatów i wyrażeń lambda. Metody
`ShowExpensiveItems` i `ShowCheapItems` celowo powtarzają ten sam algorytm, a różnią się
jedynie warunkiem.

Kod startowy nie zawiera wyrażeń lambda. Podczas wykładu wspólny algorytm zostanie
wydzielony do metody przyjmującej regułę jako argument.

```powershell
dotnet run --project .\src\ItemFilters\ItemFilters.App\ItemFilters.App.csproj
```

Solucja `src/ItemFilters/ItemFilters.slnx` zawiera jeden projekt konsolowy. Pliki warto
czytać w kolejności: `Program.cs`, `Game/Item.cs`, `Game/ItemPrinter.cs`.
