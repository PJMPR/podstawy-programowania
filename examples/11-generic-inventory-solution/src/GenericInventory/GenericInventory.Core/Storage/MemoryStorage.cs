namespace GenericInventory.Core.Storage;

public class MemoryStorage<T> : IStorage<T>
{
    private T value;

    public MemoryStorage(T initialValue)
    {
        value = initialValue;
    }

    public void Save(T newValue)
    {
        value = newValue;
    }

    public T Load()
    {
        return value;
    }
}
