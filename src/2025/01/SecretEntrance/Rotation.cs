namespace SecretEntrance;

public class Rotation(string input)
{
    public Direction Direction { get; } = input[0] == 'L' ? Direction.Left : Direction.Right;
    public int Value { get; } = int.Parse(input[1..]);
}