using System;

namespace LogisticsSystem.Services.Odeme
{
    public class HavaleOdeme : IOdemeYontemi
    {
        public bool OdemeYap(decimal tutar)
        {
            // Havale işlemleri EFT/EFT-FAST kontrolleri vs.
            LoggerService.Instance.Log($"{tutar:C2} tutarı Havale/EFT yoluyla hesaba geçti.", "Sistem");
            return true;
        }
    }
}