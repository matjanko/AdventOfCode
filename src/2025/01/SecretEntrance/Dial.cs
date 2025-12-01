namespace SecretEntrance;

public class Dial(List<Rotation> rotations)
{
    public int Password { get; private set; }
    private int _currentPosition;

    public void FindPassword(bool anyClick = false)
    {
        _currentPosition = 50;
        Password = 0;

        foreach (var rotation in rotations)
        {
            Rotate(rotation, anyClick);
        }
    }

    private void Rotate(Rotation rotation, bool anyClick)
    {
        var step = rotation.Direction == Direction.Left ? -1 : 1;

        for (var i = 0; i < rotation.Value; i++)
        {
            _currentPosition = (_currentPosition + step + 100) % 100;

            if (anyClick && _currentPosition == 0)
            {
                Password++;
            }
        }

        if (!anyClick && _currentPosition == 0)
        {
            Password++;
        }
    }
}