using Microsoft.AspNetCore.Mvc;
using ProjectNotification.DTOs;

[ApiController]
[Route("api/[controller]")]
public class NotificationController : ControllerBase
{
    private readonly NotificationManager _manager;

    public NotificationController(NotificationManager manager)
    {
        _manager = manager;
    }

    [HttpPost]
    public IActionResult Send([FromBody] NotificationRequest request)
    {
        _manager.SendNotification(request.Message, request.Channel);

        return Ok("Notificação enviada!");
    }
}