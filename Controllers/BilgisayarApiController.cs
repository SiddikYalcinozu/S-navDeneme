using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SınavDeneme.Models;

namespace SınavDeneme.Controllers
{
    // API olduğunu belirtiyoruz ve rotayı 'api/bilgisayarlar' yapıyoruz
    [Route("api/bilgisayarlar")]
    [ApiController]
    public class BilgisayarApiController : ControllerBase
    {
        private readonly UygulamaDbContext _context;

        public BilgisayarApiController(UygulamaDbContext context)
        {
            _context = context;
        }

        // 1. TÜM LİSTEYİ GETİR (GET: api/bilgisayarlar)
        [HttpGet]
        public async Task<IActionResult> GetBilgisayarlar()
        {
            var liste = await _context.Bilgisayarlar.ToListAsync();
            return Ok(liste); // Ok (200) koduyla veriyi JSON olarak fırlatır
        }

        // 2. TEK BİR CİHAZI GETİR (GET: api/bilgisayarlar/5)
        [HttpGet("{id}")]
        public async Task<IActionResult> GetBilgisayar(int id)
        {
            var bilgisayar = await _context.Bilgisayarlar.FindAsync(id);

            if (bilgisayar == null)
            {
                return NotFound(new { mesaj = "Cihaz bulunamadı kanka!" });
            }

            return Ok(bilgisayar);
        }
    }
}