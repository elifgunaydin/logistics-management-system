using Xunit;
using LogisticsSystem.Services.Facade;
using LogisticsSystem.Models.Entities;

namespace LogisticsSystem.Tests
{
    public class SiparisFacadeTests
    {
        [Fact]
        public void SiparisSureciniYonet_GecerliVerilerle_BasariliSonucDonmeli()
        {
            // Arrange (Hazırlık)
            var facade = new SiparisFacade();

            // ÇÖZÜM: Facade'in ihtiyaç duyabileceği MusteriId alanını da dolduruyoruz
            var siparis = new Siparis
            {
                Id = 1003,
                MusteriId = "TestKullanici@lojistik.com"
            };

            // Act (Eylem) - Geçerli bir Kredi Kartı ödemesi ve Aras Kargo seçimi simüle ediliyor
            SiparisSonuc sonuc = facade.SiparisSureciniYonet(
                siparis,
                "KrediKarti",
                5000m,
                "Aras",
                "TestKullanici@lojistik.com",
                2.5,
                100,
                false,
                false);

            // Assert (Doğrulama)
            Assert.NotNull(sonuc); // Sonuç objesinin başarıyla döndüğünden emin olalım
            Assert.True(sonuc.BasariliMi, "Sipariş süreci başarısız oldu!");
            Assert.NotNull(sonuc.TakipNo); // Takip numarası kesinlikle üretilmiş olmalı
            Assert.False(string.IsNullOrWhiteSpace(sonuc.TakipNo), "Takip No boş döndü!");
        }
    }
}