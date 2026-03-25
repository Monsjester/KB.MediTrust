using KB.ABZ.WebUi.Utils;
using KB.MediTrust.Models;
using KB.MediTrust.Models.Entities;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace KB.MediTrust.Areas.ManagementArea.Controllers
{
    [Area("ManagementArea")]
    public class GalleryImagesController : Controller
    {
        private readonly MediTrustDbContext _context;
        private readonly IWebHostEnvironment _env;

        public GalleryImagesController(MediTrustDbContext context, IWebHostEnvironment env)
        {
            _context = context;
            _env = env;
        }
        public async Task<IActionResult> Index()
        {
            return View(await _context.GalleryImages.ToListAsync());

        }
        public async Task<IActionResult> Create()
        {
            var categories = await _context
                 .ImageCategories
                 .AsNoTracking()
                 .ToListAsync();

            if (categories == null || categories.Count <= 0)
                return RedirectToAction("Index", "ImageCategories");

            ViewBag.Cat = new SelectList(categories, nameof(ImageCategory.Id), nameof(ImageCategory.Name));

            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]

        public async Task<IActionResult> Create(GalleryImage model, IFormFile? Img)
        {
            if (ModelState.IsValid)
            {
                if (Img != null)
                    model.ImageUrl = await FileUploader.UploadAsync(_env, Img);

                model.Id = Guid.NewGuid();
                await _context.GalleryImages.AddAsync(model);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }

            ViewBag.Cat = new SelectList(await _context
                .ImageCategories
                .AsNoTracking()
                .ToListAsync(),
                nameof(ImageCategory.Id),
                nameof(ImageCategory.Name),
                model.ImageCategoryId);


            return View(model);

        }
        public async Task<IActionResult> Edit(Guid id)
        {
            var model = await _context.GalleryImages.FindAsync(id);
            if (model == null)
                return RedirectToAction(nameof(Index));

            ViewBag.Cat = new SelectList(await _context
              .ImageCategories
              .AsNoTracking()
              .ToListAsync(),
              nameof(ImageCategory.Id),
              nameof(ImageCategory.Name),
              model.ImageCategoryId);

            return View(model);

        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(GalleryImage model, IFormFile? Img)
        {
            if (ModelState.IsValid)
            {
                if (Img != null)
                {
                    if (!string.IsNullOrWhiteSpace(model.ImageUrl))
                        await FileUploader.DeleteAsync(_env, model.ImageUrl);

                    model.ImageUrl = await FileUploader.UploadAsync(_env, Img);
                }

                _context.GalleryImages.Update(model);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }

            ViewBag.Cat = new SelectList(await _context
              .ImageCategories
              .AsNoTracking()
              .ToListAsync(),
              nameof(ImageCategory.Id),
              nameof(ImageCategory.Name),
              model.ImageCategoryId);

            return View(model);
        }
        [HttpPost]
        public async Task<IActionResult> Delete(Guid id)
        {
            var model = await _context.GalleryImages.AsNoTracking()
            .FirstOrDefaultAsync(x => x.Id == id);
            if (model == null)
                return Json(new { message = "Veri bulunamadı.", status = false });
            _context.GalleryImages.Remove(model);
            await _context.SaveChangesAsync();

            return Json(new { message = "Veri silindi.", status = true });

        }

    }
}
