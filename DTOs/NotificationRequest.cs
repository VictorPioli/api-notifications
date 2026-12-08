using System.ComponentModel.DataAnnotations;

namespace ProjectNotification.DTOs
{
    public class NotificationRequest
    {
        [Required(ErrorMessage = "A mensagem é obrigatória")]
        [MaxLength(500, ErrorMessage = "A mensagem deve ter no máximo 500 caracteres")]
        public string Message { get; set; } = string.Empty;

        [Required(ErrorMessage = "O canal é obrigatório")]
        public string Channel { get; set; } = string.Empty;
    }
}
