namespace LogisticsSystem.Models.Entities.States
{
    public class OnayBekliyorDurumu : ISiparisDurumu
    {
        public void IleriAl(Siparis siparis)
        {
            // Onay bekleyen sipariş ilerletilince "Onaylandı" durumuna geçer
            // (Projene OnaylandiDurumu adında sınıfı daha önce eklemiş olduğunu varsayıyoruz)
            siparis.MevcutDurum = new OnaylandiDurumu();
        }

        public void IptalVeyaIadeEt(Siparis siparis)
        {
            // Onay beklerken iptal edilirse "İptal Edildi" durumuna geçer
            siparis.MevcutDurum = new IptalEdildiDurumu();
        }

        public string DurumAdi()
        {
            return "Onay Bekliyor";
        }
    }
}