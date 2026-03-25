using KB.MediTrust.Models;
using KB.MediTrust.Models.Entities;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.Identity.Client;
using System.Diagnostics;

namespace KB.MediTrust.Areas.ManagementArea.Controllers
{
    [Area("ManagementArea")]
    public class HomeController : Controller
    {
        //Veritabanı context tanımlaması
        private readonly MediTrustDbContext _context;

        public HomeController(MediTrustDbContext context)
        {
            //DI ile alınan context sınıfının ataması
            _context = context;
        }
        public async Task<IActionResult> Index()
        {
            //demo model
            var model = new Appointment();
            var modelList = new List<Appointment>();
            modelList.Add(new Appointment());
            modelList.Add(new Appointment());

            //db.tablo-adı.işlem

            //db => appointment tablosu => yeni ekle
            _context.Appointments.Add(model);
            //ekleme işleminin asenkron versiyonu
            await _context.Appointments.AddAsync(model);
            //tek seferde birden çok model ekleme
            _context.Appointments.AddRange(modelList);
            //liste ekleme işleminin asenkron versiyonu
            await _context.Appointments.AddRangeAsync(modelList);

            //veritabanında appointment tablosu için model güncelleme işlemi
            _context.Appointments.Update(model);
            //bir model listesi için güncelleme işlemi
            _context.Appointments.UpdateRange(modelList);

            //veritabanında appointments tablosundan ilgili modeli siler
            _context.Appointments.Remove(model);
            //birden çok veriyi tek seferde silme işlemi
            _context.Appointments.RemoveRange(modelList);

            //veritabanındali değişiklikleri kaydeder
            _context.SaveChanges();
            //veritabanındaki değişiklikleri asenkron bir şekilde kaydeder
            await _context.SaveChangesAsync();

            //id değerine göre senkron arama işlemi (key sütununda arama yapar)
            var a0 = _context.Appointments.Find(Guid.NewGuid());
            //key için asenkron arama
            var a1 = await _context.Appointments.FindAsync(Guid.NewGuid());

            //tablodaki ilk kaydı getirir yoksa hata verir
            var a2 = _context.Appointments.First();
            //tablodaki ilk kaydı asenkron olarak getirir, kayıt yoksa hata verir
            var a3 = await _context.Appointments.FirstAsync();

            //tablodaki ilk kaydı getirir yoksa null döner
            var a4 = _context.Appointments.FirstOrDefault();
            //tablodaki ilk kaydı asenkron olarak getirir, kayıt yoksa null döner
            var a5 = await _context.Appointments.FirstOrDefaultAsync();

            //tablodaki son kaydı getirir yoksa hata verir
            var a6 = _context.Appointments.Last();
            //tablodaki son kaydı asenkron olarak getirir, kayıt yoksa hata verir
            var a7 = await _context.Appointments.LastAsync();

            //tablodaki son kaydı getirir yoksa null döner
            var a8 = _context.Appointments.LastOrDefault();
            //tablodaki son kaydı asenkron olarak getirir, kayıt yoksa null döner
            var a9 = await _context.Appointments.LastOrDefaultAsync();

            //tabloda veri varsa true döner, yoksa false döner
            var a10 = _context.Appointments.Any();
            //asenkron olarak tabloda veri varsa true döner, yoksa false döner
            var a11 = await _context.Appointments.AnyAsync();

            //.AsNoTracking() yapısı veride değişiklik takibini devre dışı bırakır
            var a12 = _context.Appointments.AsNoTracking();

            //wehere içindeki şarta göre sorgu yapar ve eşleşen bütün sonuçları verir
            var a13 = _context.Appointments.Where(x=> x.Info1Title == "hello" || x.Info1Title == "world" && x.Description.StartsWith("a"));

            var a14 = _context.Appointments.First(x => x.Info1Title == "hello");
            var a15 = await _context.Appointments.FirstAsync(x => x.Info1Title == "hello");

            //tablo içeriğini liste olarak verir
            var a16 = _context.Appointments.ToList();

            //sorgu sonucunu liste olarak verir
            var a17 = _context.Appointments.Where(x => x.Info1IconClass == "asdf").ToList();

            var a18 = await _context.Appointments.ToListAsync();

            var a19 = _context.Appointments.OrderBy(x => x.Title);
            var a20 = _context.Appointments.OrderByDescending(x => x.Title);
            /*
             * 0, 1, 2, 9, 10, 15, 20
             * 0, 1, 10, 15, 2, 20, 9
             */

            //var a21 = _context.Appointments.Sum(x=>x.Title)




            return View();
        }
    }
}
