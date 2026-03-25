using KB.ABZ.WebUi.Utils;
using KB.MediTrust.Models;
using KB.MediTrust.Models.Entities;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace KB.MediTrust.Areas.ManagementArea.Controllers
{
    [Area("ManagementArea")]
    public class HomePagesController : Controller
    {
        private readonly MediTrustDbContext _context;
        private readonly IWebHostEnvironment _env;

        public HomePagesController(MediTrustDbContext context, IWebHostEnvironment env)
        {
            _context = context;
            _env = env;
        }
        public async Task<IActionResult> Index()
        {
            var model = await _context.HomePages.FirstOrDefaultAsync();

            if (model == null)
            {
                await _context.HomePages.AddAsync(new HomePage

                {
                    Id = Guid.NewGuid(),
                });
                await _context.SaveChangesAsync();
                model = await _context.HomePages.FirstOrDefaultAsync();
            }

            return View(model);
        }
        public async Task<IActionResult> Edit()
        {
            return View(await _context.HomePages.FirstOrDefaultAsync());
        }
        [HttpPost]
        public async Task<IActionResult> Edit(HomePage model, IFormFile? bannerImg, IFormFile? aboutImg)
        {
            if (ModelState.IsValid)
            {
                if (bannerImg != null)
                {
                    if (!string.IsNullOrWhiteSpace(model.BannerImageUrl))
                        await FileUploader.DeleteAsync(_env, model.BannerImageUrl);

                    model.BannerImageUrl = await FileUploader.UploadAsync(_env, bannerImg);
                }

                if (aboutImg != null)
                {
                    if (!string.IsNullOrWhiteSpace(model.AboutImageUrl))
                        await FileUploader.DeleteAsync(_env, model.AboutImageUrl);

                    model.AboutImageUrl = await FileUploader.UploadAsync(_env, aboutImg);
                }


                _context.HomePages.Update(model);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            return View(model);
        }

    }
}


