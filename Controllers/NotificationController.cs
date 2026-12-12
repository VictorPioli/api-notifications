using Microsoft.AspNetCore.Mvc;
using ProjectNotification.DTOs;
using ProjectNotification.Interfaces;
[ApiController]
[Route("api/[controller]")]
public class NotificationController : ControllerBase
{
    private readonly NotificationManager _manager;
    private readonly IEnumerable<INotification> notifications;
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

    [HttpGet]
    public IActionResult List() => Ok(_manager.GerChannels());
}