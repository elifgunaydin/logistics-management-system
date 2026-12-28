using System;

namespace LogisticsSystem.Models.Entities.States
{
    public class IadeDurumu : ISiparisDurumu
    {
        public void IleriAl(Siparis siparis)
        {
            throw new InvalidOperationException("İade edilen sipariş ilerletilemez.");
        }

        public void IptalVeyaIadeEt(Siparis siparis)
        {
            throw new InvalidOperationException("Zaten iade sürecinde.");
        }

        public string DurumAdi() => "İade Edildi";
    }
}
