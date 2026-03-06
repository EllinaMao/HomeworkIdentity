using System.ComponentModel.DataAnnotations;

namespace MVC_IndividualAccounts.ViewModels
{
    public class EditProfileViewModel
    {


        [Required(ErrorMessage = "Email обязателен")]
        [EmailAddress(ErrorMessage = "Некорректный email")]
        [Display(Name = "Email")]
        public string Email { get; set; }


    }
}
