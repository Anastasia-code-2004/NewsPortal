using Microsoft.AspNetCore.Localization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Options;
using NewsPortal.Infrastructure.Repositories.NewsRepository;
using NewsPortal.Web.Configuration;


namespace NewsPortal.Web.Controllers
{
    public class HomeController(INewsRepository newsRepository, IOptions<NewsSettings> settings) : Controller
    {
        private readonly INewsRepository _newsRepository = newsRepository;
        private readonly NewsSettings _settings = settings.Value;

        public async Task<IActionResult> Index()
        {
            var latestNews = await _newsRepository.GetLatestAsync(_settings.HomePageCount);
            return View(latestNews);
        }

        [HttpPost]
        public IActionResult SetLanguage(string culture, string returnUrl)
        {
            Response.Cookies.Append(
                CookieRequestCultureProvider.DefaultCookieName,
                CookieRequestCultureProvider.MakeCookieValue(new RequestCulture(culture)),
                new CookieOptions { Expires = DateTimeOffset.UtcNow.AddYears(_settings.LanguageCookieExpirationYears) }
            );

            return LocalRedirect(returnUrl);
        }
    }
}