using System.ComponentModel.DataAnnotations;

namespace WebApplication1.ViewModels
{
    public class EditProfileViewModel
    {
        public string Id { get; set; }

        [Required(ErrorMessage = "Email обязателен")]
        [EmailAddress(ErrorMessage = "Некорректный email")]
        public string Email { get; set; }

        [Required(ErrorMessage = "Год обязателен")]
        [Range(1900, 2100, ErrorMessage = "Год должен быть от 1900 до 2100")]
        public int Year { get; set; }
    }
}
