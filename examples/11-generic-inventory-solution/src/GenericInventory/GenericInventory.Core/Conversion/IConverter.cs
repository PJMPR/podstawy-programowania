namespace GenericInventory.Core.Conversion;

public interface IConverter<TSource, TResult>
{
    TResult Convert(TSource value);
}
