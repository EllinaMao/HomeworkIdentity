using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using MVC_IndividualAccounts.Models;
using MVC_IndividualAccounts.Repositories;
using MVC_IndividualAccounts.ViewModels;

namespace MVC_IndividualAccounts.Controllers
{
    public class ArticlesController : Controller
    {
        private readonly IArticle _articleRepository;
        private readonly UserManager<IdentityUser> _userManager;

        public ArticlesController(IArticle articleRepository, UserManager<IdentityUser> userManager)
        {
            _articleRepository = articleRepository;
            _userManager = userManager;
        }

        public async Task<IActionResult> Index()
        {
            var articles = await _articleRepository.GetAllArticlesAsync();

            var viewModels = articles.Select(article => new ArticleViewModel
            {
                Id = article.Id,
                Title = article.Title,
                Description = CutDescriptionLength(article.Description),
                PublicationDate = article.PublicationDate,
                AuthorName = article.Author.Email
            }).ToList();

            return View(viewModels);
        }

        private string? CutDescriptionLength(string? description, int length = 150)
        {
            if (description != null && description.Length > length)
            {
                return description.Substring(0, length) + "...";
            }
            return description;
        }

        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var article = await _articleRepository.GetArticleByIdAsync(id.Value);

            if (article == null)
            {
                return NotFound();
            }

            var viewModel = new DetailsArticleViewModel
            {
                Id = article.Id,
                Title = article.Title,
                Description = article.Description,
                PublicationDate = article.PublicationDate,
                AuthorName = article.Author.Email
            };

            return View(viewModel);
        }

        [Authorize]
        public IActionResult Create()
        {
            return View();
        }

        [Authorize]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(CreateArticleViewModel viewModel)
        {
            if (ModelState.IsValid)
            {
                var user = await _userManager.GetUserAsync(User);

                var article = new ArticleModel
                {
                    Title = viewModel.Title,
                    Description = viewModel.Description,
                    Author = user,
                    PublicationDate = DateTime.Now
                };

                await _articleRepository.AddArticleAsync(article);
                return RedirectToAction(nameof(Index));
            }
            return View(viewModel);
        }
    }
}
