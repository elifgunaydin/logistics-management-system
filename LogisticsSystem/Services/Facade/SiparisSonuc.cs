namespace LogisticsSystem.Services.Facade
{
    // Facade sınıfının dışarıya döneceği cevap paketi
    public class SiparisSonuc
    {
        public bool BasariliMi { get; set; }
        public string TakipNo { get; set; }
        public decimal OdenenTutar { get; set; }
        public string Mesaj { get; set; }
    }
}