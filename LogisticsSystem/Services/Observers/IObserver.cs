using LogisticsSystem.Models.Entities;

namespace LogisticsSystem.Services.Observers
{
    // Bildirim alacak tüm sınıfların (Satın Alma, Depo vb.) uygulayacağı arayüz.
    public interface IObserver
    {
        void StokUyarisiAl(Urun urun);
    }
}