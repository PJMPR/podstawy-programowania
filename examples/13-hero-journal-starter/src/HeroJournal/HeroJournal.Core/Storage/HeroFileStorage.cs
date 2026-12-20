using HeroJournal.Core.Game;

namespace HeroJournal.Core.Storage;

public class HeroFileStorage
{
    public string FilePath { get; }

    public HeroFileStorage(string filePath)
    {
        FilePath = filePath;
    }

    public void SaveHero(Hero hero)
    {
        // TODO (zadanie 3): zapisz bohatera do pliku FilePath.
        Console.WriteLine("Zapis nie jest jeszcze gotowy.");
    }

    public Hero? LoadHero()
    {
        // TODO (zadanie 4): sprawdź plik i odtwórz bohatera.
        Console.WriteLine("Odczyt nie jest jeszcze gotowy.");
        return null;
    }
}
