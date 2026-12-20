namespace GenericInventory.Core.Storage;

public interface IStorage<T>
{
    void Save(T value);
    T Load();
}
