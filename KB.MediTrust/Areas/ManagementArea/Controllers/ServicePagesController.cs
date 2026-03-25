using KB.MediTrust.Models;
using KB.MediTrust.Models.Entities;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace KB.MediTrust.Areas.ManagementArea.Controllers
{
    [Area("ManagementArea")]
    public class ServicePagesController : Controller
    {
        private readonly MediTrustDbContext _context;
        public ServicePagesController(MediTrustDbContext context)
        {
            _context = context;
        }
        public async Task<IActionResult> Index()
        {
            var model = await _context.ServicePages.FirstOrDefaultAsync();

            if (model == null)
            {
                await _context.ServicePages.AddAsync(new ServicePage

                {
                    Id = Guid.NewGuid(),
                });
                await _context.SaveChangesAsync();
                model = await _context.ServicePages.FirstOrDefaultAsync();
            }

            return View(model);
        }
        public async Task<IActionResult> Edit()
        {
            return View(await _context.ServicePages.FirstOrDefaultAsync());
        }
        [HttpPost]
        public async Task<IActionResult> Edit(ServicePage model)
        {
            if (ModelState.IsValid)
            {
                _context.ServicePages.Update(model);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            return View(model);
        }

    }
}


