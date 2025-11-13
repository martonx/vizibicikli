using Vizibicikli;

var lines = File.ReadAllLines("vizibicikli.csv");
var rents = new List<Rent>();

foreach (var line in lines.Skip(1))
{
    var data = line.Split(',');
    var rent = new Rent
    {
        Name = data[0].Trim(),
        Id = data[1].Trim(),
        StartTime = new TimeOnly(int.Parse(data[2]), int.Parse(data[3])),
        EndTime = new TimeOnly(int.Parse(data[4]), int.Parse(data[5]))
    };

    var elapsedMinutes = (rent.EndTime - rent.StartTime).TotalMinutes;
    rent.DurationInHalfHours = (int)Math.Ceiling(elapsedMinutes / 30);

    rents.Add(rent);
}

var rentGroups = rents.GroupBy(r => r.Id)
    .Select(g => new
    {
        Id = g.Key,
        TotalDuration = g.Sum(r => r.DurationInHalfHours),
        TotalIncome = g.Sum(r => r.Income)
    });

var topRent = rentGroups.OrderByDescending(g => g.TotalDuration).First();
Console.WriteLine($"1. feladat: A legtöbbet használt vizibicikli azonosítója: {topRent.Id}, futás ideje: {topRent.TotalDuration}, bevétele: {topRent.TotalIncome} Ft");

while (true)
{
    Console.Write("2. feladat: Kérem a vizibicikli azonosítóját (A-F, exit - kliépés): ");
    var inputId = Console.ReadLine()?.ToUpper();

    if (inputId == "exit")
        Environment.Exit(0);

    if (!rentGroups.Any(r => r.Id == inputId))
    {
        Console.Write("Hibás azonosító! Kérem, adjon meg egy érvényes vizibicikli azonosítót (A-F): ");
        continue;
    }
    
    var selectedRent = rentGroups.Single(r => r.Id == inputId);
    Console.WriteLine($"A kiválasztott vizibicikli azonosítója: {selectedRent.Id}, futás ideje: {selectedRent.TotalDuration}, bevétele: {selectedRent.TotalIncome} Ft");
}