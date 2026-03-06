using Microsoft.AspNetCore.Identity;
using System.ComponentModel.DataAnnotations;

namespace MVC_IndividualAccounts.Models
{
    public class ArticleModel
    {
        [Key]
        public int Id { get; set; }
        [Required]
        [StringLength(200)]
        public string Title { get; set; }
        public string? Description { get; set; }
        [Required]
        public DateTime PublicationDate { get; set; }
        [Required]
        public IdentityUser Author { get; set; }
    }


}

/*
 2) Определите модель для статей блога, которая будет содержать поля, такие как заголовок, описание, дата публикации и автор статьи.
 */