using Arkitektur.WebUI.DTOs.AboutDtos;
using Arkitektur.WebUI.Services.AboutServices;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Arkitektur.WebUI.Areas.Admin.Controllers
{
    [Area("Admin")]
    [Authorize]
    public class AboutController(IAboutApiService _aboutService) : Controller
    {
        public async Task<IActionResult> Index()
        {
            try
            {
                var abouts = await _aboutService.GetAllAsync();
                if (abouts is null || !abouts.IsSuccessful)
                {
                    // Hata durumunda boş liste döndür; ayrıca kullanıcıya bilgi göstermek isterseniz TempData kullanın.
                    TempData["Error"] = "About listesi alınamadı.";
                    return View(new List<ResultAboutDto>());
                }

                return View(abouts.Data);
            }
            catch (Exception ex)
            {
                // Burada bir loglama mekanizmanız varsa ex.Message/stacktrace'i loglayın.
                TempData["Error"] = "Sunucu hatası: " + ex.Message;
                return View(new List<ResultAboutDto>());
            }
        }
        public IActionResult CreateAbout()
        {
            return View();
        }
        [HttpPost]
        public async Task<IActionResult> CreateAbout(CreateAboutDto aboutDto)
        {
            await _aboutService.CreateAsync(aboutDto);
            return RedirectToAction(nameof(Index));
        }
        public async Task<IActionResult> UpdateAbout(int id)
        {
            var response = await _aboutService.GetByIdAsync(id);
            return View(response.Data);
        }
        [HttpPost]
        public async Task<IActionResult> UpdateAbout(UpdateAboutDto aboutDto)
        {
            await _aboutService.UpdateAsync(aboutDto);
            return RedirectToAction(nameof(Index));
        }
        public async Task<IActionResult> DeleteAbout(int id)
        {
            await _aboutService.DeleteAsync(id);
            return RedirectToAction(nameof(Index));
        }
    }
}