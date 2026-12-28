namespace LogisticsSystem.Services.Kargo
{
    // Sistemimizin anladığı standart kargo arayüzü
    public interface IKargoServisi
    {
        string TakipNumarasiAl();
        decimal KargoUcretiHesapla(double agirlik, double mesafe);
    }
}