using System.Data;
using Microsoft.EntityFrameworkCore;

namespace CoffeeShopApp.Data;

public static class DatabaseInitializer
{
    public static async Task InitializeAsync(CoffeeShopContext context, IServiceProvider services)
    {
        var created = await context.Database.EnsureCreatedAsync();

        if (!created)
            await PatchLegacySchemaAsync(context);

        await RecordMigrationAsync(context, "20250608120100_AddImagePathToCoffeeItems");

        SeedData.Initialize(services);
    }

    private static async Task PatchLegacySchemaAsync(CoffeeShopContext context)
    {
        await EnsureColumnAsync(context, "CoffeeItems", "ImagePath", "TEXT");
        await EnsureColumnAsync(context, "Orders", "UserId", "TEXT");
    }

    private static async Task EnsureColumnAsync(
        CoffeeShopContext context, string table, string column, string sqlType)
    {
        var connection = context.Database.GetDbConnection();
        if (connection.State != ConnectionState.Open)
            await connection.OpenAsync();

        if (!await TableExistsAsync(connection, table))
            return;

        await using var checkCmd = connection.CreateCommand();
        checkCmd.CommandText = $"PRAGMA table_info(\"{table}\")";

        var hasColumn = false;
        await using (var reader = await checkCmd.ExecuteReaderAsync())
        {
            while (await reader.ReadAsync())
            {
                var name = reader.GetString(1);
                if (string.Equals(name, column, StringComparison.OrdinalIgnoreCase))
                {
                    hasColumn = true;
                    break;
                }
            }
        }

        if (!hasColumn)
        {
            await using var alterCmd = connection.CreateCommand();
            alterCmd.CommandText = $"ALTER TABLE \"{table}\" ADD COLUMN \"{column}\" {sqlType} NULL";
            await alterCmd.ExecuteNonQueryAsync();
        }
    }

    private static async Task<bool> TableExistsAsync(System.Data.Common.DbConnection connection, string table)
    {
        await using var cmd = connection.CreateCommand();
        cmd.CommandText = "SELECT COUNT(*) FROM sqlite_master WHERE type = 'table' AND name = $name";
        var param = cmd.CreateParameter();
        param.ParameterName = "$name";
        param.Value = table;
        cmd.Parameters.Add(param);
        var count = await cmd.ExecuteScalarAsync();
        return Convert.ToInt64(count) > 0;
    }

    private static async Task RecordMigrationAsync(CoffeeShopContext context, string migrationId)
    {
        await context.Database.ExecuteSqlRawAsync("""
            CREATE TABLE IF NOT EXISTS "__EFMigrationsHistory" (
                "MigrationId" TEXT NOT NULL CONSTRAINT "PK___EFMigrationsHistory" PRIMARY KEY,
                "ProductVersion" TEXT NOT NULL
            );
            """);

        await context.Database.ExecuteSqlInterpolatedAsync($"""
            INSERT OR IGNORE INTO "__EFMigrationsHistory" ("MigrationId", "ProductVersion")
            VALUES ({migrationId}, '9.0.0');
            """);
    }
}
