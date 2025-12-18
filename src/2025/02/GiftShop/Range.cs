namespace GiftShop;

public class Range
{
    private readonly List<long> _invalidIds = [];

    public Range(string input, bool someSequencesRepeated = false)
    {
        var parts = input.Split('-').Select(long.Parse).ToArray();
        var start = parts[0];
        var end = parts[1];

        var ids = RangeLong(start, end - start + 1).ToList();

        if (someSequencesRepeated)
        {
            GenerateSomeSequencesRepeated(ids);
        }
        else
        {
            GenerateOneSequencesRepeated(ids);
        }

    }

    public long GetSumOfInvalidIds()
    {
        return _invalidIds.Sum();
    }

    private void GenerateOneSequencesRepeated(List<long> ids)
    {
        foreach (var id in ids)
        {
            var len = id.ToString().Length;
            if (len % 2 != 0)
            {
                continue;
            }

            var n1 = id.ToString()[..(len / 2)];
            var n2 = id.ToString()[(len / 2)..];

            if (n1 == n2)
            {
                _invalidIds.Add(id);
            }
        }
    }

    private void GenerateSomeSequencesRepeated(List<long> ids)
    {

    }

    private static IEnumerable<long> RangeLong(long start, long count)
    {
        for (var i = start; i < start + count; i++)
            yield return i;
    }
}