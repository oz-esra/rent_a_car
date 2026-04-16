# EasyRent (Araç Kiralama)

Bu zip, mevcut EasyRent projenize **kullanıcı/admin girişi + LocalDB + araçları DB'den çekme + kiralama/ödeme akışı** eklenmiş halidir.

## Çalıştırma
1. Visual Studio 2022/2023 (önerilir) veya VS Code + .NET 8 SDK ile açın.
2. `vm/rent_a_car/rent_a_car/rent_a_car.csproj` projesini çalıştırın.
3. İlk açılışta DB otomatik oluşur ve örnek araçlar eklenir.

## Admin bilgileri (demo)
- **E-posta:** admin@easyrent.local
- **Şifre:** Admin123!

Admin panel: `/Admin` (Araç ekle/düzenle/pasif yap)

## İstenen maddeler nasıl karşılandı?
- **Kullanıcı & Admin girişi:** ASP.NET Core Identity + Roles
- **Kullanıcı bilgileri DB'ye kaydolur:** Register + Profile Update -> DB
- **Araçlar veri tabanından çekilir:** Landing sayfası `/api/vehicles` üzerinden DB'den çeker; ayrıca `/Vehicles` sayfası da DB'den listeler.
- **Ödeme ekranı son kullanma tarihi:** `input type="month"` -> sadece Ay/Yıl
- **Kart alan validasyonları:** Kart sahibi sadece harf/boşluk; kart numarası sadece rakam (13-19)
- **Ödeme sonrası durum:** Kiralama direkt **Confirmed** (onay beklemez)
- **Teslim tarihi geçince geçmişe düşme:** `Kiralamalarım` sayfası **dropoff < now** olanları otomatik `Geçmiş` sayfasına taşır.
- **İptal edilirse ücret iadesi yok:** İptalde `CancelledNoRefund` (uyarı mesajı ile)
- **Yazıların okunurluğu:** Light/Dark tema için global CSS değişkenleri eklendi.

> Not: Bu demo projede gerçek banka/3D ödeme entegrasyonu yoktur; ödeme "başarılı" kabul edilir. Kart numarası DB'ye kaydedilmez; sadece **last4 + ay/yıl + kart sahibi** kaydedilir.
