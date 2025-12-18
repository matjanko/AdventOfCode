namespace TrashCompactor;

public class StringFormater
{
    public string PolaczWyrazy(string wyraz1, string wyraz2)
    {
        return wyraz1 + wyraz2;
    }

    public string PolaczWyrazy(string wyraz1, string wyraz2, string prefix)
    {
        return prefix + wyraz1 + wyraz2;
    }
}