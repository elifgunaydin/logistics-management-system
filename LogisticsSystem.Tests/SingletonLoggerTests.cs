using LogisticsSystem.Services;
using Xunit;

namespace LogisticsSystem.Tests
{
    public class SingletonLoggerTests
    {
        [Fact]
        public void LoggerService_Cagrilarda_AyniNesneReferansiniDonmelidir()
        {
            // Arrange & Act
            var logger1 = LoggerService.Instance;
            var logger2 = LoggerService.Instance;

            // Assert
            // İki değişken de bellekte birebir aynı adresi/nesneyi göstermelidir
            Assert.Same(logger1, logger2);
        }
    }
}