using LogisticsSystem.Models.Entities;
using Xunit;

namespace LogisticsSystem.Tests
{
    public class SiparisStateTests2
    {
        [Fact]
        public void YeniSiparis_Olusturuldugunda_IlkDurumOnayBekliyorOlmalidir()
        {
            // Arrange & Act
            var siparis = new Siparis();

            // Assert
            Assert.Equal("Onay Bekliyor", siparis.MevcutDurum.DurumAdi());
        }

        [Fact]
        public void Siparis_IleriAlindiginda_DurumOnaylandiOlarakDegismelidir()
        {
            // Arrange
            var siparis = new Siparis(); // Onay Bekliyor durumunda başlar

            // Act
            siparis.DurumuIlerlet();

            // Assert
            Assert.Equal("Onaylandı", siparis.MevcutDurum.DurumAdi());
        }

        [Fact]
        public void OnayBekleyenSiparis_IptalEdildiginde_DurumIptalEdildiOlmalidir()
        {
            // Arrange
            var siparis = new Siparis();

            // Act
            siparis.IptalVeyaIadeSüreciniBaslat();

            // Assert
            Assert.Equal("İptal Edildi", siparis.MevcutDurum.DurumAdi());
        }
    }
}