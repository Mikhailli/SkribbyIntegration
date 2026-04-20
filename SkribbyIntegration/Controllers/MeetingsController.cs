using Microsoft.AspNetCore.Mvc;
using SkribbyIntegration.Models;
using SkribbyIntegration.Services;

namespace SkribbyIntegration.Controllers;

[ApiController]
[Route("api/meetings")]
public class MeetingsController(SkribbyService skribbyService,
                          AudioStreamService audioService) : ControllerBase
{
    private readonly SkribbyService _skribbyService = skribbyService;
    private readonly AudioStreamService _audioService = audioService;

    [HttpPost]
    public async Task<IActionResult> Create([FromBody] CreateMeetingRequest request)
    {
        try
        {
            var wsUrl = await _skribbyService.CreateBotAsync(request.MeetingUrl);

            if (wsUrl is null)
            {
                return StatusCode(500, "Не удалось подключиться к WebSocket-стриму");
            }

            _ = Task.Run(() => _audioService.StartRecording(wsUrl));

            return Ok(new
            {
                wsUrl,
                status = "started"
            });
        }
        catch (Exception ex)
        {
            Console.WriteLine("ERROR:");
            Console.WriteLine(ex);

            return StatusCode(500, ex.Message);
        }
    }
}
