using System.Collections.Generic;
using System.Text;

namespace LogisticsSystem.Models.Entities
{
    // Composite (Bileşik): İçerisinde başka ürünleri barındıran karmaşık ürün.
    public class MontajUrun : Urun
    {
        // Kapsülleme: Dışarıdan doğrudan listeye müdahale edilmesini engelliyoruz.
        private readonly List<Urun> _altUrunler = new List<Urun>();

        public void UrunEkle(Urun urun)
        {
            _altUrunler.Add(urun);
        }

        public void UrunCikar(Urun urun)
        {
            _altUrunler.Remove(urun);
        }

        public override decimal ToplamFiyatHesapla()
        {
            // Montajlı ürünün kendi fiyatı (örn: montaj/işçilik ücreti) ile başlıyoruz.
            decimal toplam = Fiyat;

            foreach (var urun in _altUrunler)
            {
                // Recursive (özyineli) çağrı: Alt ürün montajlıysa onun da içindekileri hesaplar.
                toplam += urun.ToplamFiyatHesapla();
            }

            return toplam;
        }

        public override string UrunBilgisiGetir()
        {
            StringBuilder sb = new StringBuilder();
            sb.AppendLine($"+ Karmaşık Ürün: {Ad} | Toplam Fiyat: {ToplamFiyatHesapla():C2} | Kendi Stoğu: {StokMiktari}");
            sb.AppendLine($"  [{Ad}] İçindeki Parçalar:");

            foreach (var urun in _altUrunler)
            {
                // İç içe geçmiş hiyerarşiyi metin olarak birleştirir
                sb.AppendLine($"    {urun.UrunBilgisiGetir()}");
            }

            return sb.ToString();
        }
    }
}
