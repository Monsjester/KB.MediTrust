using KB.MediTrust.Models;
using KB.MediTrust.Models.Entities;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace KB.MediTrust.Areas.ManagementArea.Controllers
{
    [Area("ManagementArea")]
    public class AppointmentProcessItemsController : Controller
    {
        private readonly MediTrustDbContext _context;
        public AppointmentProcessItemsController(MediTrustDbContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Index()
        {
            return View(await _context
                .AppointmentProcessItems
                .ToListAsync());
        }
        public IActionResult Create()
        {
            return View();
        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(AppointmentProcessItem model)
        {
            if (ModelState.IsValid)
            {
                model.Id = Guid.NewGuid();

                if (!_context.Appointments.Any())
                    return RedirectToAction("Index", "Appointments");

                model.PageId = _context.Appointments.FirstOrDefault().Id;
                await _context.AppointmentProcessItems.AddAsync(model);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));

            }
            return View(model);
        }
        public async Task<IActionResult> Edit(Guid id)
        {
            var model = await _context
                .AppointmentProcessItems
                .FindAsync(id);

            //if(model == null)
            if (model is null)
                return RedirectToAction(nameof(Index));
            return View(model);

        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(Guid id, AppointmentProcessItem model)
        {
            if (ModelState.IsValid)
            {
                _context.AppointmentProcessItems.Update(model);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            return View(model);
        }
        [HttpPost]
        public async Task<IActionResult> Delete(Guid id, string hello)
        {
            var model = await _context
                .AppointmentProcessItems
                .FindAsync(id);
            if (model == null)
                return Json(new { message = "veri bulunamadı", status = false });

            _context.AppointmentProcessItems.Remove(model);
            await _context.SaveChangesAsync();
            return Json(new { message = "Veri silindi", status = true });

        }
    }
}
