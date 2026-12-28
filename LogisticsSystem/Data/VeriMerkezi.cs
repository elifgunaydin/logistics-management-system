using LogisticsSystem.Models.Entities;
using System.Collections.Generic;

namespace LogisticsSystem.Data
{
    public static class VeriMerkezi
    {
        // Sistemdeki tüm ürünler burada tutulacak
        public static List<Urun> Urunler { get; set; } = new List<Urun>();

        // Verilen tüm siparişler burada tutulacak
        public static List<Siparis> Siparisler { get; set; } = new List<Siparis>();

        // Kullanıcının Email adresine göre sepetini tutan sözlük (Dictionary)
        public static Dictionary<string, List<SepetElemani>> Sepetler { get; set; } = new Dictionary<string, List<SepetElemani>>();

        // Sistemi ilk açtığımızda depoda hazır bulunacak ürünler
        public static void SahteVerileriYukle()
        {
            if (Urunler.Count == 0)
            {
                Urunler.Add(new BasitUrun { Id = 1, Ad = "8GB DDR4 RAM", Fiyat = 800, StokMiktari = 20 });
                Urunler.Add(new BasitUrun { Id = 2, Ad = "Intel i5 İşlemci", Fiyat = 3500, StokMiktari = 10 });
                Urunler.Add(new BasitUrun { Id = 3, Ad = "500GB SSD", Fiyat = 1200, StokMiktari = 15 });

                var kasa = new MontajUrun { Id = 4, Ad = "Ofis Bilgisayarı", Fiyat = 500, StokMiktari = 5 };
                kasa.UrunEkle(new BasitUrun { Ad = "Anakart", Fiyat = 1500 });
                kasa.UrunEkle(new BasitUrun { Ad = "Kasa", Fiyat = 1000 });
                Urunler.Add(kasa);
            }
        }
    }
}