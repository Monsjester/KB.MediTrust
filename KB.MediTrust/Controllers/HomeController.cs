using KB.MediTrust.Models;
using KB.MediTrust.Models.Entities;
using KB.MediTrust.Models.ViewModels;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using System.ComponentModel;

namespace KB.MediTrust.Controllers
{
    [DisplayName("MediTrust")]
    [Description("Hello World!")]
    public class HomeController : Controller
    {
        private readonly MediTrustDbContext _context;

        public HomeController(MediTrustDbContext context)
        {
            _context = context;
        }

        [DisplayName("Anasayfa")]
        [Description("Hello World!")]
        public async Task<IActionResult> Index()
        {
            HomePageVM vm = new HomePageVM();
            vm.Departments = await _context
                .Departments
                .AsNoTracking()
                .ToListAsync();
            vm.Services = await _context
                .Services
                .AsNoTracking()
                .ToListAsync();
            vm.Doctors = await _context
                .Doctors
                .AsNoTracking()
                .ToListAsync();
            vm.Certifications = await _context
                .Certifications
                .AsNoTracking()
                .ToListAsync();


            vm.Page = await _context
                .HomePages
                .AsNoTracking()
                .Include(x => x.CAItems)
                .Include(x => x.EmergencyItems)
                .Include(x => x.EmergencyQAItems)
                .FirstOrDefaultAsync();


            return View(vm);
        }

        [DisplayName("Hakkımızda")]
        [Description("Hello World!")]
        public async Task<IActionResult> About()
        {
            var model = await _context
                 .AboutPages
                 .AsNoTracking()
                 .FirstOrDefaultAsync();

            ViewBag.Cert = await _context
                .Certifications
                .AsNoTracking()
                .ToListAsync();

            return View(model);
        }

        [DisplayName("Departmanlar")]
        [Description("Hello World!")]
        public async Task<IActionResult> Departments()
        {
            return View(await _context
                 .Departments
                 .AsNoTracking()
                 .ToListAsync());
        }

        [DisplayName("Hizmetler")]
        [Description("Hello World!")]
        public async Task<IActionResult> Services()
        {
            ServiceVM vm = new ServiceVM();

            vm.Page = await _context
                .ServicePages
                .AsNoTracking()
                .FirstOrDefaultAsync();

            vm.Categories = await _context
                .ServiceCategories
                .AsNoTracking()
                .Include(x => x.Services)
                .ToListAsync();

            return View(vm);
        }

        [DisplayName("Doktorlar")]
        [Description("Hello World!")]
        public async Task<IActionResult> Doctors()
        {
            return View(await _context
                .Doctors
                .AsNoTracking()
                .ToListAsync());
        }

        [DisplayName("İletişim")]
        [Description("Hello World!")]
        public async Task<IActionResult> Contact()
        {
            return View(await _context
                .ContactPages
                .AsNoTracking()
                .FirstOrDefaultAsync());
        }

        [DisplayName("Departman Detayı")]
        [Description("Hello World!")]
        [HttpGet("~/departman-detay/{id:guid}", Name = "department-detail")]
        [HttpGet("~/department-detail/{id:guid}", Name = "department-detail-en")]
        public async Task<IActionResult> DepartmentDetail(Guid id)
        {
            return View(await _context
                .Departments
                .AsNoTracking()
                .Where(x => x.Id == id)
                .Include(x => x.DepartmentDetail)
                .FirstOrDefaultAsync());
        }

        [DisplayName("Hizmet Detayı")]
        [Description("Hello World!")]
        public async Task<IActionResult> ServiceDetail(Guid id)
        {
            var model = await _context
                .Services
                .AsNoTracking()
                .Where(x => x.Id == id)
                .Include(x => x.ServiceDetail)
                .Include(x => x.Cards)
                .FirstOrDefaultAsync();

            if (model is null)
                return RedirectToAction(nameof(Services));

            return View(model);
        }

