using ProjectNotification.Interfaces;
using System.Threading.Channels;

namespace ProjectNotification.Services
{
    public abstract class Notification : INotification
    {
        public abstract string Channel { get; }
        public abstract void Send(string message);
    }
}
