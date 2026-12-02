using HolidayTracker.Models;

namespace HolidayTracker.Services;

public static class OverlapCalculator
{
    public static bool Conflicts(HolidayPeriod a, HolidayPeriod b) =>
        a == HolidayPeriod.Full || b == HolidayPeriod.Full || a == b;

    // Per date, the people who are off at the same time as at least one other person.
    public static Dictionary<string, List<string>> GetOverlaps(IEnumerable<Holiday> holidays)
    {
        var result = new Dictionary<string, List<string>>();
        foreach (var day in holidays.GroupBy(h => h.Date))
        {
            var items = day.ToList();
            var people = items
                .Where(a => items.Any(b => b.Person != a.Person && Conflicts(a.Period, b.Period)))
                .Select(h => h.Person)
                .Distinct()
                .ToList();
            if (people.Count > 1) result[day.Key] = people;
        }
        return result;
    }
}
