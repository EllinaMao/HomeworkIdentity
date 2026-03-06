using Microsoft.AspNetCore.Identity;

namespace MVC_IndividualAccounts.ViewModels
{
    public class ProfileViewModel
    {
        public IdentityUser User { get; set; }
        public List<ArticleViewModel> Articles { get; set; } = new List<ArticleViewModel>();
    }
}
