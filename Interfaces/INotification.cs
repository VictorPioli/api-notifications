namespace ProjectNotification.Interfaces;

public interface INotification
{
    void Send(string message);
    string Channel { get; }
}
