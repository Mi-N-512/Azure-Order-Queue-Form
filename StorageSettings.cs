using Microsoft.Extensions.Configuration;
public sealed class StorageConfigurationException : InvalidOperationException
{
    public StorageConfigurationException(string message) : base(message) { }
}
public static class StorageSettings
{
    public static string Require(IConfiguration configuration, string key)
    {
        var value = configuration["AzureStorage:" + key];
        if (string.IsNullOrWhiteSpace(value) || value.StartsWith("REPLACE", StringComparison.OrdinalIgnoreCase))
            throw new StorageConfigurationException("Set AzureStorage:" + key + " in your ignored appsettings.Local.json or environment variables.");
        return value;
    }
}
