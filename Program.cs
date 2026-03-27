using Microsoft.EntityFrameworkCore;
using SınavDeneme.Models;

var builder = WebApplication.CreateBuilder(args);

// Hem MVC (HTML sayfaları) hem de API (JSON verileri) desteği ekleyelim
builder.Services.AddControllersWithViews();

builder.Services.AddDbContext<UygulamaDbContext>(options =>
    options.UseSqlite("Data Source=bilgisayar.db"));

var app = builder.Build();

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();
app.UseRouting();
app.UseAuthorization();

// Standart MVC yönlendirmesi (Sidebar ve sayfalar için)
app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

app.Run();