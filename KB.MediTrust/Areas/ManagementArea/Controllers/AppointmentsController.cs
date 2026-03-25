using KB.MediTrust.Models;
using KB.MediTrust.Models.Entities;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace KB.MediTrust.Areas.ManagementArea.Controllers
{
    [Area("ManagementArea")]
    public class AppointmentsController : Controller
    {
        private readonly MediTrustDbContext _context;
        public AppointmentsController(MediTrustDbContext context)

        {
            _context = context;
        }

        public async Task<IActionResult> Index()
        {
            var model = await _context  // var değişken demek 
                 .Appointments
                 .FirstOrDefaultAsync();
            if (model == null)
            {
                await _context
               .Appointments
               .AddAsync(new Appointment

               {
                   Id = Guid.NewGuid(),

               });
                await _context.SaveChangesAsync();
                model = await _context
                    .Appointments
                    .FirstOrDefaultAsync();
            }
            return View(model);
        }

        public async Task<IActionResult> Edit()
        {
            var model = await _context
                .Appointments
                .FirstOrDefaultAsync();
            if (model == null)
                return RedirectToAction(nameof(Index));
            return View(model);

        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(Appointment model)
        {
            if (ModelState.IsValid)
            {
                _context.Entry(model).State = EntityState.Modified;
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            return View(model);
        }
    }
}
