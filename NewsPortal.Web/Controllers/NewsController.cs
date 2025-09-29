using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Options;
using NewsPortal.Infrastructure.Repositories.NewsRepository;
using NewsPortal.Web.Configuration;
namespace NewsPortal.Web.Controllers;
public class NewsController(INewsRepository newsRepository, IOptions<NewsSettings> settings) : Controller
{
    private readonly INewsRepository _newsRepository = newsRepository;
    private readonly NewsSettings _settings = settings.Value;

    public async Task<IActionResult> Index()
    {
        var news = await _newsRepository.GetLatestAsync(_settings.NewsPageDefaultCount);
        return View(news); 
    }

    public async Task<IActionResult> LoadMore(int skip, int take)
    {
        var news = await _newsRepository.GetRangeAsync(skip, take);
        return PartialView("_NewsListPartial", news);
    }

    public async Task<IActionResult> Details(int id)
    {
        var newsItem = await _newsRepository.GetByIdAsync(id);
        if (newsItem == null) return NotFound();

        return View(newsItem);
    }
}