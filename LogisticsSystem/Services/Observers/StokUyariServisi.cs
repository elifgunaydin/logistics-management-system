using System.Collections.Generic;

namespace LogisticsSystem.Services.Observers
{
    // 1. Gözlemci Arayüzü (Interface)
    public interface IStokGozlemci
    {
        void StokKritikSeviyede(string urunAdi, int kalanStok);
    }

    // 2. Satın Alma Birimine Email Gönderen Sınıf
    public class EmailGozlemci : IStokGozlemci
    {
        public void StokKritikSeviyede(string urunAdi, int kalanStok)
        {
            // Gerçek projede burada SMTP (MailKit vb.) kodları olur. Biz loglayarak simüle ediyoruz.
            LoggerService.Instance.Log($"[E-POSTA GÖNDERİLDİ] Alıcı: SatinAlma@lojistik.com | Mesaj: ACİL TEDARİK! {urunAdi} ürününün stoğu {kalanStok} adede düştü.", "Sistem Otomasyonu");
        }
    }

    // 3. Depo Sorumlusuna Sistem İçi Bildirim Gönderen Sınıf
    public class SistemBildirimGozlemci : IStokGozlemci
    {
        public void StokKritikSeviyede(string urunAdi, int kalanStok)
        {
            // Depo panelinde uyarı çıkarmak için sisteme logluyoruz
            LoggerService.Instance.Log($"[SİSTEM BİLDİRİMİ] Alıcı: Depo Sorumlusu | Mesaj: DİKKAT! {urunAdi} rafta tükenmek üzere. (Kalan: {kalanStok})", "Sistem Otomasyonu");
        }
    }

    // 4. Subject (Yayıncı - Olayı Takip Eden Ana Sınıf)
    public class StokUyariServisi
    {
        private readonly List<IStokGozlemci> _gozlemciler = new List<IStokGozlemci>();

        public StokUyariServisi()
        {
            // Sisteme abone olan birimleri (Email ve Bildirim) kaydediyoruz
            _gozlemciler.Add(new EmailGozlemci());
            _gozlemciler.Add(new SistemBildirimGozlemci());
        }

        public void StokKontrolEt(string urunAdi, int kalanStok)
        {
            // Eşik değer 5 ve altı ise bildirimleri tetikle
            if (kalanStok <= 5)
            {
                foreach (var gozlemci in _gozlemciler)
                {
                    gozlemci.StokKritikSeviyede(urunAdi, kalanStok);
                }
            }
        }
    }
}