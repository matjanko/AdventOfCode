namespace Lobby;

public class BatteryBank(string input)
{
    private readonly List<int> _batteries = input.Select(x => int.Parse(x.ToString())).ToList();

    public int GetMaxTwoBatteriesVoltages()
    {
        var first = _batteries[0];
        var second = _batteries[1];

        for (var i = 0; i < _batteries.Count - 1; i++)
        {
            var current =  _batteries[i];
            if (current > first)
            {
                first = current;
                second = 0;
            }

            var next = _batteries[i + 1];
            if (next > second)
            {
                second = next;
            }
        }

        return int.Parse(first + second.ToString());
    }

    public long GetMaxTwelveBatteriesVoltages()
    {
        var indexed = _batteries.Select((battery, index) => new { Index = index, Battery = battery });
        var top12 = indexed.OrderByDescending(x => x.Battery).Take(12).ToList();
        var batteries = top12.OrderBy(x => x.Index).Select(x => x.Battery).ToList();
        return long.Parse(string.Join("", batteries));
    }
}