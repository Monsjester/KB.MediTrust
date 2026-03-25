using KB.MediTrust.Models;
using KB.MediTrust.Models.Entities;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace KB.MediTrust.Areas.ManagementArea.Controllers
{
    [Area("ManagementArea")]
    public class EmergencyItemsController : Controller
    {
        private readonly MediTrustDbContext _context;
        public EmergencyItemsController(MediTrustDbContext context)
        {
            _context = context;
        }
        public async Task<IActionResult> Index()
        {
            return View(await _context.EmergencyItems.ToListAsync());

        }
        public IActionResult Create()
        {
            var id = _context.HomePages.FirstOrDefault()?.Id;

            if (id == null || id == Guid.Empty)
                return RedirectToAction("Index", "Home");
            ViewBag.PageId = id;

            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]

        public async Task<IActionResult> Create(EmergencyItem model)
        {
            if (ModelState.IsValid)
            {
                model.Id = Guid.NewGuid();
                await _context.EmergencyItems.AddAsync(model);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            return View(model);

        }
        public async Task<IActionResult> Edit(Guid id)
        {
            var model = await _context.EmergencyItems.FindAsync(id);
            if (model == null)
                return RedirectToAction(nameof(Index));
            return View(model);

        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(EmergencyItem model)
        {
            if (ModelState.IsValid)
            {
                _context.EmergencyItems.Update(model);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            return View(model);
        }
        [HttpPost]
        public async Task<IActionResult> Delete(Guid id)
        {
            var model = await _context.EmergencyItems.AsNoTracking()
            .FirstOrDefaultAsync(x => x.Id == id);
            if (model == null)
                return Json(new { message = "Veri bulunamadı.", status = false });
            _context.EmergencyItems.Remove(model);
            await _context.SaveChangesAsync();

            return Json(new { message = "Veri silindi.", status = true });

        }

    }
}
