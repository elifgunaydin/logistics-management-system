# Akıllı Tedarik ve Lojistik Yönetim Sistemi

[![Testler](https://github.com/elifgunaydin/logistics-management-system/actions/workflows/tests.yml/badge.svg)](https://github.com/elifgunaydin/logistics-management-system/actions/workflows/tests.yml)

Sipariş, stok, ödeme ve kargo süreçlerini dört farklı kullanıcı rolüyle yöneten bir ASP.NET Core MVC uygulaması. Projenin odağı, iş kurallarını **8 tasarım deseniyle** modüler ve test edilebilir biçimde kurmaktır.

Üniversitede nesne yönelimli analiz ve tasarım dersi için geliştirilmiştir.

**Teknolojiler:** C#, .NET 10, ASP.NET Core MVC, ASP.NET Core Identity, Entity Framework Core, SQL Server LocalDB, Bootstrap, xUnit

## Roller

- **Müşteri:** ürünleri görür, sepete ekler, ödeme ve kargo seçerek sipariş verir, siparişini takip, iptal veya iade eder
- **Yönetici:** tüm siparişleri, stokları ve sistem loglarını yönetir
- **Depo görevlisi:** stok ekler ve düşer, kritik stok uyarılarını görür
- **Kurye:** teslimat durumunu ilerletir, hatalı ürünü iadeye alır

![Kullanım durumu diyagramı](images/use-case.png)

## Tasarım desenleri

| Desen | Sınıf | Kullanım amacı |
|---|---|---|
| Singleton | `LoggerService` | Tek ve iş parçacığı güvenli log nesnesi oluşturma |
| Factory Method | `OdemeFactory` | Kredi kartı, havale ve kripto ödeme nesnelerini üretme |
| Facade | `SiparisFacade` | Ödeme, kargo ve loglamayı tek metotta toplama |
| Adapter | `ArasKargoAdapter`, `YurticiKargoAdapter`, `GlobalExpressAdapter` | Farklı kargo servislerini ortak arayüze uydurma |
| Decorator | `SigortaDecorator`, `KirilacakEsyaDecorator` | Kargo ücretine ek hizmet ekleme |
| Composite | `BasitUrun`, `MontajUrun` | İç içe parçalı ürünlerin fiyatını hesaplama |
| State | `ISiparisDurumu` ve durum sınıfları | Sipariş aşamaları arasındaki geçişler |
| Observer | `StokUyariServisi` | Stok 5 ve altına düşünce ilgili birimleri uyarma |

![Sınıf diyagramı](images/sinif.png)

### Sipariş akışı

![Sıralama diyagramı](images/siralama.png)

### Sipariş durumları

![Durum diyagramı](images/durum.png)

## Çalıştırma

Gerekenler: .NET 10 SDK ve SQL Server LocalDB (Windows).

```bash
cd LogisticsSystem
dotnet tool install --global dotnet-ef
dotnet user-secrets set "PersonelSifreleri:Yonetici" "<şifre>"
dotnet user-secrets set "PersonelSifreleri:DepoGorevlisi" "<şifre>"
dotnet user-secrets set "PersonelSifreleri:Kurye" "<şifre>"
dotnet ef database update
dotnet run --launch-profile https
```

Uygulama `https://localhost:7038` adresinde açılır. Şifreler en az 6 karakter olmalı; büyük harf, küçük harf, rakam ve özel karakter içermelidir. İlk açılışta şu hesaplar oluşturulur: `admin@lojistik.com`, `depo@lojistik.com`, `kurye@lojistik.com`. Şifresi tanımlanmayan hesap oluşturulmaz. Kayıt sayfasından açılan hesaplar müşteri rolünü alır.

## Testler

Tasarım desenlerini ve sipariş kurallarını doğrulayan 22 birim testi vardır. Testler her push'ta GitHub Actions ile çalışır:

```bash
dotnet test LogisticsSystem.Tests
```

## Sınırlılıklar

- Veritabanında yalnızca kullanıcılar ve roller tutulur. Ürün, sepet ve siparişler bellektedir; uygulama yeniden başlayınca sıfırlanır.
- Ödeme, kargo ve e-posta servisleri simülasyondur; gerçek bir servise bağlanmaz.
