using LogisticsSystem.Data;
using LogisticsSystem.Models.Entities;
using LogisticsSystem.Services;
using LogisticsSystem.Services.Facade;
using LogisticsSystem.Services.Kargo;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using static LogisticsSystem.Data.VeriMerkezi;

namespace LogisticsSystem.Controllers
{
    [Authorize] // Giriş yapmayan sepete erişemez
    public class SepetController : Controller
    {
        // 1. Ürünü Sepete Ekleme Metodu
        [HttpPost]
        public IActionResult Ekle(int urunId, int adet = 1)
        {
            string email = User.Identity.Name;
            var urun = VeriMerkezi.Urunler.FirstOrDefault(u => u.Id == urunId);

            if (urun == null || urun.StokMiktari < adet)
                return BadRequest("Ürün bulunamadı veya yetersiz stok!");

            // Kullanıcının sepeti yoksa oluştur
            if (!VeriMerkezi.Sepetler.ContainsKey(email))
                VeriMerkezi.Sepetler[email] = new List<SepetElemani>();

            var sepet = VeriMerkezi.Sepetler[email];
            var sepettekiUrun = sepet.FirstOrDefault(s => s.SecilenUrun.Id == urunId);

            if (sepettekiUrun != null)
                sepettekiUrun.Adet += adet;
            else
                sepet.Add(new SepetElemani { SecilenUrun = urun, Adet = adet });

            TempData["Mesaj"] = $"{urun.Ad} sepete eklendi!";
            return RedirectToAction("Index", "Urun"); // Ürünler listesine geri dön
        }

        // 2. Sepeti Görüntüleme ve Ödeme/Kargo Seçimi (Müşteri Ekranı)
        public IActionResult Index()
        {
            string email = User.Identity.Name;
            if (!VeriMerkezi.Sepetler.ContainsKey(email) || VeriMerkezi.Sepetler[email].Count == 0)
            {
                ViewBag.Mesaj = "Sepetiniz şu an boş.";
                return View(new List<SepetElemani>());
            }

            var sepet = VeriMerkezi.Sepetler[email];

            // Ekrandaki kargo ücreti, siparişte kullanılan tarifeden hesaplanır
            double toplamAgirlik = ToplamAgirlikHesapla(sepet);
            ViewBag.KargoTarifeleri = new[] { ("Aras", "Aras Kargo"), ("Yurtici", "Yurtiçi Kargo"), ("Global", "Global Express") }
                .Select(f =>
                {
                    var kargo = SiparisFacade.KargoServisiSec(f.Item1);
                    return new KargoTarifesi(f.Item1, f.Item2, kargo.KargoUcretiHesapla(toplamAgirlik, 0), kargo.KargoUcretiHesapla(0, 1));
                })
                .ToList();

            return View(sepet);
        }

        // 3. Siparişi Onaylama, Stok Düşme ve Sepeti Boşaltma
        [HttpPost]
        public IActionResult SiparisTamamla(string odemeYontemi, string kargoFirmasi, double mesafe, bool sigortaIste, bool kirilacakEsya)
        {
            string email = User.Identity.Name;
            if (!VeriMerkezi.Sepetler.ContainsKey(email) || VeriMerkezi.Sepetler[email].Count == 0)
                return RedirectToAction("Index");

            var sepet = VeriMerkezi.Sepetler[email];

            // Sepetteki ürünlerin toplam fiyatı ve ağırlığını hesapla
            decimal sepetToplami = sepet.Sum(s => s.SecilenUrun.ToplamFiyatHesapla() * s.Adet);
            double toplamAgirlik = ToplamAgirlikHesapla(sepet);

            // Facade Desenini Çağır (Kargo ve Ödeme İşlemleri)
            var yeniSiparis = new Siparis { Id = new Random().Next(1000, 9999), MusteriId = email };
            var facade = new SiparisFacade();
            var sonuc = facade.SiparisSureciniYonet(yeniSiparis, odemeYontemi, sepetToplami, kargoFirmasi, email, toplamAgirlik, mesafe, sigortaIste, kirilacakEsya);

            if (sonuc.BasariliMi)
            {
                // Facade'den gelen numarayı sipariş nesnesine kalıcı olarak kaydediyoruz
                yeniSiparis.TakipNo = sonuc.TakipNo;

                yeniSiparis.MevcutDurum = new LogisticsSystem.Models.Entities.States.OnayBekliyorDurumu();

                // Sepetteki ürünleri siparişin içine kopyala
                yeniSiparis.SiparisDetaylari = new List<SepetElemani>(sepet);

                // Stok düşme işlemi ve observer tetiklenmesi
                var uyariServisi = new LogisticsSystem.Services.Observers.StokUyariServisi();

                foreach (var item in sepet)
                {
                    var depodakiUrun = VeriMerkezi.Urunler.First(u => u.Id == item.SecilenUrun.Id);
                    depodakiUrun.StokMiktari -= item.Adet;

                    // Her stok düşüşünde eşik değeri kontrol et
                    uyariServisi.StokKontrolEt(depodakiUrun.Ad, depodakiUrun.StokMiktari);
                }

                VeriMerkezi.Siparisler.Add(yeniSiparis);
                VeriMerkezi.Sepetler[email].Clear();

                // Singleton logger ile kritik stok düşme işlemini logluyoruz
                LoggerService.Instance.Log($"Yeni sipariş alındı (#{yeniSiparis.Id}). Stoklar güncellendi.", email);

                TempData["Mesaj"] = $"Sipariş Alındı! Takip No: {sonuc.TakipNo}";
                return RedirectToAction("Index", "Home");
            }

            return BadRequest(sonuc.Mesaj);
        }

        // Temsili: Her ürün 2.5 KG sayılıyor
        private static double ToplamAgirlikHesapla(List<SepetElemani> sepet) => sepet.Count * 2.5;
    }
}