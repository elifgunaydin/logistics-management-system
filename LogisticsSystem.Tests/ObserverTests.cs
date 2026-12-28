using LogisticsSystem.Services;
using LogisticsSystem.Services.Observers;
using System.Linq;
using Xunit;

namespace LogisticsSystem.Tests
{
    public class ObserverTests
    {
        [Fact]
        public void StokKontrolEt_StokEsikDegerinAltindaysa_BildirimTetiklenmelidir()
        {
            // Arrange (Hazırlık)
            var uyariServisi = new StokUyariServisi();
            int oncekiLogSayisi = LoggerService.Instance.Loglar.Count;
            string testUrunAdi = "Kritik_Test_Urunu_123"; // Eşsiz bir isim veriyoruz

            // Act (Eylem) - Stoğu kritik seviyeye (4) düşürüyoruz
            uyariServisi.StokKontrolEt(testUrunAdi, 4);

            // Assert (Doğrulama)
            // Önceki logları atla (Skip), sadece yeni eklenenler içinde bu ürüne ait log var mı kontrol et
            bool logEklendiMi = LoggerService.Instance.Loglar
                                    .Skip(oncekiLogSayisi)
                                    .Any(l => l.Islem.Contains(testUrunAdi));

            Assert.True(logEklendiMi, "Kritik stok uyarısı loglara yazılmadı!");
        }

        [Fact]
        public void StokKontrolEt_StokEsikDegerinUstundeyse_BildirimTetiklenmemelidir()
        {
            // Arrange
            var uyariServisi = new StokUyariServisi();
            int oncekiLogSayisi = LoggerService.Instance.Loglar.Count;
            string testUrunAdi = "Guvenli_Test_Urunu_999";

            // Act - Stok güvenli seviyede (10)
            uyariServisi.StokKontrolEt(testUrunAdi, 10);

            // Assert
            // Güvenli olduğu için loglarda bu ürüne ait HİÇBİR uyarı olmamalı
            bool logVarMi = LoggerService.Instance.Loglar
                                .Skip(oncekiLogSayisi)
                                .Any(l => l.Islem.Contains(testUrunAdi));

            Assert.False(logVarMi, "Stok güvenli olmasına rağmen uyarı logu atıldı!");
        }
    }
}