using LogisticsSystem.Data;
using LogisticsSystem.Models;
using Microsoft.AspNetCore.Mvc;
using System.Diagnostics;

namespace LogisticsSystem.Controllers
{
    public class HomeController : Controller
    {
        public IActionResult Index()
        {
            // GERÇEK ZAMANLI VERİ HESAPLAMALARI
            ViewBag.BekleyenSiparis = VeriMerkezi.Siparisler.Count(s =>
                s.MevcutDurum.GetType().Name == "OnayBekliyorDurumu" ||
                s.MevcutDurum.GetType().Name == "OnaylandiDurumu" ||
                s.MevcutDurum.GetType().Name == "HazirlaniyorDurumu" ||
                s.MevcutDurum.GetType().Name == "BeklemedeDurumu");

            ViewBag.YoldakiKargolar = VeriMerkezi.Siparisler.Count(s => s.MevcutDurum.GetType().Name == "KargodaDurumu");

            // Stok miktarı 5 ve altındaysa kritik stok sayılır
            ViewBag.KritikStok = VeriMerkezi.Urunler.Count(u => u.StokMiktari <= 5);

            ViewBag.TeslimEdilen = VeriMerkezi.Siparisler.Count(s => s.MevcutDurum.GetType().Name == "TeslimEdildiDurumu");

            return View();
        }

        public IActionResult Privacy()
        {
            return View();
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}
