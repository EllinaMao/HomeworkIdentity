using System.ComponentModel.DataAnnotations;

namespace MVC_IndividualAccounts.ViewModels
{
    public class CreateArticleViewModel
    {
        [Required]
        [StringLength(200)]

        public string Title { get; set; }
        public string? Description { get; set; }
    }
}

