using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SınavDeneme.Models;

namespace SınavDeneme.Controllers
{
    public class BilgisayarController : Controller
    {
        private readonly UygulamaDbContext _context;

        public BilgisayarController(UygulamaDbContext context)
        {
            _context = context;
        }

        // 1. LİSTELEME (Index)
        public async Task<IActionResult> Index()
        {
            var liste = await _context.Bilgisayarlar.ToListAsync();
            return View(liste);
        }

        // 2. EKLEME SAYFASI (Get)
        public IActionResult Create()
        {
            return View();
        }

        // 3. EKLEME İŞLEMİ (Post)
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Bilgisayar bilgisayar)
        {
            if (ModelState.IsValid)
            {
                _context.Add(bilgisayar);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            return View(bilgisayar);
        }

        // 4. GÜNCELLEME SAYFASI (Get)
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null) return NotFound();

            var bilgisayar = await _context.Bilgisayarlar.FindAsync(id);
            if (bilgisayar == null) return NotFound();

            return View(bilgisayar);
        }

        // 5. GÜNCELLEME İŞLEMİ (Post)
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, Bilgisayar bilgisayar)
        {
            if (id != bilgisayar.Id) return NotFound();

            if (ModelState.IsValid)
            {
                _context.Update(bilgisayar);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            return View(bilgisayar);
        }

        // 6. SİLME İŞLEMİ
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null) return NotFound();

            var bilgisayar = await _context.Bilgisayarlar.FindAsync(id);
            if (bilgisayar != null)
            {
                _context.Bilgisayarlar.Remove(bilgisayar);
                await _context.SaveChangesAsync();
            }
            
            return RedirectToAction(nameof(Index));
        }

        // Bu senin ilk API "garsonun" olsun
[HttpGet("api/liste")]
public async Task<IActionResult> GetListeApi()
{
    var liste = await _context.Bilgisayarlar.ToListAsync();
    return Ok(liste); // Bu sana saf veri (JSON) döndürür
}
    }
}