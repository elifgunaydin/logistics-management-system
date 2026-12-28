using LogisticsSystem.Models.Entities;
using Xunit;

namespace LogisticsSystem.Tests
{
    public class UrunTests
    {
        [Fact]
        public void BasitUrun_ToplamFiyat_SadeceKendiFiyatiniDonmelidir()
        {
            // Arrange (Hazırlık)
            var ram = new BasitUrun { Ad = "8GB RAM", Fiyat = 800 };

            // Act (Eylem)
            var sonuc = ram.ToplamFiyatHesapla();

            // Assert (Doğrulama)
            Assert.Equal(800, sonuc);
        }

        [Fact]
        public void MontajUrun_ToplamFiyat_BilesenlerinFiyatiniToplayarakDonmelidir()
        {
            // Arrange (Hazırlık)
            var kasa = new MontajUrun { Ad = "Boş Kasa", Fiyat = 1000 };
            kasa.UrunEkle(new BasitUrun { Ad = "Anakart", Fiyat = 1500 });
            kasa.UrunEkle(new BasitUrun { Ad = "İşlemci", Fiyat = 3500 });

            // Act (Eylem)
            var sonuc = kasa.ToplamFiyatHesapla();

            // Assert (Doğrulama)
            // Kasa(1000) + Anakart(1500) + İşlemci(3500) = 6000 olmalı
            Assert.Equal(6000, sonuc);
        }
    }
}