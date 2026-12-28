using LogisticsSystem.Services.Odeme; // Ödeme sınıflarının olduğu yol
using System;
using Xunit;

namespace LogisticsSystem.Tests
{
    public class OdemeFactoryTests
    {
        [Fact]
        public void Olustur_KrediKartiIstendiginde_KrediKartiNesnesiUretmelidir()
        {
            // Arrange & Act (Hazırlık ve Eylem)
            var odemeYontemi = OdemeFactory.OdemeYontemiOlustur("KrediKarti");

            // Assert (Doğrulama)
            // Fabrikanın bize tam olarak KrediKartiOdeme sınıfından bir nesne verdiğini doğruluyoruz
            Assert.IsType<KrediKartiOdeme>(odemeYontemi);
        }

        [Fact]
        public void Olustur_HavaleIstendiginde_HavaleOdemeNesnesiUretmelidir()
        {
            // Arrange & Act
            var odemeYontemi = OdemeFactory.OdemeYontemiOlustur("Havale");

            // Assert
            Assert.IsType<HavaleOdeme>(odemeYontemi);
        }

        [Fact]
        public void Olustur_GecersizYontemGirildiginde_ArgumentExceptionHatasiFirlatmalidir()
        {
            // Arrange
            string hataliYontem = "BilinmeyenOdemeYontemi";

            // Act & Assert
            // Sistemin çökmesi yerine kontrollü bir hata (Exception) fırlattığını doğruluyoruz
            Assert.Throws<ArgumentException>(() => OdemeFactory.OdemeYontemiOlustur(hataliYontem));
        }
    }
}