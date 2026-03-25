using KB.MediTrust.Models;
using KB.MediTrust.Models.Entities;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace KB.MediTrust.Areas.ManagementArea.Controllers
{
    [Area("ManagementArea")]
    public class ServiceCardsController : Controller
    {
        private readonly MediTrustDbContext _context;
        public ServiceCardsController(MediTrustDbContext context)
        {
            _context = context;
        }
        public async Task<IActionResult> Index()
        {
            return View(await _context.ServiceCards
                .Include(x => x.Service)
                .ToListAsync());

        }
        public async Task<IActionResult> Create()
        {
            var model = await _context.Services.AsNoTracking().ToListAsync();
            ViewBag.Services = new SelectList(model, "Id", "Title");


            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]

        public async Task<IActionResult> Create(ServiceCard model)
        {
            if (ModelState.IsValid)
            {
                model.Id = Guid.NewGuid();
                await _context.ServiceCards.AddAsync(model);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            var mdl = await _context.Services.AsNoTracking().ToListAsync();
            ViewBag.Services = new SelectList(mdl, "Id", "Title", model.ServiceId);


            return View(model);

        }
        public async Task<IActionResult> Edit(Guid id)
        {
            var model = await _context.ServiceCards.FindAsync(id);
            if (model == null)
                return RedirectToAction(nameof(Index));
            return View(model);

        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(ServiceCard model)
        {
            if (ModelState.IsValid)
            {
                _context.ServiceCards.Update(model);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            return View(model);
        }
        [HttpPost]
        public async Task<IActionResult> Delete(Guid id)
        {
            var model = await _context.ServiceCards.AsNoTracking()
            .FirstOrDefaultAsync(x => x.Id == id);
            if (model == null)
                return Json(new { message = "Veri bulunamadı.", status = false });
            _context.ServiceCards.Remove(model);
            await _context.SaveChangesAsync();

            return Json(new { message = "Veri silindi.", status = true });

        }

    }
}
