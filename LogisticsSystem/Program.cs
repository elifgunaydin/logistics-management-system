using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using LogisticsSystem.Data; // Kendi proje adına göre gerekirse düzenle

var builder = WebApplication.CreateBuilder(args);

VeriMerkezi.SahteVerileriYukle(); //Uygulama her açıldığında bu ürünler depoya otomatik dizilir

// Veritabanı Bağlantısı
var connectionString = builder.Configuration.GetConnectionString("DefaultConnection");
builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseSqlServer(connectionString));
builder.Services.AddDatabaseDeveloperPageExceptionFilter();

// ROL YÖNETİMİ EKLENDİ (.AddRoles<IdentityRole> kısmı çok kritik!)
builder.Services.AddDefaultIdentity<IdentityUser>(options => options.SignIn.RequireConfirmedAccount = false)
    .AddRoles<IdentityRole>()
    .AddEntityFrameworkStores<ApplicationDbContext>();

builder.Services.AddControllersWithViews();

var app = builder.Build();

// =================================================================
// SİSTEM İLK ÇALIŞTIĞINDA ROLLERİ VE İLK YÖNETİCİYİ OLUŞTURMA KODU
// =================================================================
using (var scope = app.Services.CreateScope())
{
    var roleManager = scope.ServiceProvider.GetRequiredService<RoleManager<IdentityRole>>();
    var userManager = scope.ServiceProvider.GetRequiredService<UserManager<IdentityUser>>();

    // 1. Rolleri Veritabanına Ekle
    string[] roller = { "Yonetici", "DepoGorevlisi", "Kurye", "Musteri" };
    foreach (var rol in roller)
    {
        if (!await roleManager.RoleExistsAsync(rol))
        {
            await roleManager.CreateAsync(new IdentityRole(rol));
        }
    }

    // 2. Sistemdeki Varsayılan Personel Hesaplarını Oluşturma
    // Şifreler kodda tutulmaz; user-secrets veya ortam değişkeninden okunur (bkz. README).
    var varsayilanKullanicilar = new List<(string Email, string? Sifre, string Rol)>
    {
        ("admin@lojistik.com", app.Configuration["PersonelSifreleri:Yonetici"], "Yonetici"),
        ("kurye@lojistik.com", app.Configuration["PersonelSifreleri:Kurye"], "Kurye"),
        ("depo@lojistik.com", app.Configuration["PersonelSifreleri:DepoGorevlisi"], "DepoGorevlisi")
    };

    foreach (var kullanici in varsayilanKullanicilar)
    {
        // Şifresi tanımlanmamış hesap oluşturulmaz
        if (string.IsNullOrWhiteSpace(kullanici.Sifre)) continue;

        if (await userManager.FindByEmailAsync(kullanici.Email) == null)
        {
            var newUser = new IdentityUser { UserName = kullanici.Email, Email = kullanici.Email, EmailConfirmed = true };
            var createResult = await userManager.CreateAsync(newUser, kullanici.Sifre);
            if (createResult.Succeeded)
            {
                await userManager.AddToRoleAsync(newUser, kullanici.Rol);
            }
        }
    }
}
// =================================================================

if (app.Environment.IsDevelopment())
{
    app.UseMigrationsEndPoint();
}
else
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();

app.UseRouting();

app.UseAuthentication();
app.UseAuthorization();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");
app.MapRazorPages();

app.Run();