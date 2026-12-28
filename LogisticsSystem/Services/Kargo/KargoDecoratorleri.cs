namespace LogisticsSystem.Services.Kargo
{
    // 1. Temel Decorator Sınıfı
    public abstract class KargoServisDecorator : IKargoServisi
    {
        protected readonly IKargoServisi _kargoServisi;

        public KargoServisDecorator(IKargoServisi kargoServisi)
        {
            _kargoServisi = kargoServisi;
        }

        public virtual string TakipNumarasiAl() => _kargoServisi.TakipNumarasiAl();

        public virtual decimal KargoUcretiHesapla(double agirlik, double mesafe)
        {
            return _kargoServisi.KargoUcretiHesapla(agirlik, mesafe);
        }
    }

    // 2. Sigortalı Gönderim Ek Hizmeti
    public class SigortaDecorator : KargoServisDecorator
    {
        public const decimal SigortaBedeli = 50.00m;

        public SigortaDecorator(IKargoServisi kargoServisi) : base(kargoServisi) { }

        public override decimal KargoUcretiHesapla(double agirlik, double mesafe)
        {
            // Ana ücretin üzerine 50 TL sigorta bedeli ekler
            return base.KargoUcretiHesapla(agirlik, mesafe) + SigortaBedeli;
        }
    }

    // 3. Kırılacak Eşya Koruması Ek Hizmeti
    public class KirilacakEsyaDecorator : KargoServisDecorator
    {
        public const decimal KorumaOrani = 0.10m;

        public KirilacakEsyaDecorator(IKargoServisi kargoServisi) : base(kargoServisi) { }

        public override decimal KargoUcretiHesapla(double agirlik, double mesafe)
        {
            // Ana ücretin üzerine %10 koruma bedeli ekler
            decimal anaUcret = base.KargoUcretiHesapla(agirlik, mesafe);
            return anaUcret + (anaUcret * KorumaOrani);
        }
    }
}