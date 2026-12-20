namespace GenericInventory.Core.Conversion;

public class TextLengthConverter : IConverter<string, int>
{
    public int Convert(string value)
    {
        return value.Length;
    }
}
