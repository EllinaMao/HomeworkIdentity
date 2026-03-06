using System.ComponentModel.DataAnnotations;

namespace MVC_IndividualAccounts.ViewModels
{
    public class EditArticleViewModel
    {
        public int Id { get; set; }

        [Required]
        [StringLength(200)]
        public string Title { get; set; }

        public string? Description { get; set; }
    }
}
    