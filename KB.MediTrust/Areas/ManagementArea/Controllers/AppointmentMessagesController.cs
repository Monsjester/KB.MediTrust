using KB.MediTrust.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace KB.MediTrust.Areas.ManagementArea.Controllers
{
    [Area("ManagementArea")]
    public class AppointmentMessagesController : Controller
    {
        private readonly MediTrustDbContext _context;
        public AppointmentMessagesController(MediTrustDbContext context)

        {
            _context = context;
        }

        public async Task<IActionResult> Index()
        {

            return View(await _context
                .AppointmentMessages
                .ToListAsync());

        }
        public async Task<IActionResult> Detail(Guid id)
        {
            var model = await _context
                .AppointmentMessages
                .FindAsync(id);

            if (model == null)
                return RedirectToAction(nameof(Index));

            ViewBag.Doctor = _context
                 .Doctors
                 .Find(model.DoctorId)?.FullName;


            ViewBag.Department = _context
                .Departments
                .Find(model.DepartmentId)?.Title;
            return View(model);

        }
        public async Task<IActionResult> Delete(Guid id)
        {
            var model = await _context
                .AppointmentMessages
                .FindAsync(id);

            if (model == null)
                return Json(new
                {
                    message = "Veri bulunamadı!",
                    status = false
                });
            model.IsActive = false;
            _context.AppointmentMessages.Update(model);
            await _context.SaveChangesAsync();
            return Json(new { message = "Veri silindi.", status = true });

        }

    }
}
