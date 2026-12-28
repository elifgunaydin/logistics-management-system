namespace LogisticsSystem.Models.Entities
{
    // Component (Bileşen): Hem basit hem de karmaşık ürünlerin ortak soyut sınıfı.
    public abstract class Urun
    {
        public int Id { get; set; }
        public string Ad { get; set; }
        public int StokMiktari { get; set; }
        public int KritikStokEsigi { get; set; }

        // Ürünün kendi baz fiyatı (Montajlı ürünlerde bu işçilik ücreti olabilir)
        public decimal Fiyat { get; set; }

        // Polimorfik metotlar: Alt sınıflar bunları kendi yapılarına göre ezecek (override)
        public abstract decimal ToplamFiyatHesapla();
        public abstract string UrunBilgisiGetir();
    }
}
