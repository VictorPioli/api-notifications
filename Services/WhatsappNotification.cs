namespace ProjectNotification.Services
{
    public class WhatsAppNotification : Notification
    {
        public override string Channel => "Whatsapp";
        public override void Send(string message)
        {
            Console.WriteLine($"Mensagem '{message}' enviada com sucesso por Whatsapp");
        }
    }
}
