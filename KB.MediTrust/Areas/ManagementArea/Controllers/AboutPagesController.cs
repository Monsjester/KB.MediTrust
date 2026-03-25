using KB.ABZ.WebUi.Utils;
using KB.MediTrust.Models;
using KB.MediTrust.Models.Entities;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;


namespace KB.MediTrust.Areas.ManagementArea.Controllers
{
    [Area("ManagementArea")]
    public class AboutPagesController : Controller
    {
        private readonly MediTrustDbContext _context;
        private readonly IWebHostEnvironment _env;
        public AboutPagesController(MediTrustDbContext context, IWebHostEnvironment env)
        {
            _context = context;
            _env = env;
        }

        public async Task<IActionResult> Index()
        {
            var model = await _context.AboutPages.FirstOrDefaultAsync();

            if (model == null)
            {
                await _context.AboutPages.AddAsync(new AboutPage

                {
                    Id = Guid.NewGuid(),
                });
                await _context.SaveChangesAsync();
                model = await _context.AboutPages.FirstOrDefaultAsync();
            }

            return View(model);
        }
        public async Task<IActionResult> Edit()
        {
            return View(await _context.AboutPages.FirstOrDefaultAsync());
        }
        [HttpPost]
        public async Task<IActionResult> Edit(AboutPage model, IFormFile? mainImg, IFormFile? leftImg, IFormFile? rightImg)
        {
            if (ModelState.IsValid)
            {
                if (mainImg != null)
                {
                    if (!string.IsNullOrWhiteSpace(model.MainImageUrl))
                        await FileUploader.DeleteAsync(_env, model.MainImageUrl);

                    model.MainImageUrl = await FileUploader.UploadAsync(_env, mainImg);
                }

                if (leftImg != null)
                {
                    if (!string.IsNullOrWhiteSpace(model.LeftImageUrl))
                        await FileUploader.DeleteAsync(_env, model.LeftImageUrl);

                    model.LeftImageUrl = await FileUploader.UploadAsync(_env, leftImg);
                }

                if (rightImg != null)
                {
                    if (!string.IsNullOrWhiteSpace(model.RightImageUrl))
                        await FileUploader.DeleteAsync(_env, model.RightImageUrl);

                    model.RightImageUrl = await FileUploader.UploadAsync(_env, rightImg);
                }

                _context.AboutPages.Update(model);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            return View(model);
        }

    }
}
