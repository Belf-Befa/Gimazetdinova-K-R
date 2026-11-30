using System.ComponentModel.DataAnnotations;

namespace backend.Dtos
{
    public class LoginRequest
    {
        [Required(ErrorMessage = "Укажите email")]
        [EmailAddress(ErrorMessage = "Некорректный email")]
        public string Email { get; set; } = string.Empty;

        [Required(ErrorMessage = "Укажите пароль")]
        public string Password { get; set; } = string.Empty;
    }
}