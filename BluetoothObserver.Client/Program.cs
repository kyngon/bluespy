using System.Net.Http.Headers;
using System.Text;
using System.Text.Json;
using BluetoothObserver.Shared;
using Microsoft.Extensions.Configuration;

// Load config
var config = new ConfigurationBuilder()
    .AddJsonFile("appsettings.json", optional: false)
    .Build();

string serverUrl = config["ServerUrl"] ?? "https://localhost:5001/api/observations";
string apiKey = config["ApiKey"] ?? "YourSuperSecretApiKeyHere";
string clientId = config["ClientId"] ?? "TestClient1";
int sendInterval = int.TryParse(config["SendIntervalSeconds"], out var interval) ? interval : 5;
int recordsPerBatch = int.TryParse(config["RecordsPerBatch"], out var batch) ? batch : 3;

Console.WriteLine($"Sending {recordsPerBatch} records every {sendInterval} seconds to {serverUrl} as {clientId}.");

var httpClient = new HttpClient();
httpClient.DefaultRequestHeaders.Add("X-Api-Key", apiKey);

Random rand = new();

while (true)
{
    var records = Enumerable.Range(0, recordsPerBatch).Select(_ => new
    {
        Timestamp = DateTime.UtcNow,
        BluetoothDeviceId = $"{rand.Next(0x1000000):X6}",
        BluetoothManufacturer = "TestManufacturer",
        ClientId = clientId,
        Rssi = rand.Next(-90, -30),
        DeviceName = $"Device_{rand.Next(1000)}",
        ObservationType = "advertisement",
        Location = "TestLocation",
        Metadata = "{\"test\":true}"
    }).ToList();

    var json = JsonSerializer.Serialize(records);
    var content = new StringContent(json, Encoding.UTF8, "application/json");

    var response = await httpClient.PostAsync(serverUrl, content);
    if (response.IsSuccessStatusCode)
    {
        Console.WriteLine($"[{DateTime.Now}] Sent {records.Count} records successfully.");
    }
    else
    {
        Console.WriteLine($"[{DateTime.Now}] Failed to send records: {response.StatusCode} {await response.Content.ReadAsStringAsync()}");
    }

    await Task.Delay(sendInterval * 1000);
}
