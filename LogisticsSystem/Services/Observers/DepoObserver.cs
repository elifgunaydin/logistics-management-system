using LogisticsSystem.Models.Entities;

namespace LogisticsSystem.Services.Observers
{
    public class DepoObserver : IObserver
    {
        public void StokUyarisiAl(Urun urun)
        {
            // Depo görevlisinin ekranına düşecek bildirim (SignalR veya Viewbag ile UI'a taşınabilir).
            LoggerService.Instance.Log($"[SİSTEM BİLDİRİMİ] Depo Görevlisine: Lütfen '{urun.Ad}' ürünü için reyonu kontrol edin. Stok tükenmek üzere!", "Sistem");
        }
    }
}