using Xunit;
using LogisticsSystem.Services.Kargo;

namespace LogisticsSystem.Tests
{
    public class KargoDecoratorTests
    {
        [Fact]
        public void SigortaDecorator_KargoUcretine_50TL_Eklemeli()
        {
            // Arrange (Hazırlık)
            IKargoServisi standartKargo = new ArasKargoAdapter();
            var sigortaliKargo = new SigortaDecorator(standartKargo);

            double agirlik = 5;
            double mesafe = 100;

            // Act (Eylem)
            decimal standartUcret = standartKargo.KargoUcretiHesapla(agirlik, mesafe);
            decimal sigortaliUcret = sigortaliKargo.KargoUcretiHesapla(agirlik, mesafe);

            // Assert (Doğrulama) - Sigortalı ücret, standart ücretten tam 50 TL fazla mı?
            Assert.Equal(standartUcret + 50m, sigortaliUcret);
        }
    }
}