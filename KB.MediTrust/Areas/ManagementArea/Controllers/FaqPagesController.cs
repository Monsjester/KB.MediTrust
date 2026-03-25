using KB.MediTrust.Models;
using KB.MediTrust.Models.Entities;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;


namespace KB.MediTrust.Areas.ManagementArea.Controllers
{
    [Area("ManagementArea")]
    public class FaqPagesController : Controller
    {
        private readonly MediTrustDbContext _context;
        public FaqPagesController(MediTrustDbContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Index()
        {
            var model = await _context.FaqPages.FirstOrDefaultAsync();

            if (model == null)
            {
                await _context.FaqPages.AddAsync(new FaqPage

                {
                    Id = Guid.NewGuid(),
                });
                await _context.SaveChangesAsync();
                model = await _context.FaqPages.FirstOrDefaultAsync();
            }

            return View(model);
        }
        public async Task<IActionResult> Edit()
        {
            return View(await _context.FaqPages.FirstOrDefaultAsync());
        }

        [HttpPost]
        public async Task<IActionResult> Edit(FaqPage model)
        {
            if (ModelState.IsValid)
            {
                _context.FaqPages.Update(model);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            return View(model);
        }

    }
}
