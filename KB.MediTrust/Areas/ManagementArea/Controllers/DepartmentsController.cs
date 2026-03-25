using KB.ABZ.WebUi.Utils;
using KB.MediTrust.Models;
using KB.MediTrust.Models.Entities;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace KB.MediTrust.Areas.ManagementArea.Controllers
{
    [Area("ManagementArea")]
    public class DepartmentsController : Controller
    {
        private readonly MediTrustDbContext _context;
        private readonly IWebHostEnvironment _env;

        public DepartmentsController(MediTrustDbContext context, IWebHostEnvironment env)
        {
            _context = context;
            _env = env;
        }

        public async Task<IActionResult> Index()
        {
            return View(await _context
                .Departments
                .AsNoTracking()
                .Include(x => x.DepartmentDetail)
                .ToListAsync());
        }

        public async Task<IActionResult> Detail(Guid id)
        {
            var model = await _context
                .Departments
                .FindAsync(id);

            if (model == null)
                return RedirectToAction(nameof(Index));

            await _context
                .Entry(model)
                .Reference(x => x.DepartmentDetail)
                .LoadAsync();

            return View(model);
        }

        public IActionResult Create()
        {
            Guid id = Guid.NewGuid();
            var model = new Department
            {
                Id = id,
                DepartmentDetail = new DepartmentDetail
                {
                    Id = id,
                }
            };

            //var model = new Department
            //{
            //    Id = Guid.NewGuid(),
            //};
            //model.DepartmentDetail = new DepartmentDetail
            //{
            //    Id = model.Id,
            //};

            return View(model);
        }

        [HttpPost, ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Department model, IFormFile? Img, IFormFile? DetailImg)
        {
            if (ModelState.IsValid)
            {
                if (Img != null)
                    model.ImageUrl = await FileUploader.UploadAsync(_env, Img);

                if (DetailImg != null)
                    model.DepartmentDetail.AppointmentImageUrl = await FileUploader.UploadAsync(_env, DetailImg);

                await _context.Departments.AddAsync(model);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            return View(model);
        }


        public async Task<IActionResult> Edit(Guid id)
        {
            var model = await _context
                .Departments
                .Include(x => x.DepartmentDetail)
                .FirstOrDefaultAsync(x => x.Id == id);

            if (model == null)
                return RedirectToAction(nameof(Index));

            return View(model);
        }


        [HttpPost, ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(Department model, IFormFile? Img, IFormFile? DetailImg)
        {
            if (ModelState.IsValid)
            {
                if (Img != null)
                {
                    if (!string.IsNullOrWhiteSpace(model.ImageUrl))
                        await FileUploader.DeleteAsync(_env, model.ImageUrl);

                    model.ImageUrl = await FileUploader.UploadAsync(_env, Img);
                }

                if (DetailImg != null)
                {
                    if (!string.IsNullOrWhiteSpace(model.DepartmentDetail.AppointmentImageUrl))
                        await FileUploader.DeleteAsync(_env, model.DepartmentDetail.AppointmentImageUrl);

                    model.DepartmentDetail.AppointmentImageUrl = await FileUploader.UploadAsync(_env, DetailImg);
                }

                _context.Departments.Update(model);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            return View(model);
        }

        [HttpPost]
        public async Task<IActionResult> Delete(Guid id)
        {
            var model = await _context
                .Departments
                .Include(x => x.DepartmentDetail)
                .FirstOrDefaultAsync(x => x.Id == id);

            if (model == null)
                return Json(new { message = "Veri bulunamadı!", status = false });

            _context.Departments.Remove(model);
            await _context.SaveChangesAsync();
            return Json(new { message = "Veri silindi.", status = true });
        }
    }
}
