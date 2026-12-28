namespace LogisticsSystem.Services.Odeme
{
    // Sistemdeki tüm ödeme tiplerinin ortak sözleşmesi
    public interface IOdemeYontemi
    {
        bool OdemeYap(decimal tutar);
    }
}