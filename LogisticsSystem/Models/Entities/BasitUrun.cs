namespace LogisticsSystem.Models.Entities
{
    // Leaf (Yaprak): Kendi başına var olan, alt bileşeni olmayan ürünler.
    public class BasitUrun : Urun
    {
        public override decimal ToplamFiyatHesapla()
        {
            // Basit ürünün toplam fiyatı, kendi fiyatıdır.
            return Fiyat;
        }

        public override string UrunBilgisiGetir()
        {
            return $"- Basit Ürün: {Ad} | Fiyat: {Fiyat:C2} | Stok: {StokMiktari}";
        }
    }
}
