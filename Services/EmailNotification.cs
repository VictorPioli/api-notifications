namespace ProjectNotification.Services
{
    public class EmailNotification : Notification
    {
        public override string Channel => "Email";
        public override void Send(string message)
        {
            Console.WriteLine($"Mensagem '{message}' enviada com sucesso por Email");
        }
    }
}
