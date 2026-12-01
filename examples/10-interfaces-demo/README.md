# Demo wykładu 10 — interfejsy w C#

Demo pokazuje:

- interfejs `IInteractable` jako wspólny kontrakt,
- różne implementacje metody `Interact`,
- listę `List<IInteractable>` zawierającą obiekty różnych klas,
- interfejs jako typ parametru metody,
- klasę implementującą kilka interfejsów,
- oddzielny kontrakt `IPlayerInteractable`, który otrzymuje gracza.

Uruchomienie z katalogu repozytorium:

```powershell
dotnet run --project .\examples\10-interfaces-demo\InterfacesDemo.csproj
```

Kod jest celowo umieszczony w jednym pliku, aby można było go łatwo pokazać podczas
wykładu i stopniowo rozdzielać na osobne pliki w ramach ćwiczenia.
