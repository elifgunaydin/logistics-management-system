using LogisticsSystem.Models.Entities;
using LogisticsSystem.Services;
using LogisticsSystem.Services.Observers;
using System.Collections.Generic;

namespace AkilliTedarikLojistik.Services
{
    // Subject (Yayıncı): Durumu değiştiğinde gözlemcilere haber veren sınıf.
    public class StokYonetimServisi
    {
        // Gözlemcilerin (Abonelerin) listesi
        private readonly List<IObserver> _gozlemciler = new List<IObserver>();

        public void AboneEkle(IObserver gozlemci)
        {
            _gozlemciler.Add(gozlemci);
        }

        public void AboneCikar(IObserver gozlemci)
        {
            _gozlemciler.Remove(gozlemci);
        }

        // Stok düştüğünde çağrılacak metot
        private void BildirimleriTetikle(Urun urun)
        {
            foreach (var gozlemci in _gozlemciler)
            {
                gozlemci.StokUyarisiAl(urun);
            }
        }

        // Satış işlemi veya stoktan düşme metodu
        public void StoktanDus(Urun urun, int satilanMiktar)
        {
            urun.StokMiktari -= satilanMiktar;

            LoggerService.Instance.Log($"Satış yapıldı. '{urun.Ad}' ürününden {satilanMiktar} adet çıkış yapıldı. Güncel Stok: {urun.StokMiktari}", "Sistem");

            // Kritik kontrol: Stok eşiğin altına düştü mü?
            if (urun.StokMiktari < urun.KritikStokEsigi)
            {
                LoggerService.Instance.Log($"UYARI: '{urun.Ad}' için kritik stok eşiği ({urun.KritikStokEsigi}) aşıldı! Süreç başlatılıyor...", "Sistem");
                BildirimleriTetikle(urun); // Observer'ları tetikle
            }
        }
    }
}