        [DisplayName("Randevu")]
        [Description("Hello World!")]
        public async Task<IActionResult> Appointment()
        {
            ViewBag.Doctors = new SelectList(await _context
                .Doctors
                .AsNoTracking()
                .ToListAsync(),
                "Id",
                "FullName");

            ViewBag.Dep = new SelectList(await _context
                .Departments
                .AsNoTracking()
                .ToListAsync(),
                "Id",
                "Title");
            return View(await _context
                .Appointments
                .AsNoTracking()
                .Include(x => x.ProcessItems)
                .FirstOrDefaultAsync());
        }

        [DisplayName("Müşteri Yorumları")]
        [Description("Hello World!")]
        public async Task<IActionResult> Testimonials()
        {
            TestimonialVM vm = new TestimonialVM();

            vm.FirstSection = await _context
                .Testimonials
                .AsNoTracking()
                .Take(2)
                .ToListAsync();

            vm.SecondSection = await _context
                .Testimonials
                .AsNoTracking()
                .Skip(2)
                .ToListAsync();

            return View(vm);
        }

        [DisplayName("Sık Sorulan Sorular")]
        [Description("Hello World!")]
        public async Task<IActionResult> Faq()
        {
            FaqVM vm = new FaqVM();

            vm.Page = await _context
                .FaqPages
                .AsNoTracking()
                .FirstOrDefaultAsync();

            vm.Faqs = await _context
                .Faqs
                .AsNoTracking()
                .ToListAsync();

            return View(vm);
        }

        [DisplayName("Galeri")]
        [Description("Hello World!")]
        public async Task<IActionResult> Gallery()
        {
            var model = await _context
                .ImageCategories
                .AsNoTracking()
                .Include(x => x.GalleryImages)
                .ToListAsync();

            return View(model);
        }

        [DisplayName("Şartlar ve Koşullar")]
        [Description("Hello World!")]
        public IActionResult Terms()
        {
            return View();
        }

        [DisplayName("Gizlilik Politikası")]
        [Description("Hello World!")]
        public IActionResult Privacy()
        {
            return View();
        }

        [DisplayName("Sayfa Bulunamadı")]
        [Description("Hello World!")]
        public IActionResult NotFoundPage()
        {
            return View();
        }
        [HttpPost]
        public async Task<IActionResult> SendMessage(string name, string email, string subject, string message)
        {
            await _context
                .ContactMessages
                .AddAsync(new ContactMessage
                {
                    Id = Guid.NewGuid(),
                    EmailAddress = email,
                    FullName = name,
                    IsReaded = false,
                    Message = message,
                    Subject = subject,
                    SendDate = DateTime.Now,
                });
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Contact));
        }

        [HttpPost]
        public async Task<IActionResult> SendAppointment(string name, string email, string phone, Guid department, DateTime date, Guid doctor, string message)
        {
            await _context
                .AppointmentMessages
                .AddAsync(new AppointmentMessage
                {
                    Id = Guid.NewGuid(),
                    BookingDate = date,
                    CreatedAt = DateTime.Now,
                    DepartmentId = department,
                    DoctorId = doctor,
                    EmailAddress = email,
                    FullName = name,
                    IsActive = true,
                    Message = message,
                    PhoneNumber = phone,
                });
            await _context.SaveChangesAsync();

            //MailMessage msg = new MailMessage();
            //msg.From = new MailAddress("asd@asd.com");
            //msg.To.Add(new MailAddress("asd"));
            //msg.Subject = "as";
            //msg.Body = "asdasdfasf";
            //msg.IsBodyHtml = true;
            //msg.Sender = new MailAddress("asd@asd.com");

            //SmtpClient smtp = new SmtpClient();
            //smtp.Port = 587;
            //smtp.EnableSsl = true;
            //smtp.Credentials = new NetworkCredential("asdfasf", "sadfsdf");
            //smtp.Host = "localhost";
            //await smtp.SendMailAsync(msg);



            return RedirectToAction(nameof(Appointment));
        }
    }
}
