using System;
using ProjectNotification.Interfaces;
using ProjectNotification.Services;
using ProjectNotification.Exceptions;

public class NotificationManager
{
    private readonly IEnumerable<INotification> _notification;

    //Construtor
    public NotificationManager(IEnumerable<INotification> notification)
    {
        _notification = notification;
    }

    public void SendNotification(string message, string channel)
    {
            var notification = _notification.FirstOrDefault(x => string.Equals(x.Channel, channel, StringComparison.OrdinalIgnoreCase));
            if (notification == null)
        {
            throw new InvalidNotificationChannelException(channel);
        }
            notification.Send(message);
    }
}

