using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Text.Json;
using System.Text.Json.Serialization;
using AemEnersolSync.Data;
using AemEnersolSync.Models;

const string BaseUrl = "http://test-demo.aemenersol.com";
const string Username = "user@aemenersol.com";
const string Password = "Test@123";

const string SyncEndpoint = "/api/PlatformWell/GetPlatformWellActual";
//To test the schema resilience, you can comment the line above and uncomment the line below:
//const string SyncEndpoint = "/api/PlatformWell/GetPlatformWellDummy";
using var http = new HttpClient { BaseAddress = new Uri(BaseUrl) };

Console.WriteLine("Logging in...");
var loginResponse = await http.PostAsJsonAsync("/api/Account/Login", new
{
    username = Username,
    password = Password
});
loginResponse.EnsureSuccessStatusCode();

var tokenRaw = (await loginResponse.Content.ReadAsStringAsync()).Trim();
var token = tokenRaw.Trim('"'); 
Console.WriteLine("Login successful.");

http.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);

Console.WriteLine($"Fetching data from {SyncEndpoint}...");
var apiResponse = await http.GetAsync(SyncEndpoint);
apiResponse.EnsureSuccessStatusCode();

var json = await apiResponse.Content.ReadAsStringAsync();

var jsonOptions = new JsonSerializerOptions
{
    PropertyNameCaseInsensitive = true
};

var platformsDto = JsonSerializer.Deserialize<List<PlatformDto>>(json, jsonOptions) ?? new();
Console.WriteLine($"Received {platformsDto.Count} platform(s). Syncing to database...");

using var db = new AppDbContext();
int platformsInserted = 0, platformsUpdated = 0;
int wellsInserted = 0, wellsUpdated = 0;

foreach (var pDto in platformsDto)
{
    if (pDto.Id == null) continue; 

    var existingPlatform = await db.Platforms.FindAsync(pDto.Id.Value);
    if (existingPlatform == null)
    {
        db.Platforms.Add(new Platform
        {
            Id = pDto.Id.Value,
            UniqueName = pDto.UniqueName,
            Latitude = pDto.Latitude,
            Longitude = pDto.Longitude,
            CreatedAt = pDto.CreatedAt,
            UpdatedAt = pDto.UpdatedAt
        });
        platformsInserted++;
    }
    else
    {
        existingPlatform.UniqueName = pDto.UniqueName;
        existingPlatform.Latitude = pDto.Latitude;
        existingPlatform.Longitude = pDto.Longitude;
        existingPlatform.CreatedAt = pDto.CreatedAt;
        existingPlatform.UpdatedAt = pDto.UpdatedAt;
        platformsUpdated++;
    }

    if (pDto.Well == null) continue;

    foreach (var wDto in pDto.Well)
    {
        if (wDto.Id == null) continue;

        var existingWell = await db.Wells.FindAsync(wDto.Id.Value);
        if (existingWell == null)
        {
            db.Wells.Add(new Well
            {
                Id = wDto.Id.Value,
                PlatformId = wDto.PlatformId ?? pDto.Id.Value,
                UniqueName = wDto.UniqueName,
                Latitude = wDto.Latitude,
                Longitude = wDto.Longitude,
                CreatedAt = wDto.CreatedAt,
                UpdatedAt = wDto.UpdatedAt
            });
            wellsInserted++;
        }
        else
        {
            existingWell.PlatformId = wDto.PlatformId ?? pDto.Id.Value;
            existingWell.UniqueName = wDto.UniqueName;
            existingWell.Latitude = wDto.Latitude;
            existingWell.Longitude = wDto.Longitude;
            existingWell.CreatedAt = wDto.CreatedAt;
            existingWell.UpdatedAt = wDto.UpdatedAt;
            wellsUpdated++;
        }
    }
}

await db.SaveChangesAsync();

Console.WriteLine("Sync complete!");
Console.WriteLine($"Platforms -> Inserted: {platformsInserted}, Updated: {platformsUpdated}");
Console.WriteLine($"Wells     -> Inserted: {wellsInserted}, Updated: {wellsUpdated}");

public class PlatformDto
{
    public int? Id { get; set; }
    public string? UniqueName { get; set; }
    public double? Latitude { get; set; }
    public double? Longitude { get; set; }
    public DateTime? CreatedAt { get; set; }
    public DateTime? UpdatedAt { get; set; }

    [JsonPropertyName("well")]
    public List<WellDto>? Well { get; set; }
}

public class WellDto
{
    public int? Id { get; set; }
    public int? PlatformId { get; set; }
    public string? UniqueName { get; set; }
    public double? Latitude { get; set; }
    public double? Longitude { get; set; }
    public DateTime? CreatedAt { get; set; }
    public DateTime? UpdatedAt { get; set; }
}