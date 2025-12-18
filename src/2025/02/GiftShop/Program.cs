using Range = GiftShop.Range;

Console.WriteLine("--- Day 2: Gift Shop ---");

var input = File.ReadAllText("../../../Input.txt");
var ids = input.Replace("\r\n", "").Split(",").ToList();
var ranges = ids.Select(x => new Range(x)).ToList();
var result = ranges.Sum(x => x.GetSumOfInvalidIds());

Console.WriteLine("--- Part One ---");
Console.WriteLine(result);

Console.WriteLine("--- Part Two ---");