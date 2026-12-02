using HolidayTracker.Controllers;
using HolidayTracker.Data;
using HolidayTracker.Models;
using HolidayTracker.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.InMemory;
using Microsoft.Extensions.Configuration;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using System.Net;

namespace HolidayTracker.Tests;

[TestClass]
public class HolidayControllerTests
{
    private (HolidayController controller, AppDbContext ctx) CreateController()
    {
        var options = new DbContextOptionsBuilder<AppDbContext>()
            .UseInMemoryDatabase(databaseName: Guid.NewGuid().ToString())
            .Options;
        var ctx = new AppDbContext(options);
        var store = new HolidayStore(ctx);

        var config = new ConfigurationBuilder()
            .AddInMemoryCollection(new Dictionary<string, string?>
            {
                { "Slack:WebhookUrl", "" }
            })
            .Build();
        var http = new HttpClient(new MockHttpMessageHandler(HttpStatusCode.OK));
        var slack = new SlackService(config, http);

        var controller = new HolidayController(store, slack);
        return (controller, ctx);
    }

    [TestMethod]
    public async Task Add_WithPeriod_StoresPeriod_AndUpdateChangesIt()
    {
        var (controller, ctx) = CreateController();
        await controller.Add(new Holiday { Person = "Alice", Date = "2026-05-04", Period = HolidayPeriod.AM });
        Assert.AreEqual(HolidayPeriod.AM, ctx.Holidays.Single().Period);

        await controller.Add(new Holiday { Person = "Alice", Date = "2026-05-04", Period = HolidayPeriod.PM });
        Assert.AreEqual(1, ctx.Holidays.Count());
        Assert.AreEqual(HolidayPeriod.PM, ctx.Holidays.Single().Period);
    }

    [TestMethod]
    public void GetAll_ReturnsOverlaps_AmPmNotOverlapping_AmAmOverlapping()
    {
        var (controller, ctx) = CreateController();
        ctx.Holidays.AddRange(
            new Holiday { Person = "Alice", Date = "2026-05-04", Period = HolidayPeriod.AM },
            new Holiday { Person = "Bob", Date = "2026-05-04", Period = HolidayPeriod.PM },
            new Holiday { Person = "Alice", Date = "2026-05-05", Period = HolidayPeriod.AM },
            new Holiday { Person = "Bob", Date = "2026-05-05", Period = HolidayPeriod.AM });
        ctx.SaveChanges();

        var value = ((OkObjectResult)controller.GetAll()).Value!;
        var overlaps = (Dictionary<string, List<string>>)value.GetType().GetProperty("overlaps")!.GetValue(value)!;

        Assert.IsFalse(overlaps.ContainsKey("2026-05-04"));
        Assert.IsTrue(overlaps.ContainsKey("2026-05-05"));
    }

    [TestMethod]
    public void Json_PeriodDeserialisation_DefaultsToFull_AndRejectsInvalid()
    {
        var options = new System.Text.Json.JsonSerializerOptions(System.Text.Json.JsonSerializerDefaults.Web);
        options.Converters.Add(new System.Text.Json.Serialization.JsonStringEnumConverter(allowIntegerValues: false));

        var legacy = System.Text.Json.JsonSerializer.Deserialize<Holiday>("{\"person\":\"A\",\"date\":\"2026-05-04\"}", options)!;
        Assert.AreEqual(HolidayPeriod.Full, legacy.Period);
        Assert.AreEqual(HolidayPeriod.AM,
            System.Text.Json.JsonSerializer.Deserialize<Holiday>("{\"period\":\"AM\"}", options)!.Period);
        Assert.ThrowsException<System.Text.Json.JsonException>(() =>
            System.Text.Json.JsonSerializer.Deserialize<Holiday>("{\"period\":\"Lunch\"}", options));
        Assert.ThrowsException<System.Text.Json.JsonException>(() =>
            System.Text.Json.JsonSerializer.Deserialize<Holiday>("{\"period\":1}", options));
    }

    [TestMethod]
    public async Task Add_ValidHoliday_ShouldReturnOk()
    {
        var (controller, _) = CreateController();
        var holiday = new Holiday { Person = "Alice", Date = "2024-12-25" };

        var result = await controller.Add(holiday);

        Assert.IsInstanceOfType(result, typeof(OkResult));
    }

