using SecretEntrance;

Console.WriteLine("--- Day 1: Secret Entrance ---");

var inputs = File.ReadAllLines("../../../Input.txt").ToList();
var rotations = inputs.Select(input => new Rotation(input)).ToList();
var dial = new Dial(rotations);
dial.FindPassword();

Console.WriteLine("--- Part One ---");
Console.WriteLine(dial.Password);

dial.FindPassword(anyClick: true);
Console.WriteLine("--- Part Two ---");
Console.WriteLine(dial.Password);