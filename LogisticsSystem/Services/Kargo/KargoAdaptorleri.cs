namespace LogisticsSystem.Services.Kargo
{
    public class YurticiKargoAdapter : IKargoServisi
    {
        private readonly YurticiKargoAPI _yurticiAPI;

        public YurticiKargoAdapter()
        {
            _yurticiAPI = new YurticiKargoAPI();
        }

        public decimal KargoUcretiHesapla(double agirlik, double mesafe)
        {
            // Yurtici double dönüyor, sistemimiz decimal bekliyor. Çevirimi burada yapıyoruz.
            return (decimal)_yurticiAPI.Fiyatlandir(agirlik, mesafe);
        }

        public string TakipNumarasiAl()
        {
            return _yurticiAPI.GonderiOlustur();
        }
    }

    public class ArasKargoAdapter : IKargoServisi
    {
        private readonly ArasKargoAPI _arasAPI;

        public ArasKargoAdapter()
        {
            _arasAPI = new ArasKargoAPI();
        }

        public decimal KargoUcretiHesapla(double agirlik, double mesafe)
        {
            return _arasAPI.UcretGetir(agirlik, mesafe);
        }

        public string TakipNumarasiAl()
        {
            // Aras integer dönüyor, sistemimiz string bekliyor.
            return "ARS-" + _arasAPI.TakipKoduUret().ToString();
        }
    }

    public class GlobalExpressAdapter : IKargoServisi
    {
        private readonly GlobalExpressAPI _globalAPI;

        public GlobalExpressAdapter()
        {
            _globalAPI = new GlobalExpressAPI();
        }

        public decimal KargoUcretiHesapla(double agirlik, double mesafe)
        {
            return _globalAPI.CalculateCost(agirlik, mesafe);
        }

        public string TakipNumarasiAl()
        {
            // Guid'i string'e çeviriyoruz.
            return "GLB-" + _globalAPI.CreateShipment().ToString().Substring(0, 8).ToUpper();
        }
    }
}