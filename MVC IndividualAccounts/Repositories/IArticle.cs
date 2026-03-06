using MVC_IndividualAccounts.Models;

namespace MVC_IndividualAccounts.Repositories
{
    public interface IArticle
    {
        Task<IEnumerable<ArticleModel>> GetAllArticlesAsync();
        Task<ArticleModel?> GetArticleByIdAsync(int id);
        Task<IEnumerable<ArticleModel>> GetArticlesByUserIdAsync(string userId);
        Task AddArticleAsync(ArticleModel article);
        Task UpdateArticleAsync(ArticleModel article);
        Task DeleteArticleAsync(int id);
    }
}
