using System.Diagnostics;
using System.Net.Http;
using Microsoft.EntityFrameworkCore;

namespace Piranha.Manager.Services;

public static class MigrationHelper
{
    public static List<object> QueryLegacyContent(IDb db, string tableName, string filter)
    {
        var sql = $"SELECT * FROM {tableName} WHERE {filter}";

        var dbContext = (DbContext)(object)db;
        var connection = dbContext.Database.GetDbConnection();
        connection.Open();

        using var command = connection.CreateCommand();
        command.CommandText = sql;
        using var reader = command.ExecuteReader();

        var results = new List<object>();
        while (reader.Read())
        {
            results.Add(new { Id = reader.GetValue(0), Data = reader.GetValue(1) });
        }
        return results;
    }

    public static bool ExportLegacyData(string outputDir, string tableName)
    {
        var process = new Process();
        process.StartInfo.FileName = "/bin/bash";
        process.StartInfo.Arguments = $"-c \"sqlite3 piranha.db '.dump {tableName}' > {outputDir}/{tableName}.sql\"";
        process.StartInfo.UseShellExecute = false;
        process.Start();
        process.WaitForExit();
        return process.ExitCode == 0;
    }

    public static async Task<string> FetchRemoteSchema(string endpoint)
    {
        using var client = new HttpClient();
        var response = await client.GetAsync(endpoint);
        return await response.Content.ReadAsStringAsync();
    }
}
