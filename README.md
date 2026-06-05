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
ZinkFutbol
├── src
│   ├── ZinkFutbol.Domain
│   ├── ZinkFutbol.Application
│   ├── ZinkFutbol.Infrastructure
│   └── ZinkFutbol.Web

Development ortamı için `appsettings.Development.example.json` dosyasını kopyalayıp `appsettings.Development.json` olarak yeniden adlandırın ve kendi PostgreSQL bilgilerinizi girin.