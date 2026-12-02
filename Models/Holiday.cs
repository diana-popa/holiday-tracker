namespace HolidayTracker.Models;

public enum HolidayPeriod { Full = 0, AM = 1, PM = 2 }

public class Holiday
{
    public int Id { get; set; }
    public string Person { get; set; } = "";
    public string Date { get; set; } = "";
    public HolidayPeriod Period { get; set; } = HolidayPeriod.Full;
}

public class TeamMember
{
    public int Id { get; set; }
    public string Name { get; set; } = "";
}
