using Microsoft.EntityFrameworkCore;
using MVC_IndividualAccounts.Data;
using MVC_IndividualAccounts.Models;

namespace MVC_IndividualAccounts.Repositories
{
    public class ArticleRepository : IArticle
    {
        private readonly ApplicationDbContext _context;

        public ArticleRepository(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<ArticleModel>> GetAllArticlesAsync()
        {
            return await _context.Articles
                .Include(a => a.Author)
                .OrderByDescending(a => a.PublicationDate)
                .ToListAsync();
        }

        public async Task<ArticleModel?> GetArticleByIdAsync(int id)
        {
            return await _context.Articles
                .Include(a => a.Author)
                .FirstOrDefaultAsync(a => a.Id == id);
        }

        public async Task<IEnumerable<ArticleModel>> GetArticlesByUserIdAsync(string userId)
        {
            return await _context.Articles
                .Include(a => a.Author)
                .Where(a => a.Author.Id == userId)
                .OrderByDescending(a => a.PublicationDate)
                .ToListAsync();
        }

        public async Task AddArticleAsync(ArticleModel article)
        {
            await _context.Articles.AddAsync(article);
            await _context.SaveChangesAsync();
        }

        public async Task UpdateArticleAsync(ArticleModel article)
        {
            _context.Articles.Update(article);
            await _context.SaveChangesAsync();
        }

        public async Task DeleteArticleAsync(int id)
        {
            var article = await _context.Articles.FindAsync(id);
            if (article != null)
            {
                _context.Articles.Remove(article);
                await _context.SaveChangesAsync();
            }
        }
    }
}
