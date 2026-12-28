using System;

namespace LogisticsSystem.Services.Kargo
{
    // 1. Yurtiçi Kargo'nun kendine has sistemi (Metot isimleri ve dönüş tipleri farklı)
    public class YurticiKargoAPI
    {
        public string GonderiOlustur() => "YRT-" + new Random().Next(1000, 9999);
        public double Fiyatlandir(double kg, double km) => (kg * 5.5) + (km * 1.2);
    }

    // 2. Aras Kargo'nun sistemi (Farklı isimlendirmeler)
    public class ArasKargoAPI
    {
        public int TakipKoduUret() => new Random().Next(100000, 999999);
        public decimal UcretGetir(double desi, double uzaklik) => (decimal)((desi * 4.8) + (uzaklik * 1.5));
    }

    // 3. Global Express (Uluslararası, farklı kur veya yapı kullanıyor olabilir)
    public class GlobalExpressAPI
    {
        public Guid CreateShipment() => Guid.NewGuid();
        public decimal CalculateCost(double weight, double distance) => (decimal)((weight * 10) + (distance * 2.5));
    }
}