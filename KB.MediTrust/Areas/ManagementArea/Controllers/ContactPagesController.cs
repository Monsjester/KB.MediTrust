using KB.MediTrust.Models;
using KB.MediTrust.Models.Entities;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace KB.MediTrust.Areas.ManagementArea.Controllers
{
    [Area("ManagementArea")]
    public class ContactPagesController : Controller
    {
        private readonly MediTrustDbContext _context;
        public ContactPagesController(MediTrustDbContext context)
        {
            _context = context;
        }
        public async Task<IActionResult> Index()
        {

            var model = await _context.ContactPages.AsNoTracking()
                .FirstOrDefaultAsync();
            if (model == null)

            {

                await _context.ContactPages.AddAsync(new ContactPage

                {
                    Id = Guid.NewGuid(),
                });
                await _context.SaveChangesAsync();
                model = await _context.ContactPages.AsNoTracking().FirstOrDefaultAsync();

            }

            return View(model);
        }
        public async Task<IActionResult> Edit()
        {
            var model = await _context.ContactPages.FirstOrDefaultAsync();

            if (model == null)
                return RedirectToAction(nameof(Index));
            return View(model);
        }

        [HttpPost]
        public async Task<IActionResult> Edit(ContactPage model)
        {
            if (ModelState.IsValid)
            {
                _context.ContactPages.Update(model);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            return View(model);
        }
    }
}
