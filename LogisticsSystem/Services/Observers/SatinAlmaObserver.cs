using LogisticsSystem.Models.Entities;
using System;

namespace LogisticsSystem.Services.Observers
{
    public class SatinAlmaObserver : IObserver
    {
        public void StokUyarisiAl(Urun urun)
        {
            // Gerçek bir projede burada SMTP ile mail atma kodları olur.
            // Singleton Logger
            LoggerService.Instance.Log($"[E-POSTA GÖNDERİLDİ] Satın Alma Birimine: '{urun.Ad}' ürününün stoğu kritik seviyenin altında! (Kalan: {urun.StokMiktari})", "Sistem");
        }
    }
}