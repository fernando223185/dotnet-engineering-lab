var match = new List<Match>
{
    new Match
    {
        Id = 1,
        Player = "Alice",
        Points = 150,
        Status = "Completed"
    },
    new Match
    {
        Id = 2,
        Player = "Bob",
        Points = 200,
        Status = "Completed"
    },
    new Match
    {
        Id = 3,
        Player = "Alice",
        Points = 100,
        Status = "Completed"
    },
    new Match
    {
        Id = 4,
        Player = "Alice",
        Points = 150,
        Status = "Cancelled"
    }
};

Console.WriteLine($"{"Id",-5}{"Player",-10}{"Points",10}{"Status",10}");

foreach (var m in match)
{
    Console.WriteLine($"{m.Id,-5}{m.Player,-10}{m.Points,10}{m.Status,13}");
}
