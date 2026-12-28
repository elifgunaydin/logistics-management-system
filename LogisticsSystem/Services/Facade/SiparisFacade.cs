using LogisticsSystem.Models.Entities;
using LogisticsSystem.Services.Odeme;
using LogisticsSystem.Services.Kargo;
using LogisticsSystem.Services;

namespace LogisticsSystem.Services.Facade
{
    public class SiparisFacade
    {
        // Sepet ekranı da aynı tarifeyi kullanabilsin diye firma seçimi tek yerde yapılır
        public static IKargoServisi KargoServisiSec(string kargoFirmasi)
        {
            if (kargoFirmasi == "Aras") return new ArasKargoAdapter();
            if (kargoFirmasi == "Yurtici") return new YurticiKargoAdapter();
            return new GlobalExpressAdapter();
        }

        // Metot parametrelerine kargo hesaplaması için gerekli verileri ekledik
        public SiparisSonuc SiparisSureciniYonet(Siparis siparis, string odemeTipi, decimal tutar, string kargoFirmasi, string kullaniciAdi, double agirlik, double mesafe, bool sigortaIstiyorMu, bool kirilacakEsyaMi)
        {
            var sonuc = new SiparisSonuc();

            // 1. Kargo Alt Sistemi (Adapter Pattern)
            IKargoServisi kargo = KargoServisiSec(kargoFirmasi);

            // Decorator Pattern (Ek Hizmetler) ***
            if (sigortaIstiyorMu)
            {
                kargo = new SigortaDecorator(kargo);
            }

            if (kirilacakEsyaMi)
            {
                kargo = new KirilacakEsyaDecorator(kargo);
            }

            decimal kargoUcreti = kargo.KargoUcretiHesapla(agirlik, mesafe);
            decimal odenecekTutar = tutar + kargoUcreti;

            // 2. Ödeme Alt Sistemi (ürünler + kargo birlikte tahsil edilir)
            IOdemeYontemi odeme = OdemeFactory.OdemeYontemiOlustur(odemeTipi);
            bool odemeBasarili = odeme.OdemeYap(odenecekTutar);

            if (!odemeBasarili)
            {
                sonuc.BasariliMi = false;
                sonuc.Mesaj = "Ödeme işlemi başarısız oldu.";
                return sonuc;
            }

            // 3. Sipariş Durum Alt Sistemi
            siparis.DurumuIlerlet();

            // Ödeme alındıktan sonra takip numarası üretilir
            sonuc.TakipNo = kargo.TakipNumarasiAl();
            sonuc.OdenenTutar = odenecekTutar;

            // 4. Loglama Alt Sistemi 
            LoggerService.Instance.Log($"Sipariş tamamlandı. Ödenen Tutar: {odenecekTutar:C2}, Kargo Ücreti: {kargoUcreti:C2}, Kargo: {kargoFirmasi}, Takip No: {sonuc.TakipNo}", kullaniciAdi);

            sonuc.BasariliMi = true;
            sonuc.Mesaj = $"Sipariş alındı. Kargo Ücreti: {kargoUcreti:C2} -";
            return sonuc;
        }
    }
}