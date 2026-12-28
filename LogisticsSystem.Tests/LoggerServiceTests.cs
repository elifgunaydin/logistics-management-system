using Xunit;
using LogisticsSystem.Services;

namespace LogisticsSystem.Tests
{
    public class LoggerServiceTests
    {
        [Fact]
        public void LoggerService_HerZamanAyniNesneyiDondurmeli()
        {
            // Act (Eylem)
            var logger1 = LoggerService.Instance;
            var logger2 = LoggerService.Instance;

            // Assert (Doğrulama) - İki nesnenin bellekteki referansı birebir aynı mı?
            Assert.Same(logger1, logger2);
        }
    }
}