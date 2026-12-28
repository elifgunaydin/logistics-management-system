using Xunit;
using LogisticsSystem.Models.Entities;

namespace LogisticsSystem.Tests
{
    public class UrunCompositeTests
    {
        [Fact]
        public void MontajUrun_IcerisindekiParcalarin_ToplamFiyatiniDogruHesaplamali()
        {
            // Arrange (Hazırlık)
            var islemci = new BasitUrun { Ad = "İşlemci", Fiyat = 3000m };
            var ram = new BasitUrun { Ad = "RAM", Fiyat = 1000m };

            var bilgisayarKasasi = new MontajUrun { Ad = "Oyun Bilgisayarı", Fiyat = 0m };

            // DÜZELTME: 'ParcaEkle' yerine MontajUrun sınıfındaki 'UrunEkle' metodunu kullanıyoruz
            bilgisayarKasasi.UrunEkle(islemci);
            bilgisayarKasasi.UrunEkle(ram);

            // Act (Eylem)
            decimal toplamFiyat = bilgisayarKasasi.ToplamFiyatHesapla();

            // Assert (Doğrulama) - 3000 + 1000 = 4000m olmalı
            Assert.Equal(4000m, toplamFiyat);
        }
    }
}