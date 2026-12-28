namespace LogisticsSystem.Models.Entities.States
{
    public class IptalEdildiDurumu : ISiparisDurumu
    {
        public void IleriAl(Siparis siparis)
        {
            // İptal edilen bir sipariş tekrar ileri alınamaz, bu yüzden burası boş kalır 
            // veya bir hata/uyarı fırlatılabilir.
        }

        public void IptalVeyaIadeEt(Siparis siparis)
        {
            // Sipariş zaten iptal edildiği için tekrar işlem yapmıyoruz.
        }

        public string DurumAdi()
        {
            return "İptal Edildi";
        }
    }
}