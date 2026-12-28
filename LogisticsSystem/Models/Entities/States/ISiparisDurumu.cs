namespace LogisticsSystem.Models.Entities.States
{
    public interface ISiparisDurumu
    {
        void IleriAl(Siparis siparis);
        void IptalVeyaIadeEt(Siparis siparis);
        string DurumAdi();
    }
}