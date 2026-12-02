using HolidayTracker.Data;
using HolidayTracker.Models;
using HolidayTracker.Services;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace HolidayTracker.Tests;

[TestClass]
public class HalfDayTests
{
    private static Holiday H(string person, string date, HolidayPeriod p) =>
        new() { Person = person, Date = date, Period = p };

    private static AppDbContext InMemory()
    {
        var options = new DbContextOptionsBuilder<AppDbContext>()
            .UseInMemoryDatabase(Guid.NewGuid().ToString()).Options;
        return new AppDbContext(options);
    }

    // ---- Overlap logic ----
    [DataTestMethod]
    [DataRow(HolidayPeriod.Full, HolidayPeriod.Full, true)]
    [DataRow(HolidayPeriod.Full, HolidayPeriod.AM, true)]
    [DataRow(HolidayPeriod.PM, HolidayPeriod.Full, true)]
    [DataRow(HolidayPeriod.AM, HolidayPeriod.AM, true)]
    [DataRow(HolidayPeriod.PM, HolidayPeriod.PM, true)]
    [DataRow(HolidayPeriod.AM, HolidayPeriod.PM, false)]
    [DataRow(HolidayPeriod.PM, HolidayPeriod.AM, false)]
    public void Conflicts_FollowsHalfDayRules(HolidayPeriod a, HolidayPeriod b, bool expected) =>
        Assert.AreEqual(expected, OverlapCalculator.Conflicts(a, b));

    [TestMethod]
    public void GetOverlaps_AmAndPm_NoOverlap()
    {
        var result = OverlapCalculator.GetOverlaps(new[]
        {
            H("Alice", "2026-05-04", HolidayPeriod.AM), H("Bob", "2026-05-04", HolidayPeriod.PM)
        });
        Assert.AreEqual(0, result.Count);
    }

    [TestMethod]
    public void GetOverlaps_ThreePeople_OnlyConflictingListed()
    {
        var result = OverlapCalculator.GetOverlaps(new[]
        {
            H("Alice", "2026-05-04", HolidayPeriod.AM),
            H("Bob", "2026-05-04", HolidayPeriod.AM),
            H("Carlos", "2026-05-04", HolidayPeriod.PM)
        });
        CollectionAssert.AreEquivalent(new[] { "Alice", "Bob" }, result["2026-05-04"]);
    }

    [TestMethod]
    public void GetOverlaps_FullDayWithHalfDay_BothListed()
    {
        var result = OverlapCalculator.GetOverlaps(new[]
        {
            H("Alice", "2026-05-04", HolidayPeriod.Full), H("Bob", "2026-05-04", HolidayPeriod.PM)
        });
        CollectionAssert.AreEquivalent(new[] { "Alice", "Bob" }, result["2026-05-04"]);
    }

    [TestMethod]
    public void GetOverlaps_DifferentDatesOrSinglePerson_NoOverlap()
    {
        var result = OverlapCalculator.GetOverlaps(new[]
        {
            H("Alice", "2026-05-04", HolidayPeriod.Full), H("Bob", "2026-05-05", HolidayPeriod.Full)
        });
        Assert.AreEqual(0, result.Count);
    }

    // ---- Store / data ----
    [TestMethod]
    public void Holiday_DefaultPeriod_IsFull()
    {
        var ctx = InMemory();
        new HolidayStore(ctx).Add(new Holiday { Person = "Alice", Date = "2026-05-04" });
        Assert.AreEqual(HolidayPeriod.Full, ctx.Holidays.Single().Period);
    }

    [TestMethod]
    public void Add_ExistingDayWithNewPeriod_UpdatesWithoutDuplicate()
    {
        var ctx = InMemory();
        var store = new HolidayStore(ctx);
        store.Add(H("Alice", "2026-05-04", HolidayPeriod.Full));
        store.Add(H("Alice", "2026-05-04", HolidayPeriod.AM));
        Assert.AreEqual(1, ctx.Holidays.Count());
        Assert.AreEqual(HolidayPeriod.AM, ctx.Holidays.Single().Period);
    }

