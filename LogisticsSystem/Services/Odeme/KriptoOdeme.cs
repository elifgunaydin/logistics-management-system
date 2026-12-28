using System;

namespace LogisticsSystem.Services.Odeme
{
    public class KriptoOdeme : IOdemeYontemi
    {
        public bool OdemeYap(decimal tutar)
        {
            // İleride eklenebilecek yöntem örneği. Blockchain API entegrasyonu...
            LoggerService.Instance.Log($"{tutar:C2} karşılığı Kripto para cüzdandan transfer edildi.", "Sistem");
            return true;
        }
    }
}