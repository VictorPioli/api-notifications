namespace ProjectNotification.Services
{
    public class SmsNotification : Notification
    {
        public override string Channel => "Sms";
        public override void Send(string message)
        {
            Console.WriteLine($"Mensagem '{message}' enviada com sucesso por SMS");
        }
    }
}
