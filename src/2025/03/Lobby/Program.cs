using Lobby;

Console.WriteLine("--- Day 3: Lobby ---");

var inputs = File.ReadAllLines("../../../Input.txt").ToList();
var banks = inputs.Select(x => new BatteryBank(x)).ToList();
var maxTwoVoltages = banks.Select(x => x.GetMaxTwoBatteriesVoltages());
var totalTwoVoltages = maxTwoVoltages.Sum();

Console.WriteLine("--- Part One ---");
Console.WriteLine(totalTwoVoltages);

var maxVoltages = banks.Select(x => x.GetMaxTwelveBatteriesVoltages());
var totalTwelveVoltages = maxVoltages.Sum();

Console.WriteLine("--- Part Two ---");
Console.WriteLine(totalTwelveVoltages);