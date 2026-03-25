using KB.MediTrust.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace KB.MediTrust.Areas.ManagementArea.Controllers
{
    [Area("ManagementArea")]
    public class ContactMessagesController : Controller
    {
        private readonly MediTrustDbContext _context; //controller veritabanına bağlanıyor
        public ContactMessagesController(MediTrustDbContext context)
        {
            _context = context;
        }
        public async Task<IActionResult> Index()
        {
            return View(await _context.ContactMessages.AsNoTracking()
                .Where(x => x.IsReaded == false)
                .OrderBy(x => x.SendDate)
                .ToListAsync());

        }
        public async Task<IActionResult> Readed()
        {
            return View(await _context.ContactMessages.AsNoTracking()
                .Where(x => x.IsReaded == true)
                .OrderBy(x => x.SendDate)
                .ToListAsync());

        }
        public async Task<IActionResult> Detail(Guid id)
        {
            var model = await _context.ContactMessages.AsNoTracking()
                .FirstOrDefaultAsync(x => x.Id == id);

            if (model == null)
                return RedirectToAction(nameof(Index));
            return View(model);


        }
        [HttpPost]
        public async Task<IActionResult> MarkRead(Guid id)
        {
            var model = await _context.ContactMessages.FindAsync(id);
            if (model == null)
                return Json(new { message = "Veri bulunamadı.", status = false });
            model.IsReaded = true;
            _context.ContactMessages.Update(model);
            await _context.SaveChangesAsync();
            return Json(new { message = "Veri okundu", status = true });

        }
    }
}
