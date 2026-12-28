using Xunit;
using LogisticsSystem.Models.Entities;
using LogisticsSystem.Models.Entities.States;

namespace LogisticsSystem.Tests
{
    public class SiparisIptalTests
    {
        [Fact]
        public void HazirlaniyorDurumu_IptalEdildiginde_DurumIptalEdildiOlmalidir()
        {
            var siparis = new Siparis { MevcutDurum = new HazirlaniyorDurumu() };

            siparis.IptalVeyaIadeEt();

            Assert.IsType<IptalEdildiDurumu>(siparis.MevcutDurum);
        }

        [Fact]
        public void BeklemedeDurumu_IptalEdildiginde_DurumIptalEdildiOlmalidir()
        {
            var siparis = new Siparis { MevcutDurum = new BeklemedeDurumu() };

            siparis.IptalVeyaIadeEt();

            Assert.IsType<IptalEdildiDurumu>(siparis.MevcutDurum);
        }
    }
}
