using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using LogisticsSystem.Models.Entities;
using LogisticsSystem.Services;
using LogisticsSystem.Data;

namespace LogisticsSystem.Controllers
{
    [Authorize] // Bu sınıftaki hiçbir işleme giriş yapmamış (anonim) kullanıcı erişemez.
    public class SiparisController : Controller
    {
        // ====================================================================
        // 1. MÜŞTERİ ROLÜNE AİT İŞLEMLER
        // ====================================================================

        [Authorize(Roles = "Musteri")]
        public IActionResult Siparislerim()
        {
            string email = User.Identity.Name;
            // Sadece bu müşteriye ait siparişleri Veri Merkezinden bulup listeliyoruz
            var siparisler = VeriMerkezi.Siparisler.Where(s => s.MusteriId == email).ToList();
            return View(siparisler);
        }

        [Authorize(Roles = "Musteri")]
        [HttpPost]
        public IActionResult MusteriSiparisIslem(int siparisId, string islemTipi)
        {
            string email = User.Identity.Name;
            var siparis = VeriMerkezi.Siparisler.FirstOrDefault(s => s.Id == siparisId && s.MusteriId == email);

            if (siparis == null) return NotFound();

            string durumAdi = siparis.MevcutDurum.GetType().Name;

            if (islemTipi == "Iptal")
            {
                // "Onay Bekliyor", "Onaylandı" ve "Hazırlanıyor" iken iptal edilebilir.
                if (durumAdi == "OnayBekliyorDurumu" || durumAdi == "OnaylandiDurumu" || durumAdi == "HazirlaniyorDurumu" || durumAdi == "BeklemedeDurumu")
                {
                    siparis.IptalVeyaIadeEt();
                    StoklariGeriYukle(siparis, email); // Stok iadesi
                    TempData["Mesaj"] = "Siparişiniz başarıyla iptal edildi.";
                }
                else
                {
                    TempData["Hata"] = "Sipariş kargoya verildiği için iptal edilemez, iade talep edebilirsiniz!";
                }
            }
            else if (islemTipi == "Iade")
            {
                // Sadece "Kargoda" veya "Teslim Edildi" ise iade edilebilir.
                if (durumAdi == "KargodaDurumu" || durumAdi == "TeslimEdildiDurumu")
                {
                    siparis.IptalVeyaIadeEt();
                    StoklariGeriYukle(siparis, email); // Stok iadesi
                    TempData["Mesaj"] = "İade talebiniz başarıyla alındı.";
                }
                else
                {
                    TempData["Hata"] = "Ürün henüz size kargolanmadığı için iade talep edilemez!";
                }
            }

            return RedirectToAction("Siparislerim");
        }


        // ====================================================================
        // 2. YÖNETİCİ ROLÜNE AİT İŞLEMLER
        // ====================================================================

        [Authorize(Roles = "Yonetici")]
        public IActionResult SistemLoglariniGoruntule()
        {
            // Singleton loglardan veriyi çekip arayüze gönderiyoruz (En yeniler en üstte)
            var loglar = LoggerService.Instance.Loglar.OrderByDescending(l => l.Tarih).ToList();
            return View(loglar);
        }

        [Authorize(Roles = "Yonetici")]
        public IActionResult TumSiparisleriYonet()
        {
            // Veri merkezindeki tüm siparişleri arayüze gönderiyoruz
            var tumSiparisler = VeriMerkezi.Siparisler.OrderByDescending(s => s.Id).ToList();
            return View(tumSiparisler);
        }

        [Authorize(Roles = "Yonetici")]
        [HttpPost]
        public IActionResult AdminSiparisIslem(int siparisId, string islem)
        {
            var siparis = VeriMerkezi.Siparisler.FirstOrDefault(s => s.Id == siparisId);
            if (siparis == null) return NotFound();

            string durum = siparis.MevcutDurum.GetType().Name;

            if (islem == "Iptal")
            {
                // Kargoda ve Teslim Edildi değilse yönetici iptal edebilir
                if (durum != "KargodaDurumu" && durum != "TeslimEdildiDurumu" && durum != "IptalEdildiDurumu" && durum != "IadeDurumu")
                {
                    siparis.IptalVeyaIadeEt();
                    StoklariGeriYukle(siparis, User.Identity.Name); // Stokları iade et
                    LoggerService.Instance.Log($"Yönetici siparişi iptal etti. Takip No: {siparis.TakipNo}", User.Identity.Name);
                    TempData["Mesaj"] = "Sipariş başarıyla iptal edildi ve stoklar geri yüklendi.";
                }
                else
                {
                    TempData["Hata"] = "Bu sipariş kargoya verildiği veya tamamlandığı için iptal edilemez!";
                }
            }
            else if (islem == "Ileri")
            {
                if (durum != "TeslimEdildiDurumu" && durum != "IptalEdildiDurumu" && durum != "IadeDurumu")
                {
                    siparis.DurumuIlerlet();
                    LoggerService.Instance.Log($"Yönetici sipariş durumunu ilerletti. Takip No: {siparis.TakipNo}", User.Identity.Name);
                    TempData["Mesaj"] = "Sipariş durumu başarıyla bir sonraki aşamaya geçirildi.";
                }
            }

            return RedirectToAction("TumSiparisleriYonet");
        }


