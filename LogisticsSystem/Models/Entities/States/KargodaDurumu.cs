using System;

namespace LogisticsSystem.Models.Entities.States
{
    public class KargodaDurumu : ISiparisDurumu
    {
        public void IleriAl(Siparis siparis)
        {
            siparis.MevcutDurum = new TeslimEdildiDurumu();
        }

        public void IptalVeyaIadeEt(Siparis siparis)
        {
            // Şartname: Kargodaki ürün iptal edilemez, iade sürecine geçer!
            siparis.MevcutDurum = new IadeDurumu();
        }

        public string DurumAdi() => "Kargoda";
    }
}