using Microsoft.Extensions.Configuration;
using System;
using System.IO;

public static class DbConnectionHelper
{
    private static readonly Lazy<string> _connectionString = new(() =>
    {
        var config = new ConfigurationBuilder()
            .SetBasePath(AppDomain.CurrentDomain.BaseDirectory) // safer than manual Path.Combine
            .AddJsonFile("appsettings.json", optional: false, reloadOnChange: true)
            .Build();

        return config.GetConnectionString("Main")
            ?? throw new InvalidOperationException("Connection string 'Main' not found in appsettings.json.");
    });

    public static string ConnectionString => _connectionString.Value;
}
