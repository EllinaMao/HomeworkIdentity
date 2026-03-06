using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Identity;

namespace MVC_IndividualAccounts.ViewModels
{
    public class ArticleViewModel
    {
        public int Id { get; set; }
        public string Title { get; set; }

        [StringLength(150)]
        public string? Description { get; set; }
         public DateTime PublicationDate { get; set; }
         public string AuthorName { get; set; }

    }
}
