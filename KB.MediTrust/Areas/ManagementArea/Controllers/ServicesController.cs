using KB.ABZ.WebUi.Utils;
using KB.MediTrust.Models;
using KB.MediTrust.Models.Entities;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace KB.MediTrust.Areas.ManagementArea.Controllers
{
    [Area("ManagementArea")]
    public class ServicesController : Controller
    {
        private readonly MediTrustDbContext _context;
        private readonly IWebHostEnvironment _env;

        public ServicesController(MediTrustDbContext context, IWebHostEnvironment env)
        {
            _context = context;
            _env = env;
        }

        public async Task<IActionResult> Index()
        {
            return View(await _context
                .Services
                .Include(x => x.ServiceDetail)
                .ToListAsync());
        }

        public async Task<IActionResult> Detail(Guid id)
        {
            var model = await _context
                .Services
                .Include(x => x.ServiceDetail)
                .Include(x => x.Category)
                .FirstOrDefaultAsync(x => x.Id == id);

            if (model == null)
                return RedirectToAction(nameof(Index));

            return View(model);
        }

        public IActionResult Create()
        {
            Guid id = Guid.NewGuid();
            var model = new Service
            {
                Id = id,
                ServiceDetail = new ServiceDetail
                {
                    Id = id,
                }
            };

            ViewBag.Categories = new SelectList(_context
                .ServiceCategories
                .ToList(), "Id", "Name");

            return View(model);
        }

        [HttpPost, ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Service model, IFormFile? Img)
        {
            if (ModelState.IsValid)
            {
                if (Img is not null)
                    model.ServiceDetail!.ImageUrl = await FileUploader.UploadAsync(_env, Img);

                await _context.Services.AddAsync(model);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }

            ViewBag.Categories = new SelectList(_context
               .ServiceCategories
               .ToList(), "Id", "Name", model.CategoryId);

            return View(model);
        }

        public async Task<IActionResult> Edit(Guid id)
        {
            var model = await _context
                .Services
                .Include(x => x.ServiceDetail)
                .FirstOrDefaultAsync(x => x.Id == id);

            if (model == null)
                return RedirectToAction(nameof(Index));

            return View(model);
        }

        [HttpPost, ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(Service model, IFormFile? Img)
        {
            if (ModelState.IsValid)
            {
                if (Img is not null)
                {
                    if (!String.IsNullOrWhiteSpace(model.ServiceDetail!.ImageUrl))
                        await FileUploader.DeleteAsync(_env, model.ServiceDetail.ImageUrl);

                    model.ServiceDetail.ImageUrl = await FileUploader.UploadAsync(_env, Img);
                }

                _context.Services.Update(model);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            return View(model);
        }

        [HttpPost]
        public async Task<IActionResult> Delete(Guid id)
        {
            var model = await _context
               .Services
               .Include(x => x.ServiceDetail)
               .FirstOrDefaultAsync(x => x.Id == id);

            if (model == null)
                return Json(new { message = "Veri bulunamadı!", status = false });

            _context.Services.Remove(model);
            await _context.SaveChangesAsync();
            return Json(new { message = "Veri silindi.", status = true });
        }
    }
}
