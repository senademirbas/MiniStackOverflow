using Microsoft.AspNetCore.Mvc;
using MiniStackOverflow.Models;

namespace MiniStackOverflow.Controllers
{
    public class SoruController : Controller
    {
        // Bu satır veritabanı bağlantısını controller
        // içinde kullanmamızı sağlar.
        private readonly DataContext _context;

        //Dependency Injection ile context’in
        //otomatik verilmesidir
        public SoruController(DataContext context)
        {
            _context = context;
        }

        // Soruları listelemek için Index action’ı
        public IActionResult Index()
        {
            var sorular = _context.Sorular.ToList();
            return View(sorular);
        }



        // Soru ekleme formunu göstermek için GET isteği
        [HttpGet]
        public IActionResult Ekle()
        {
            return View();
        }

        // Soru ekleme işlemi POST isteği ile yapılır
        [HttpPost]
        public IActionResult Ekle(Soru soru)
        {

            soru.OlusturulmaTarihi = DateTime.Now;
            _context.Sorular.Add(soru);
            _context.SaveChanges();
            return RedirectToAction("Index");

        }

        public IActionResult Detay(int id)
        {
            var soru = _context.Sorular.FirstOrDefault(s => s.Id == id);
            if (soru == null)
            {
                return NotFound();
            }

            var cevaplar = _context.Cevaplar.Where(c => c.Soru_Fk == id).ToList();

            ViewBag.Cevaplar = cevaplar;
            return View(soru);
        }

        [HttpPost]
        public IActionResult CevapEkle(int soruId, string icerik)
        {
            var cevap = new Cevap
            {
                Icerik = icerik,
                OlusturulmaTarihi = DateTime.Now,
                Soru_Fk = soruId,
                Kullanici_Fk = 1 // Örnek kullanıcı ID'si
            };
            _context.Cevaplar.Add(cevap);
            _context.SaveChanges();
            return RedirectToAction("Detay", new { id = soruId });
        }
    }
}
