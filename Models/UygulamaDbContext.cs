using Microsoft.EntityFrameworkCore;

namespace SınavDeneme.Models
{
    public class UygulamaDbContext : DbContext
    {
        public UygulamaDbContext(DbContextOptions<UygulamaDbContext> options) : base(options)
        {
        }

        // Veritabanındaki tablonun adı "Bilgisayarlar" olacak
        public DbSet<Bilgisayar> Bilgisayarlar { get; set; }
    }
}