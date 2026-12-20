namespace GenericInventory.Core.Conversion;

public static class ConversionUtilities
{
    public static List<TResult> ConvertAll<TSource, TResult>(
        IEnumerable<TSource> values,
        IConverter<TSource, TResult> converter)
    {
        List<TResult> results = new List<TResult>();

        foreach (TSource value in values)
        {
            results.Add(converter.Convert(value));
        }

        return results;
    }
}
