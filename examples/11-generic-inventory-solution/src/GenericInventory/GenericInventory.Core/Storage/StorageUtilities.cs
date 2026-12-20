namespace GenericInventory.Core.Storage;

public static class StorageUtilities
{
    public static void Copy<T>(IStorage<T> source, IStorage<T> destination)
    {
        destination.Save(source.Load());
    }
}