        // ====================================================================
        // 3. DEPO GÖREVLİSİ ROLÜNE AİT İŞLEMLER
        // ====================================================================

        [Authorize(Roles = "Yonetici, DepoGorevlisi")]
        [HttpGet]
        public IActionResult StokGuncelle()
        {
            // Tüm ürünleri listelemek için View'a gönderiyoruz
            return View(VeriMerkezi.Urunler);
        }

        [Authorize(Roles = "Yonetici, DepoGorevlisi")]
        [HttpPost]
        public IActionResult StokGuncelleIslem(int urunId, int miktar, string islemTipi)
        {
            var urun = VeriMerkezi.Urunler.FirstOrDefault(u => u.Id == urunId);
            if (urun != null && miktar > 0)
            {
                if (islemTipi == "Dus")
                {
                    if (urun.StokMiktari < miktar)
                    {
                        TempData["Hata"] = $"Hata: Stok eksiye düşemez! {urun.Ad} için mevcut stok sadece: {urun.StokMiktari}";
                        return RedirectToAction("StokGuncelle");
                    }
                    urun.StokMiktari -= miktar;
                    LoggerService.Instance.Log($"{urun.Ad} stoğundan {miktar} adet düşüldü.", User.Identity?.Name ?? "Depo");

                    // Depocu manuel düşürdüğünde eşik değer kontrolü yap
                    var uyariServisi = new LogisticsSystem.Services.Observers.StokUyariServisi();
                    uyariServisi.StokKontrolEt(urun.Ad, urun.StokMiktari);

                    TempData["Mesaj"] = "Stok başarıyla düşüldü.";
                }
                else
                {
                    urun.StokMiktari += miktar;
                    LoggerService.Instance.Log($"{urun.Ad} stoğuna {miktar} adet eklendi.", User.Identity?.Name ?? "Depo");
                    TempData["Mesaj"] = "Stok başarıyla eklendi.";
                }
            }
            return RedirectToAction("StokGuncelle");
        }

        [Authorize(Roles = "DepoGorevlisi, Yonetici")]
        [HttpPost]
        public IActionResult SiparisHazirla(int siparisId)
        {
            var siparis = VeriMerkezi.Siparisler.FirstOrDefault(s => s.Id == siparisId);
            if (siparis != null) siparis.DurumuIlerlet();

            LoggerService.Instance.Log($"Sipariş ({siparisId}) depo görevlisi tarafından hazırlandı.", User.Identity?.Name ?? "Depo");
            return RedirectToAction("TumSiparisleriYonet");
        }


        // ====================================================================
        // 4. KURYE ROLÜNE AİT İŞLEMLER
        // ====================================================================

        [Authorize(Roles = "Kurye")]
        public IActionResult TeslimatListem()
        {
            // Siparişleri View'a (Arayüze) gönderiyoruz
            return View(VeriMerkezi.Siparisler);
        }

        [Authorize(Roles = "Kurye")]
        [HttpPost]
        public IActionResult KargoDurumGuncelle(int siparisId, string islem)
        {
            var siparis = VeriMerkezi.Siparisler.FirstOrDefault(s => s.Id == siparisId);
            if (siparis == null) return NotFound();

            if (islem == "Ileri")
            {
                // Kurye her tıkladığında süreç state design pattern ile bir adım ileri gider
                siparis.DurumuIlerlet();
                TempData["Mesaj"] = $"Sipariş durumu başarıyla: {siparis.MevcutDurum.DurumAdi()} yapıldı.";
            }
            else if (islem == "HataIade")
            {
                // Ürün hatalıysa Kargodayken direkt iade sürecine geçirilebilir.
                siparis.IptalVeyaIadeEt();
                StoklariGeriYukle(siparis, User.Identity.Name); // Stok iadesi
                TempData["Mesaj"] = $"Ürün hatalı olarak işaretlendi ve iade sürecine geçirildi.";
            }

            LoggerService.Instance.Log($"Kurye teslimat işlem yaptı. Sipariş ID: {siparisId} - İşlem: {islem}", User.Identity?.Name ?? "Kurye");
            return RedirectToAction("TeslimatListem");
        }

        // İptal/İade edilen siparişteki ürünlerin stoklarını geri yükleyen yardımcı metot
        private void StoklariGeriYukle(Siparis siparis, string islemYapan)
        {
            foreach (var item in siparis.SiparisDetaylari)
            {
                var depodakiUrun = VeriMerkezi.Urunler.FirstOrDefault(u => u.Id == item.SecilenUrun.Id);
                if (depodakiUrun != null)
                {
                    depodakiUrun.StokMiktari += item.Adet;
                }
            }
            // Singleton logger ile işlemi kayıt altına alıyoruz
            LoggerService.Instance.Log($"Sipariş (#{siparis.Id}) iptal/iade edildi. Stoklar geri yüklendi.", islemYapan);
        }
    }
}