using System;
using ProjectNotification.Interfaces;
using ProjectNotification.Services;
using ProjectNotification.Exceptions;

public class NotificationManager
{
    private readonly IEnumerable<INotification> _notification;
    private readonly ILogger<NotificationManager> _logger;
    //Construtor
    public NotificationManager(IEnumerable<INotification> notification, ILogger<NotificationManager> logger)
    {
        _logger = logger;
        _notification = notification;
    }

    public void SendNotification(string message, string channel)
    {
            _logger.LogInformation("\"Enviando notificação pelo canal {Channel}",channel);
            var notification = _notification.FirstOrDefault(x => string.Equals(x.Channel, channel, StringComparison.OrdinalIgnoreCase));

            if (notification == null)
                {
                    _logger.LogWarning(
                    "Canal de notificação {Channel} não encontrado",
                     channel
                    );

                    throw new InvalidNotificationChannelException(channel);
                 }
            notification.Send(message);
    }

    public IEnumerable<string> GerChannels()
    {
        return _notification.Select(n => n.Channel).ToList();
    }
}

