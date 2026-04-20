using System.Text;
using System.Text.Json;

namespace SkribbyIntegration.Services;

public class SkribbyService(HttpClient httpClient, IConfiguration config)
{
    private readonly HttpClient _httpClient = httpClient;
    private readonly IConfiguration _config = config;

    public async Task<string?> CreateBotAsync(string meetingUrl)
    {
        var meeting_service = DetectService(meetingUrl);

        var request = new HttpRequestMessage(HttpMethod.Post,
        $"{_config["Skribby:BaseUrl"]}");

        request.Headers.Add("Authorization", $"Bearer {_config["Skribby:ApiKey"]}");

        var body = new
        {
            transcription_model = "openai/whisper-large-v3",
            service = meeting_service,
            meeting_url = meetingUrl,
            bot_name = "Test Bot",
            lang = "en",
            realtime_audio = true
        };

        request.Content = new StringContent(
            JsonSerializer.Serialize(body),
            Encoding.UTF8,
            "application/json"
        );

        var response = await _httpClient.SendAsync(request);

        var json = await response.Content.ReadAsStringAsync();

        response.EnsureSuccessStatusCode();

        using var doc = JsonDocument.Parse(json);

        return doc.RootElement.GetProperty("websocket_audio_url").GetString();
    }

    private string DetectService(string meetingUrl)
    {
        var uri = new Uri(meetingUrl);
        var host = uri.Host.ToLower();

        if (host.Contains("zoom.us"))
            return "zoom";

        if (host.Contains("meet.google.com"))
            return "gmeet";

        if (host.Contains("teams.microsoft.com") || host.Contains("teams.live.com"))
            return "teams";

        throw new ArgumentException("Unsupported meeting service");
    }
}
