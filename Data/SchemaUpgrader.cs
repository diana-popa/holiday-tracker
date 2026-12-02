using Microsoft.EntityFrameworkCore;

namespace HolidayTracker.Data;

public static class SchemaUpgrader
{
    // EnsureCreated never alters existing tables, so older databases need the Period column added.
    public static void Upgrade(AppDbContext db)
    {
        if (!db.Database.IsRelational()) return;

        var conn = db.Database.GetDbConnection();
        var opened = conn.State != System.Data.ConnectionState.Open;
        if (opened) conn.Open();
        try
        {
            using var check = conn.CreateCommand();
            check.CommandText = "SELECT COUNT(*) FROM pragma_table_info('Holidays') WHERE name = 'Period'";
            if (Convert.ToInt32(check.ExecuteScalar()) > 0) return;

            using var alter = conn.CreateCommand();
            alter.CommandText = "ALTER TABLE Holidays ADD COLUMN Period TEXT NOT NULL DEFAULT 'Full'";
            alter.ExecuteNonQuery();
        }
        finally
        {
            if (opened) conn.Close();
        }
    }
}
