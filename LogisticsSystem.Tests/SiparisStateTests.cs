using Xunit;
using LogisticsSystem.Models.Entities;

namespace LogisticsSystem.Tests
{
    public class SiparisStateTests
    {
        [Fact]
        public void KargodaDurumu_IptalVeyaIadeIsleminde_DurumuIadeyeCevirmeli()
        {
            // Arrange (Hazırlık)
            var siparis = new Siparis { Id = 1002 };

            // Sipariş aşamalarını tek tek ilerletiyoruz:
            siparis.DurumuIlerlet(); // Beklemede -> Onaylandi
            siparis.DurumuIlerlet(); // Onaylandi -> Hazirlaniyor
            siparis.DurumuIlerlet(); // Hazirlaniyor -> Kargoda (Şimdi hedef aşamadayız)

            // Act (Eylem)
            siparis.IptalVeyaIadeEt();

            // Assert (Doğrulama)
            string mevcutDurumAdi = siparis.DurumYazdir();

            // Hem gelen sonucu hem de aradığımız kelimeyi küçük harfe çevirip (ToLower)
            // karakter (İ-I) uyuşmazlığı riskini ortadan kaldırıyoruz.
            Assert.Contains("iade", mevcutDurumAdi.ToLower());
        }
    }
}