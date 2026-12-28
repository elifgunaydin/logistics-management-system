using System;

namespace LogisticsSystem.Services.Odeme
{
    public class OdemeFactory
    {
        // Ödeme tipine göre ilgili nesneyi üretip döndüren Fabrika Metodu
        public static IOdemeYontemi OdemeYontemiOlustur(string tip)
        {
            // Gelen string'i normalize edelim (büyük/küçük harf duyarlılığını kaldırmak için)
            tip = tip?.Trim().ToLower();

            switch (tip)
            {
                case "kredikarti":
                    return new KrediKartiOdeme();
                case "havale":
                    return new HavaleOdeme();
                case "kripto":
                    return new KriptoOdeme();
                default:
                    throw new ArgumentException("Geçersiz veya desteklenmeyen ödeme yöntemi seçildi.");
            }
        }
    }
}