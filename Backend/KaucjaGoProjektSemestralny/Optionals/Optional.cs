namespace KaucjaGoProjektSemestralny.Optionals;

public class Optional<T>
{
    public bool IsSpecified { get; set; }
    public T? Value { get; set; }
    public Optional(){}
}
