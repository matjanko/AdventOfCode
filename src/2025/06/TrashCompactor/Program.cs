using TrashCompactor;

Console.WriteLine("--- Day 6: Trash Compactor ---");

var input = File.ReadAllLines("../../../Input.txt").ToList();

var numbers = input
    .Take(input.Count - 1)
    .Select(line => line.Split(" ", StringSplitOptions.RemoveEmptyEntries)
        .Select(int.Parse)
        .ToList())
    .ToList();

var operations = input.Last().Split(" ", StringSplitOptions.RemoveEmptyEntries).ToList();

var worksheets = new List<Worksheet>();


Console.WriteLine("--- Part One ---");


Console.WriteLine("--- Part Two ---");









var formatter = new StringFormater();
formatter.PolaczWyrazy("Bogumiła", "Cyrek");
formatter.PolaczWyrazy("Bogumiła", "Cyrek", "Pani");