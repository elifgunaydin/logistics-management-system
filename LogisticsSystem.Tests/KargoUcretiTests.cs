using Xunit;
using LogisticsSystem.Services.Facade;
using LogisticsSystem.Services.Kargo;

namespace LogisticsSystem.Tests
{
    public class KargoUcretiTests
    {
        [Fact]
        public void KirilacakEsyaDecorator_KargoUcretine_YuzdeOnEklemeli()
        {
            IKargoServisi standartKargo = new ArasKargoAdapter();
            var korumaliKargo = new KirilacakEsyaDecorator(standartKargo);

            Assert.Equal(standartKargo.KargoUcretiHesapla(5, 100) * 1.10m, korumaliKargo.KargoUcretiHesapla(5, 100));
        }

        // Sepet ekranı ücreti "sabit + km x birim" olarak gösterir; gerçek hesapla aynı çıkmalı
        [Theory]
        [InlineData("Aras")]
        [InlineData("Yurtici")]
        [InlineData("Global")]
        public void SepetTarifesi_SiparistekiKargoUcretiyleAyniOlmali(string firma)
        {
            var kargo = SiparisFacade.KargoServisiSec(firma);
            decimal sabit = kargo.KargoUcretiHesapla(5, 0);
            decimal km = kargo.KargoUcretiHesapla(0, 1);

            Assert.Equal(kargo.KargoUcretiHesapla(5, 100), sabit + 100 * km);
        }
    }
}
