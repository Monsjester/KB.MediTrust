using KB.MediTrust.Models;
using KB.MediTrust.Models.Entities;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace KB.MediTrust.Areas.ManagementArea.Controllers
{
    [Area("ManagementArea")]
    public class ServiceCategoriesController : Controller
    {
        private readonly MediTrustDbContext _context;
        public ServiceCategoriesController(MediTrustDbContext context)
        {
            _context = context;
        }
        public async Task<IActionResult> Index()
        {
            return View(await _context.ServiceCategories.ToListAsync());

        }
        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]

        public async Task<IActionResult> Create(ServiceCategory model)
        {
            if (ModelState.IsValid)
            {
                model.Id = Guid.NewGuid();
                await _context.ServiceCategories.AddAsync(model);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            return View(model);

        }
        public async Task<IActionResult> Edit(Guid id)
        {
            var model = await _context.ServiceCategories.FindAsync(id);
            if (model == null)
                return RedirectToAction(nameof(Index));
            return View(model);

        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(ServiceCategory model)
        {
            if (ModelState.IsValid)
            {
                _context.ServiceCategories.Update(model);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            return View(model);
        }
        [HttpPost]
        public async Task<IActionResult> Delete(Guid id)
        {
            var model = await _context.ServiceCategories.AsNoTracking()
            .FirstOrDefaultAsync(x => x.Id == id);
            if (model == null)
                return Json(new { message = "Veri bulunamadı.", status = false });
            _context.ServiceCategories.Remove(model);
            await _context.SaveChangesAsync();

            return Json(new { message = "Veri silindi.", status = true });

        }

    }
}
