using System;

namespace LogisticsSystem.Models.Entities.States
{
    public class TeslimEdildiDurumu : ISiparisDurumu
    {
        public void IleriAl(Siparis siparis)
        {
            throw new InvalidOperationException("Teslim edilen sipariş daha fazla ilerletilemez.");
        }

        public void IptalVeyaIadeEt(Siparis siparis)
        {
            siparis.MevcutDurum = new IadeDurumu(); // Teslimden sonra iade edilebilir.
        }

        public string DurumAdi() => "Teslim Edildi";
    }
}
