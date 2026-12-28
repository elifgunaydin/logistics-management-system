using System;

namespace LogisticsSystem.Services.Odeme
{
    public class KrediKartiOdeme : IOdemeYontemi
    {
        public bool OdemeYap(decimal tutar)
        {
            // Gerçek projede burada Banka POS API (Sanal POS) entegrasyonu olur.
            LoggerService.Instance.Log($"{tutar:C2} tutarı Kredi Kartı ile başarıyla çekildi.", "Sistem");
            return true;
        }
    }
}