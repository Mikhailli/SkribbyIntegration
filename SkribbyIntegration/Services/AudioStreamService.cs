using System.Net.WebSockets;
using NAudio.Wave;

namespace SkribbyIntegration.Services;

public class AudioStreamService
{
    public async Task StartRecording(string wsUrl)
    {
        using var ws = new ClientWebSocket();
        await ws.ConnectAsync(new Uri(wsUrl), CancellationToken.None);

        var buffer = new byte[8192];

        var folder = Path.Combine(AppContext.BaseDirectory, "recordings");
        Directory.CreateDirectory(folder);

        var filePath = Path.Combine(folder, $"audio_{DateTime.UtcNow:yyyyMMdd_HHmmss}.wav");

        var waveFormat = new WaveFormat(16000, 16, 1);

        using var writer = new WaveFileWriter(filePath, waveFormat);

        while (ws.State == WebSocketState.Open)
        {
            using var ms = new MemoryStream();
            WebSocketReceiveResult result;

            do
            {
                result = await ws.ReceiveAsync(buffer, CancellationToken.None);

                if (result.MessageType == WebSocketMessageType.Close)
                    break;

                ms.Write(buffer, 0, result.Count);

            } while (!result.EndOfMessage);

            if (result.MessageType == WebSocketMessageType.Binary)
            {
                var data = ms.ToArray();

                writer.Write(data, 0, data.Length);
                writer.Flush();
            }
        }
    }
}
