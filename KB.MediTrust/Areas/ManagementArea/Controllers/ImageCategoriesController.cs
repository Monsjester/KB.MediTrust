using KB.MediTrust.Models;
using KB.MediTrust.Models.Entities;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace KB.MediTrust.Areas.ManagementArea.Controllers
{
    [Area("ManagementArea")]
    public class ImageCategoriesController : Controller
    {
        private readonly MediTrustDbContext _context;
        public ImageCategoriesController(MediTrustDbContext context)
        {
            _context = context;
        }
        public async Task<IActionResult> Index()
        {
            return View(await _context.ImageCategories.ToListAsync());

        }
        public IActionResult Create()
        {


            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]

        public async Task<IActionResult> Create(ImageCategory model)
        {
            if (ModelState.IsValid)
            {
                model.Id = Guid.NewGuid();
                await _context.ImageCategories.AddAsync(model);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            return View(model);

        }
        public async Task<IActionResult> Edit(Guid id)
        {
            var model = await _context.ImageCategories.FindAsync(id);
            if (model == null)
                return RedirectToAction(nameof(Index));
            return View(model);

        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(ImageCategory model)
        {
            if (ModelState.IsValid)
            {
                _context.ImageCategories.Update(model);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            return View(model);
        }
        [HttpPost]
        public async Task<IActionResult> Delete(Guid id)
        {
            var model = await _context.ImageCategories.AsNoTracking()
            .FirstOrDefaultAsync(x => x.Id == id);
            if (model == null)
                return Json(new { message = "Veri bulunamadı.", status = false });
            _context.ImageCategories.Remove(model);
            await _context.SaveChangesAsync();

            return Json(new { message = "Veri silindi.", status = true });

        }

    }
}
