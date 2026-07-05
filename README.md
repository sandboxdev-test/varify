# VARify

VARify, Türkiye futbol liglerindeki tartışmalı hakem kararlarını, VAR pozisyonlarını ve taraftar yorumlarını kayıt altına almak için geliştirilen bir web uygulamasıdır.

Platform mantığı olarak Twitter, Reddit, futbol forumu ve hakem karar arşivi karışımı bir yapı hedeflenmiştir.

Kullanıcılar maçları görüntüleyebilir, tartışmalı pozisyon ekleyebilir, pozisyonlara oy verebilir, yorum yapabilir, görsel yükleyebilir ve tuttukları takımı profillerine ekleyebilir.

---

## Proje Amacı

Bu projenin temel amacı, futbol maçlarında yaşanan tartışmalı kararların kullanıcılar tarafından arşivlenmesini ve topluluk tarafından değerlendirilmesini sağlamaktır.

Örnek pozisyonlar:

- Penaltı kararları
- Kırmızı kart kararları
- Ofsayt pozisyonları
- VAR müdahaleleri
- Gol iptalleri
- Faul kararları
- Hakem / VAR uyumsuzlukları

---

## MVP Kapsamı

Bu proje şu anda MVP seviyesindedir.

Tamamlanan ana özellikler:

- Kullanıcı kayıt sistemi
- Kullanıcı giriş sistemi
- JWT tabanlı authentication
- Cookie üzerinden MVC authentication desteği
- Profil sayfası
- Favori takım seçme
- Takım listeleme
- Admin takım yönetimi
- Admin lig yönetimi
- Admin sezon yönetimi
- Admin maç oluşturma
- Maç listeleme
- Maç detay sayfası
- Tartışmalı pozisyon ekleme
- Pozisyona görsel yükleme
- Pozisyona oy verme
- Yorum yazma
- Yoruma cevap yazma
- Kullanıcının kendi pozisyonlarını görmesi
- Admin/moderatör pozisyon onaylama ve reddetme
- Türkçe UI metinleri
- Serilog logging
- Global exception handling
- IMemoryCache ile temel cache kullanımı

---

## Kullanılan Teknolojiler

Backend:

- ASP.NET Core
- ASP.NET Core MVC
- ASP.NET Core Web API
- Entity Framework Core
- PostgreSQL
- ASP.NET Identity
- JWT Authentication
- FluentValidation
- Serilog
- IMemoryCache

Frontend:

- Razor Views
- Custom CSS
- Responsive dark theme
- Mobil öncelikli tasarım yaklaşımı

Mimari:

- Clean Architecture
- Katmanlı yapı
- Service layer
- DTO kullanımı
- Dependency Injection
- Repository mantığına uygun servis soyutlamaları

---

## Proje Yapısı

Genel klasör yapısı:

```text
Varify
├── src
│   ├── Varify.Domain
│   ├── Varify.Application
│   ├── Varify.Infrastructure
│   └── Varify.Web

Development ortamı için `appsettings.Development.example.json` dosyasını kopyalayıp `appsettings.Development.json` olarak yeniden adlandırın ve kendi PostgreSQL bilgilerinizi girin.


------------------------

Kullanım Raporu — Varify Geliştirme Turu (2026-07-01)
Yapılanlar
#	Değişiklik	Dosyalar
1	Gereksiz DB sorgusu düzeltildi — MatchIncidentService.GetByIdAsync artık oy özetini IVoteService üzerinden tekrar sorgulamıyor, ana sorguda zaten hesaplanan sayıları kullanıyor + sadece mevcut kullanıcının oyu için tek indeksli sorgu	MatchIncidentService.cs
2	/health endpoint eklendi (DB bağlantısını kontrol eder)	HealthChecks/DatabaseHealthCheck.cs, Program.cs
3	CSP sıkılaştırıldı — script-src'ten unsafe-inline kaldırıldı (inline script yok, doğrulandı). style-src bilerek dokunulmadı (aşağıda neden açıklanıyor)	SecurityHeadersMiddleware.cs
4	Audit log eklendi — pozisyon onay/red işlemleri artık kim/ne zaman/hangi kayıt bilgisiyle loglanıyor	AuditLog entity, IAuditLogService/AuditLogService, migration AddAuditLogs
5	Şifre sıfırlama akışı (log-only MVP, senin seçimin) — /auth/forgot-password, /auth/reset-password. Gerçek e-posta gönderilmiyor, sıfırlama linki Serilog loguna yazılıyor. Enumeration koruması var (hesap olsun olmasın aynı mesaj dönüyor)	AuthService.cs, AuthController.cs, yeni view'lar
6	Test projesi — tests/Varify.UnitTests (xUnit + EF Core InMemory), 18 test, hepsi geçiyor. VoteService, CommentService (yanıt iç içe yerleştirme dahil), MatchIncidentService (oy özeti refactoru + audit log dahil), MatchService pagination, AuditLogService kapsanıyor	tests/Varify.UnitTests/**
7	CI/CD — GitHub Actions workflow: her push/PR'da restore+build+test	.github/workflows/ci.yml
8	Bonus bulgu: Projede "ZinkFutbol → Varify" isim değişikliğinden kalma ölü bir dosya vardı (ZinkFutbolDbContextModelSnapshot.cs) — aynı sınıfı ikinci kez tanımlıyordu, migration eklerken derleme hatası verdi, tespit edip sildim	silindi
Doğrulama
dotnet build Varify.slnx → 0 hata, 0 uyarı
dotnet test Varify.slnx → 18/18 test başarılı
CI'daki tam komut zinciri (restore → build --configuration Release → test --configuration Release) elle çalıştırılıp doğrulandı.
Uygulamayı gerçek tarayıcıda çalıştıramadım — ortamda ne yerel Postgres ne de çalışan Docker daemon var. Bu yüzden /health ve şifre sıfırlama akışının gerçek HTTP isteğiyle uçtan uca testi yapılamadı; sadece derleme/statik doğrulama var.
Bilerek Yapılmayanlar
style-src CSP'si hâlâ unsafe-inline içeriyor. Takım renkleri ve oy çubuğu genişlikleri birçok view'da inline style="" ile ayarlanıyor. Bunu kaldırmak için JS/CSSOM tabanlı bir teknik gerekiyor ama tarayıcı davranışını burada görsel doğrulayamadığım için riske girmedim — CSS injection zaten script injection kadar tehlikeli değil, düşük öncelikli.
Gerçek e-posta gönderimi yok — SMTP/SendGrid gibi bir sağlayıcı seçilmedi (senin talimatınla log-only bırakıldı). İleride bir sağlayıcıya karar verilirse kolayca eklenebilir (mevcut ForgotPasswordAsync metodu tek değişiklik noktası).
Entegrasyon testi yok — sadece EF Core InMemory ile unit test yazıldı, gerçek Postgres'e karşı test yok (ortamda erişilebilir bir Postgres olmadığı için).
Deploy Öncesi Not
Yeni AddAuditLogs migration'ı var — bir sonraki deploy'da (Render'da ApplyMigrationsOnStartup=true iken veya manuel dotnet ef database update ile) uygulanması gerekiyor.