namespace ProjectNotification.Exceptions
{
    public class InvalidNotificationChannelException: Exception
    {
        public InvalidNotificationChannelException(string channel): 
            base($"O canal '{channel}' não é suportado")
        { 
        }
    }
}
