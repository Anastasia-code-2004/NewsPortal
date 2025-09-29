using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Localization;
using NewsPortal.Domain.Entities;
using NewsPortal.Infrastructure.Repositories.NewsRepository;
using NewsPortal.Web.Models;
using NewsPortal.Web.Services.FileService;

namespace NewsPortal.Web.Controllers
{
    [Authorize(Roles = "Admin")]
    public class AdminNewsController(INewsRepository newsRepository, IFileService fileService, 
        IStringLocalizer<SharedResource> stringLocalizer) : Controller
    {
        private readonly INewsRepository _newsRepository = newsRepository;
        private readonly IFileService _fileService = fileService;
        private readonly IStringLocalizer<SharedResource>  _stringLocalizer = stringLocalizer;
        public async Task<IActionResult> Index()
        {
            var news = await _newsRepository.GetAllAsync();
            return View(news);
        }
        public IActionResult Create()
        {
            return View(new NewsEditViewModel());
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(NewsEditViewModel vm)
        {
            if (!ModelState.IsValid)
                return View(vm);

            if (vm.Image == null)
            {
                ModelState.AddModelError(nameof(vm.Image), _stringLocalizer["FileIsNull"]);
                return View(vm);
            }

            var saveResult = await _fileService.SaveImageAsync(vm.Image);
            if (!saveResult.Success)
            {
                ModelState.AddModelError(nameof(vm.Image), _stringLocalizer[saveResult.ErrorKey!]);
                return View(vm);
            }

            var news = new News
            {
                TitleRu = vm.TitleRu,
                TitleEn = vm.TitleEn,
                SubtitleRu = vm.SubtitleRu,
                SubtitleEn = vm.SubtitleEn,
                TextRu = vm.TextRu,
                TextEn = vm.TextEn,
                ImagePath = saveResult.FilePath,
                DateTime = DateTime.UtcNow
            };

            await _newsRepository.AddAsync(news);
            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(int id)
        {
            var news = await _newsRepository.GetByIdAsync(id);
            if (news == null) return NotFound();

            if (!string.IsNullOrEmpty(news.ImagePath))
                _fileService.DeleteImage(news.ImagePath);

            await _newsRepository.DeleteAsync(id);
            return RedirectToAction(nameof(Index));
        }

        [HttpGet]
        public async Task<IActionResult> Edit(int id)
        {
            var news = await _newsRepository.GetByIdAsync(id);
            if (news == null) return NotFound();

            var vm = new NewsEditViewModel
            {
                Id = news.Id,
                TitleRu = news.TitleRu,
                TitleEn = news.TitleEn,
                SubtitleRu = news.SubtitleRu,
                SubtitleEn = news.SubtitleEn,
                TextRu = news.TextRu,
                TextEn = news.TextEn,
                ExistingImagePath = news.ImagePath
            };

            return View(vm);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(NewsEditViewModel vm)
        {
            if (!ModelState.IsValid)
                return View(vm);

            var news = await _newsRepository.GetByIdAsync(vm.Id);
            if (news == null) return NotFound();

            if (vm.Image != null)
            {
                var saveResult = await _fileService.SaveImageAsync(vm.Image);
                if (!saveResult.Success)
                {
                    ModelState.AddModelError(nameof(vm.Image), _stringLocalizer[saveResult.ErrorKey!]);
                    return View(vm);
                }

                if (!string.IsNullOrEmpty(news.ImagePath))
                    _fileService.DeleteImage(news.ImagePath);

                news.ImagePath = saveResult.FilePath;
            }

            news.TitleRu = vm.TitleRu;
            news.TitleEn = vm.TitleEn;
            news.SubtitleRu = vm.SubtitleRu;
            news.SubtitleEn = vm.SubtitleEn;
            news.TextRu = vm.TextRu;
            news.TextEn = vm.TextEn;

            await _newsRepository.UpdateAsync(news);
            return RedirectToAction(nameof(Index));
        }

    }
}
