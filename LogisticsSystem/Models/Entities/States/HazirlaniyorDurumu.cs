namespace LogisticsSystem.Models.Entities.States
{
    public class HazirlaniyorDurumu : ISiparisDurumu
    {
        public void IleriAl(Siparis siparis)
        {
            siparis.MevcutDurum = new KargodaDurumu();
        }

        public void IptalVeyaIadeEt(Siparis siparis)
        {
            // Kargoya verilmeden önce iptal edilebilir
            siparis.MevcutDurum = new IptalEdildiDurumu();
        }

        public string DurumAdi() => "Hazırlanıyor";
    }
}