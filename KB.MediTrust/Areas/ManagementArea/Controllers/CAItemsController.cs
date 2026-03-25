using KB.MediTrust.Models;
using KB.MediTrust.Models.Entities;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace KB.MediTrust.Areas.ManagementArea.Controllers
{
    [Area("ManagementArea")]
    public class CAItemsController : Controller
    {
        private readonly MediTrustDbContext _context;
        public CAItemsController(MediTrustDbContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Index()
        {
            return View(await _context
                .CAItems
                .ToListAsync());
        }

        public IActionResult Create()
        {
            return View();

        }
        [HttpPost]
        public async Task<IActionResult> Create(CAItem model)
        {
            if (ModelState.IsValid)
            {
                model.Id = Guid.NewGuid();
                if (!_context.HomePages.Any())
                    return RedirectToAction("Index", "HomePages");
                model.PageId = _context.HomePages.FirstOrDefault()!.Id;
                await _context.CAItems.AddAsync(model);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            return View(model);
        }
        public async Task<IActionResult> Edit(Guid id)
        {
            var model = await _context.CAItems.FindAsync(id);
            if (model == null)
                return RedirectToAction(nameof(Index));

            return View(model);
        }
        [HttpPost]
        public async Task<IActionResult> Edit(CAItem model)
        {
            if (ModelState.IsValid)
            {
                _context.CAItems.Update(model);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));

            }
            return View(model);
        }
        [HttpPost]
        public async Task<IActionResult> Delete(Guid id)
        {
            var model = await _context.CAItems.FindAsync(id);
            if (model == null)
                return Json(new { message = "Veri bulunamadı", status = false });

            _context.CAItems.Remove(model);
            await _context.SaveChangesAsync();
            return Json(new { message = "Veri silindi", status = true });
        }

    }
}
