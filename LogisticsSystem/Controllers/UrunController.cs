using LogisticsSystem.Data;
using LogisticsSystem.Models.Entities;
using Microsoft.AspNetCore.Mvc;
using System.Collections.Generic;

namespace LogisticsSystem.Controllers
{
    public class UrunController : Controller
    {
        public IActionResult Index()
        {
            // Örnek veriler (Gerçekte veri tabanından gelir)
            var ram = new BasitUrun { Id = 1, Ad = "8GB DDR4 RAM", Fiyat = 800, StokMiktari = 20, KritikStokEsigi = 5 };
            var cpu = new BasitUrun { Id = 2, Ad = "Intel i5 İşlemci", Fiyat = 3500, StokMiktari = 10, KritikStokEsigi = 3 };
            var ssd = new BasitUrun { Id = 3, Ad = "500GB SSD", Fiyat = 1200, StokMiktari = 15, KritikStokEsigi = 5 };

            // Montaj Ürün (Composite)
            var bilgisayarKasasi = new MontajUrun { Id = 101, Ad = "Ofis Bilgisayarı", Fiyat = 500, StokMiktari = 5, KritikStokEsigi = 2 };
            bilgisayarKasasi.UrunEkle(ram);
            bilgisayarKasasi.UrunEkle(cpu);
            bilgisayarKasasi.UrunEkle(ssd);

            var urunListesi = new List<Urun> { ram, cpu, ssd, bilgisayarKasasi };

            return View(VeriMerkezi.Urunler);
        }
    }
}