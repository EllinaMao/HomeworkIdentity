using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using MVC_IndividualAccounts.Models;
using MVC_IndividualAccounts.Repositories;
using MVC_IndividualAccounts.ViewModels;

namespace MVC_IndividualAccounts.Controllers
{
    [Authorize]
    public class ProfileController : Controller
    {
        private readonly IArticle _articleRepository;
        private readonly UserManager<IdentityUser> _userManager;

        public ProfileController(IArticle articleRepository, UserManager<IdentityUser> userManager)
        {
            _articleRepository = articleRepository;
            _userManager = userManager;
        }

        public async Task<IActionResult> Index()
        {
            var user = await _userManager.GetUserAsync(User);
            if (user == null)
            {
                return NotFound();
            }

            var articles = await _articleRepository.GetArticlesByUserIdAsync(user.Id);
            var articlesWithCutDescription = GetArticlesWithCutDescription(articles);

            var viewModel = new ProfileViewModel
            {
                User = user,
                Articles = articlesWithCutDescription.ToList()
            };

            return View(viewModel);
        }

        private IEnumerable<ArticleViewModel> GetArticlesWithCutDescription(IEnumerable<ArticleModel> articles, int maxLength = 150)
        {
            return articles.Select(article => new ArticleViewModel
            {
                Id = article.Id,
                Title = article.Title,
                Description = article.Description != null && article.Description.Length > maxLength
                    ? article.Description.Substring(0, maxLength) + "..."
                    : article.Description,
                PublicationDate = article.PublicationDate,
                AuthorName = article.Author.UserName ?? "Неизвестный автор"
            });
        }

        public async Task<IActionResult> Edit()
        {
            var user = await _userManager.GetUserAsync(User);
            if (user == null)
            {
                return NotFound();
            }

            var model = new EditProfileViewModel
            {
                Email = user.Email,
            };

            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(EditProfileViewModel model)
        {
            if (!ModelState.IsValid)
            {
                return View(model);
            }

            var user = await _userManager.GetUserAsync(User);
            if (user == null)
            {
                return NotFound();
            }

            user.Email = model.Email;

            var result = await _userManager.UpdateAsync(user);

            if (result.Succeeded)
            {
                return RedirectToAction(nameof(Index));
            }

            foreach (var error in result.Errors)
            {
                ModelState.AddModelError(string.Empty, error.Description);
            }

            return View(model);
        }
    }
}
