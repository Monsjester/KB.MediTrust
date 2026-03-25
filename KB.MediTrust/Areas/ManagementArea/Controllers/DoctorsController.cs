using KB.ABZ.WebUi.Utils;
using KB.MediTrust.Models;
using KB.MediTrust.Models.Entities;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace KB.MediTrust.Areas.ManagementArea.Controllers
{
    [Area("ManagementArea")]
    public class DoctorsController : Controller
    {
        private readonly MediTrustDbContext _context;
        private readonly IWebHostEnvironment _env;
        public DoctorsController(MediTrustDbContext context, IWebHostEnvironment env)
        {
            _context = context;
            _env = env;
        }

        public async Task<IActionResult> Index()
        {
            return View(await _context.Doctors.AsNoTracking().ToListAsync());

        }

        public async Task<IActionResult> Detail(Guid id)
        {
            var model = await _context.Doctors.AsNoTracking().FirstOrDefaultAsync(x => x.Id == id);

            if (model == null)
            {
                return RedirectToAction(nameof(Index));

            }
            return View(model);
        }
        public IActionResult Create()
        {
            return View();
        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Doctor model, IFormFile? Img)
        {
            if (ModelState.IsValid)
            {
                if (Img != null)
                    model.ImageUrl = await FileUploader.UploadAsync(_env, Img);

                model.Id = Guid.NewGuid();
                await _context.Doctors.AddAsync(model);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            return View(model);
        }
        public async Task<IActionResult> Edit(Guid id)
        {
            var model = await _context.Doctors.FindAsync(id);
            if (model == null)
                return RedirectToAction(nameof(Index));
            return View(model);

        }
        [HttpPost, ValidateAntiForgeryToken]

        public async Task<IActionResult> Edit(Doctor model, IFormFile? Img)
        {
            if (ModelState.IsValid)
            {
                if (Img != null)
                {
                    if (!string.IsNullOrWhiteSpace(model.ImageUrl))
                        await FileUploader.DeleteAsync(_env, model.ImageUrl);

                    model.ImageUrl = await FileUploader.UploadAsync(_env, Img);
                }
                _context.Doctors.Update(model);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            return View(model);
        }

        [HttpPost]
        public async Task<IActionResult> Delete(Guid id)
        {
            var model = await _context
                .Doctors
                .FindAsync(id);

            if (model == null)
                return Json(new { message = "veri bulunamadı", status = false });

            _context.Doctors.Remove(model);
            await _context.SaveChangesAsync();
            return Json(new { message = "Veri silindi", status = true });

        }

    }
}
