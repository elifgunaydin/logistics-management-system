namespace LogisticsSystem.Services.Kargo
{
    // Sepet ekranında gösterilen kargo tarifesi: ağırlığa bağlı sabit ücret + km başına ücret
    public record KargoTarifesi(string Kod, string Ad, decimal SabitUcret, decimal KmUcreti);
}
