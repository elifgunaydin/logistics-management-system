namespace LogisticsSystem.Models.Entities.States
{
    public class OnaylandiDurumu : ISiparisDurumu
    {
        public void IleriAl(Siparis siparis)
        {
            // Onaylandıktan sonraki aşama "Hazırlanıyor" aşamasıdır
            // (Eğer projende HazirlaniyorDurumu yoksa onu da benzer şekilde oluşturmalısın)
            siparis.MevcutDurum = new HazirlaniyorDurumu();
        }

        public void IptalVeyaIadeEt(Siparis siparis)
        {
            // Onaylanan sipariş müşteri tarafından iptal edilebilir
            siparis.MevcutDurum = new IptalEdildiDurumu();
        }

        public string DurumAdi()
        {
            return "Onaylandı";
        }
    }
}