using System.ComponentModel.DataAnnotations;

namespace MVC_IndividualAccounts.ViewModels
{
    public class DetailsArticleViewModel
    {
        public int Id { get; set; }

        [Required]
        [StringLength(200)]
        public string Title { get; set; }

        public string? Description { get; set; }

        public DateTime PublicationDate { get; set; }

        public string AuthorName { get; set; }
    }
}
