using Azure.Storage.Queues;
using System.Text.Json;
namespace WebToQueue.Services;
public class AzureQueueService
{
    private readonly IConfiguration configuration;
    public AzureQueueService(IConfiguration configuration) { this.configuration = configuration; }
    public async Task SendMessageAsync<T>(T message)
    {
        var queue = new QueueClient(StorageSettings.Require(configuration, "ConnectionString"), StorageSettings.Require(configuration, "QueueName"));
        await queue.CreateIfNotExistsAsync();
        await queue.SendMessageAsync(Convert.ToBase64String(System.Text.Encoding.UTF8.GetBytes(JsonSerializer.Serialize(message))));
    }
}
