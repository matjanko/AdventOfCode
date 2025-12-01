namespace SecretEntrance;

public class Move(Rotation rotation, int point)
{
    public Rotation Rotation { get; } = rotation;

    public int Point { get; init; } = point;
}