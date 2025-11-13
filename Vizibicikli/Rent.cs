namespace Vizibicikli;

public class Rent
{
    public required string Name { get; set; }
    public required string Id { get; set; }
    public TimeOnly StartTime { get; set; }
    public TimeOnly EndTime { get; set; }
    public int DurationInHalfHours { get; set; }
    public int Income => DurationInHalfHours * 1000;
}