    [TestMethod]
    public async Task Add_ValidHoliday_ShouldPersistToDatabase()
    {
        var (controller, ctx) = CreateController();
        var holiday = new Holiday { Person = "Alice", Date = "2024-12-25" };

        await controller.Add(holiday);

        Assert.AreEqual(1, ctx.Holidays.Count());
    }

    [TestMethod]
    public void GetAll_ShouldReturnHolidaysAndTeam()
    {
        var (controller, _) = CreateController();

        var result = controller.GetAll() as OkObjectResult;

        Assert.IsNotNull(result);
        Assert.IsNotNull(result.Value);
    }

    [TestMethod]
    public void Remove_ExistingHoliday_ShouldReturnOk()
    {
        var (controller, ctx) = CreateController();
        ctx.Holidays.Add(new Holiday { Person = "Alice", Date = "2024-12-25" });
        ctx.SaveChanges();

        var result = controller.Remove("Alice", "2024-12-25");

        Assert.IsInstanceOfType(result, typeof(OkResult));
    }

    [TestMethod]
    public void AddMember_NewMember_ShouldReturnOk()
    {
        var (controller, _) = CreateController();

        var result = controller.AddMember("Alice");

        Assert.IsInstanceOfType(result, typeof(OkResult));
    }

    [TestMethod]
    public void RemoveMember_ExistingMember_ShouldReturnOk()
    {
        var (controller, ctx) = CreateController();
        ctx.TeamMembers.Add(new TeamMember { Name = "Alice" });
        ctx.SaveChanges();

        var result = controller.RemoveMember("Alice");

        Assert.IsInstanceOfType(result, typeof(OkResult));
    }
    [TestMethod]
    public async Task Add_DuplicateHoliday_ShouldStillReturnOk()
    {
        var (controller, _) = CreateController();
        var holiday = new Holiday { Person = "Alice", Date = "2024-12-25" };

        await controller.Add(holiday);
        var result = await controller.Add(holiday);

        Assert.IsInstanceOfType(result, typeof(OkResult));
    }

    [TestMethod]
    public void Remove_NonExistentHoliday_ShouldReturnOk()
    {
        var (controller, _) = CreateController();

        var result = controller.Remove("Alice", "2024-12-25");

        Assert.IsInstanceOfType(result, typeof(OkResult));
    }

    [TestMethod]
    public void RemoveMember_NonExistentMember_ShouldReturnOk()
    {
        var (controller, _) = CreateController();

        var result = controller.RemoveMember("Nobody");

        Assert.IsInstanceOfType(result, typeof(OkResult));
    }

    [TestMethod]
    public async Task Add_MultipleHolidaysForSamePerson_ShouldPersistAll()
    {
        var (controller, ctx) = CreateController();

        await controller.Add(new Holiday { Person = "Alice", Date = "2024-12-23" });
        await controller.Add(new Holiday { Person = "Alice", Date = "2024-12-24" });
        await controller.Add(new Holiday { Person = "Alice", Date = "2024-12-25" });

        Assert.AreEqual(3, ctx.Holidays.Count());
    }

    [TestMethod]
    public async Task Add_HolidaysForDifferentPeople_ShouldPersistAll()
    {
        var (controller, ctx) = CreateController();

        await controller.Add(new Holiday { Person = "Alice", Date = "2024-12-25" });
        await controller.Add(new Holiday { Person = "Bob", Date = "2024-12-25" });

        Assert.AreEqual(2, ctx.Holidays.Count());
    }

    [TestMethod]
    public void RemoveMember_ShouldAlsoRemoveTheirHolidays()
    {
        var (controller, ctx) = CreateController();
        ctx.TeamMembers.Add(new TeamMember { Name = "Alice" });
        ctx.Holidays.Add(new Holiday { Person = "Alice", Date = "2024-12-25" });
        ctx.SaveChanges();

        controller.RemoveMember("Alice");

        Assert.AreEqual(0, ctx.Holidays.Count());
        Assert.AreEqual(0, ctx.TeamMembers.Count());
    }
}