    [TestMethod]
    public void Period_IsPersistedAsText_AndRoundTrips()
    {
        var path = Path.Combine(Path.GetTempPath(), $"ht-{Guid.NewGuid():N}.db");
        try
        {
            using (var db = Sqlite(path))
            {
                db.Database.EnsureCreated();
                new HolidayStore(db).Add(H("Alice", "2026-05-04", HolidayPeriod.PM));
            }
            using (var db = Sqlite(path))
                Assert.AreEqual(HolidayPeriod.PM, db.Holidays.Single().Period);
            using var conn = new SqliteConnection($"Data Source={path};Pooling=False");
            conn.Open();
            using var cmd = conn.CreateCommand();
            cmd.CommandText = "SELECT Period FROM Holidays";
            Assert.AreEqual("PM", cmd.ExecuteScalar());
        }
        finally { Cleanup(path); }
    }

    // ---- Migration ----
    private static AppDbContext Sqlite(string path) =>
        new(new DbContextOptionsBuilder<AppDbContext>().UseSqlite($"Data Source={path};Pooling=False").Options);

    private static void Cleanup(string path)
    {
        SqliteConnection.ClearAllPools();
        if (File.Exists(path)) File.Delete(path);
    }

    private static void CreateOldSchema(string path)
    {
        using var conn = new SqliteConnection($"Data Source={path};Pooling=False");
        conn.Open();
        using var cmd = conn.CreateCommand();
        cmd.CommandText = @"CREATE TABLE Holidays (Id INTEGER PRIMARY KEY AUTOINCREMENT, Person TEXT NOT NULL, Date TEXT NOT NULL);
            CREATE TABLE TeamMembers (Id INTEGER PRIMARY KEY AUTOINCREMENT, Name TEXT NOT NULL);
            INSERT INTO Holidays (Person, Date) VALUES ('Alice','2026-05-04'),('Bob','2026-05-05');";
        cmd.ExecuteNonQuery();
    }

    [TestMethod]
    public void SchemaUpgrader_OldDatabase_AddsColumnAndKeepsRowsAsFull()
    {
        var path = Path.Combine(Path.GetTempPath(), $"ht-{Guid.NewGuid():N}.db");
        try
        {
            CreateOldSchema(path);
            using var db = Sqlite(path);
            db.Database.EnsureCreated();
            SchemaUpgrader.Upgrade(db);

            var rows = db.Holidays.ToList();
            Assert.AreEqual(2, rows.Count);
            Assert.IsTrue(rows.All(r => r.Period == HolidayPeriod.Full));
            new HolidayStore(db).Add(H("Carlos", "2026-05-06", HolidayPeriod.AM));
            Assert.AreEqual(3, db.Holidays.Count());
        }
        finally { Cleanup(path); }
    }

    [TestMethod]
    public void SchemaUpgrader_RunTwiceAndOnFreshDatabase_IsNoOp()
    {
        var oldPath = Path.Combine(Path.GetTempPath(), $"ht-{Guid.NewGuid():N}.db");
        var freshPath = Path.Combine(Path.GetTempPath(), $"ht-{Guid.NewGuid():N}.db");
        try
        {
            CreateOldSchema(oldPath);
            using (var db = Sqlite(oldPath)) { SchemaUpgrader.Upgrade(db); SchemaUpgrader.Upgrade(db); }
            using (var db = Sqlite(freshPath)) { db.Database.EnsureCreated(); SchemaUpgrader.Upgrade(db); }
        }
        finally { Cleanup(oldPath); Cleanup(freshPath); }
    }

    [TestMethod]
    public void SchemaUpgrader_InMemoryProvider_IsSkipped() => SchemaUpgrader.Upgrade(InMemory());
}
