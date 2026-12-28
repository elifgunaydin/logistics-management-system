using Xunit;
using LogisticsSystem.Models.Entities;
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

        [Fact]
        public void SiparisSureciniYonet_OdenenTutar_KargoVeEkHizmetleriIcermeli()
        {
            var siparis = new Siparis { Id = 1004, MusteriId = "TestKullanici@lojistik.com" };

            var sonuc = new SiparisFacade().SiparisSureciniYonet(
                siparis, "KrediKarti", 5000m, "Aras", siparis.MusteriId, 2.5, 100, true, true);

            // Kargo: (2.5 x 4.8 + 100 x 1.5 + 50 sigorta) x 1.10 = 233.20
            Assert.Equal(5233.20m, sonuc.OdenenTutar);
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
