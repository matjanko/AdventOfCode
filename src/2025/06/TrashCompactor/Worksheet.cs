namespace TrashCompactor;

public class Worksheet
{
    public long Result { get; }

    public Worksheet(List<long> numbers, string operation)
    {
        Result = operation switch
        {
            "+" => numbers.Sum(),
            "*" => numbers.Aggregate((a, b) => a * b),
            _ => Result
        };
    }
}