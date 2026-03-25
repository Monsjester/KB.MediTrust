using KB.ABZ.WebUi.Utils;
using KB.MediTrust.Models;
using KB.MediTrust.Models.Entities;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace KB.MediTrust.Areas.ManagementArea.Controllers
{
    [Area("ManagementArea")]
    public class TestimonialsController : Controller
    {
        private readonly MediTrustDbContext _context;
        private readonly IWebHostEnvironment _env;

        public TestimonialsController(MediTrustDbContext context, IWebHostEnvironment env)
        {
            _context = context;
            _env = env;
        }
        public async Task<IActionResult> Index()
        {
            return View(await _context.Testimonials.ToListAsync());

        }
        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]

        public async Task<IActionResult> Create(Testimonial model, IFormFile? Img)
        {
            if (ModelState.IsValid)
            {
                if (Img is not null)
                    model.AuthorImageUrl = await FileUploader.UploadAsync(_env, Img);

                model.Id = Guid.NewGuid();
                await _context.Testimonials.AddAsync(model);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            return View(model);

        }
        public async Task<IActionResult> Edit(Guid id)
        {
            var model = await _context.Testimonials.FindAsync(id);
            if (model == null)
                return RedirectToAction(nameof(Index));
            return View(model);

        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(Testimonial model, IFormFile? Img)
        {
            if (ModelState.IsValid)
            {
                if (Img is not null)
                {
                    if (!string.IsNullOrWhiteSpace(model.AuthorImageUrl))
                        await FileUploader.DeleteAsync(_env, model.AuthorImageUrl);

                    model.AuthorImageUrl = await FileUploader.UploadAsync(_env, Img);
                }

                _context.Testimonials.Update(model);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            return View(model);
        }
        [HttpPost]
        public async Task<IActionResult> Delete(Guid id)
        {
            var model = await _context.Testimonials.AsNoTracking()
            .FirstOrDefaultAsync(x => x.Id == id);
            if (model == null)
                return Json(new { message = "Veri bulunamadı.", status = false });
            _context.Testimonials.Remove(model);
            await _context.SaveChangesAsync();

            return Json(new { message = "Veri silindi.", status = true });

        }

    }
}
