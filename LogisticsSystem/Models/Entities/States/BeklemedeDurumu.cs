namespace LogisticsSystem.Models.Entities.States
{
    public class BeklemedeDurumu : ISiparisDurumu
    {
        public void IleriAl(Siparis siparis)
        {
            siparis.MevcutDurum = new OnaylandiDurumu();
        }

        public void IptalVeyaIadeEt(Siparis siparis)
        {
            siparis.MevcutDurum = new IptalEdildiDurumu();
        }

        public string DurumAdi() => "Beklemede";
    }
}