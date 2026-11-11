# VARify

VARify, Türkiye futbol liglerindeki tartışmalı hakem kararlarını, VAR pozisyonlarını ve taraftar yorumlarını kayıt altına almak için geliştirilen bir web uygulamasıdır.

Platform mantığı olarak Twitter, Reddit, futbol forumu ve hakem karar arşivi karışımı bir yapı hedeflenmiştir.

Kullanıcılar maçları görüntüleyebilir, tartışmalı pozisyon ekleyebilir, pozisyonlara oy verebilir, yorum yapabilir, görsel/video yükleyebilir ve tuttukları takımı profillerine ekleyebilir.

---

## Proje Amacı

Bu projenin temel amacı, futbol maçlarında yaşanan tartışmalı kararların kullanıcılar tarafından arşivlenmesini ve topluluk tarafından değerlendirilmesini sağlamaktır.

Örnek pozisyonlar:

- Penaltı kararları
- Kırmızı ve sarı kart kararları
- Ofsayt pozisyonları
- VAR müdahaleleri
- Gol iptalleri
- Faul kararları
- Hakem / VAR uyumsuzlukları

---

## Özellikler

**Kullanıcılar**

- E-posta/şifre ile kayıt ve giriş, Google ile giriş
- SMTP ile şifre sıfırlama e-postası
- Profil sayfası ve favori takım seçimi
- Lig, takım ve maç sayfaları; ana sayfada fikstür ve puan durumu
- Tartışmalı pozisyon ekleme (dakika ve açıklama isteğe bağlı)
- Pozisyonlara görsel/video yükleme veya harici video linki ekleme
- Pozisyonlara oy verme, yorum yazma, yorumlara cevap verme ve yorum düzenleme
- İstatistik ve sıralama sayfası
- PWA desteği (ana ekrana ekleme) ve web push bildirimleri

**Yönetim (Admin / Moderatör)**

- Lig, sezon, takım ve maç yönetimi (logo yükleme, düzenleme, silme)
- Harici spor API'sinden (SportAPI7) Süper Lig fikstürü ve takımlarını içe aktarma, aylık istek kotası takibi
- Maç görevlileri (hakem, VAR vb.) kaydı
- Pozisyon ve medya onaylama/reddetme; personelin eklediği pozisyonlar otomatik onaylanır
- Kullanıcı rol yönetimi, kullanıcı yasaklama ve audit log görüntüleme
- Maçların herkese açık ya da yalnızca belirli bir kullanıcı grubuna (ZINK) görünür olması
- **Scout:** ayrı bir Python servisi üzerinden benzer futbolcu arama (bkz. [services/scout-api](services/scout-api/README.md))

**Altyapı**

- Yorum ve oylarda rate limiting, yüklenen görsellerin sıkıştırılması
- Güvenlik başlıkları ve CSP (inline script/style yok)
- Serilog ile loglama, global exception handling, IMemoryCache
- Veritabanı bağlantısını da kontrol eden `/health` uç noktası
- `sitemap.xml`, `robots.txt` ve SEO meta etiketleri

---

## Kullanılan Teknolojiler

| Katman | Kullanılan |
| --- | --- |
| Backend | ASP.NET Core (.NET 10) MVC + Web API, Entity Framework Core, ASP.NET Identity, JWT, Google OAuth, FluentValidation, Serilog, MailKit |
| Veritabanı | PostgreSQL (production'da Neon) |
| Dosya depolama | Cloudflare R2 |
| Frontend | Razor Views, özel CSS, responsive açık/koyu tema, mobil öncelikli tasarım |
| Scout servisi | Python, Flask, NumPy, Pandas (ayrıntılar kendi README'sinde) |
| Test | xUnit, EF Core InMemory, Testcontainers (PostgreSQL) |
| CI / Deploy | GitHub Actions, Docker, Render |

**Mimari:** Clean Architecture (Domain / Application / Infrastructure / Web), service layer, DTO'lar ve dependency injection.

---

## Proje Yapısı

```text
Varify
├── src
│   ├── Varify.Domain           → Entity'ler, enum'lar, sabitler
│   ├── Varify.Application      → Servis arayüzleri, DTO'lar, validasyon
│   ├── Varify.Infrastructure   → EF Core, Identity, e-posta, R2, push, harici API istemcileri
│   └── Varify.Web              → MVC controller'ları, Razor view'ları, API, middleware
├── tests
│   ├── Varify.UnitTests        → Servis testleri (EF Core InMemory)
│   └── Varify.IntegrationTests → Gerçek PostgreSQL ile testler (Testcontainers)
├── services
│   └── scout-api               → Benzer oyuncu arama servisi (Python/Flask)
├── Dockerfile
└── render.yaml
```

---

## Yerelde Çalıştırma

**Gereksinimler:** .NET 10 SDK, PostgreSQL

1. `src/Varify.Web/appsettings.Development.example.json` dosyasını kopyalayıp `appsettings.Development.json` olarak adlandırın. PostgreSQL bağlantısını, JWT anahtarını ve ilk admin bilgilerini (`SeedAdmin`) girin. Google, SMTP, R2 ve Scout ayarları yalnızca ilgili özellik için gerekir. R2 boş bırakılırsa yüklenen dosyalar yerelde `wwwroot` altına kaydedilir.
2. Veritabanı şemasını oluşturun:

   ```bash
   dotnet ef database update --project src/Varify.Infrastructure --startup-project src/Varify.Web
   ```

   Alternatif olarak `Database:ApplyMigrationsOnStartup` ayarını `true` yaparak migration'ların uygulama açılışında uygulanmasını sağlayabilirsiniz.
3. Uygulamayı başlatın:

   ```bash
   dotnet run --project src/Varify.Web
   ```

---

## Testler

```bash
dotnet test Varify.slnx
```

Entegrasyon testleri Testcontainers ile geçici bir PostgreSQL konteyneri açar; bu yüzden Docker'ın çalışıyor olması gerekir.

Her push ve pull request'te GitHub Actions ([ci.yml](.github/workflows/ci.yml)) restore, build ve test adımlarını çalıştırır.

---

## Deploy (Render)

[render.yaml](render.yaml) iki servis tanımlar:

| Servis | Açıklama |
| --- | --- |
| `varify-web` | Dockerfile ile derlenen ASP.NET Core uygulaması |
| `varify-scout-api` | `services/scout-api` altındaki Flask servisi (gunicorn) |

Gerekli ortam değişkenleri (`DATABASE_URL`, `JWT_SECRET`, SMTP, R2, Google, VAPID, SportAPI7, Scout) açıklamalarıyla birlikte `render.yaml` içinde listelenmiştir. Gizli değerler Render panelinden girilir, repoya yazılmaz.

### Uygulamayı Ayakta Tutma (UptimeRobot)

Render free plan, 15 dakika istek almayan servisleri uyutur ve ilk istekte soğuk başlatma uzun sürer. Bunu önlemek için [UptimeRobot](https://uptimerobot.com) ile servislere düzenli istek atılır.

UptimeRobot'ta her servis için bir **HTTP(s)** monitor oluşturun, aralığı **5 dakika** yapın:

| Servis | İzlenecek URL |
| --- | --- |
| varify-web | `https://<varify-web-adresi>/health` |
| varify-scout-api | `https://<varify-scout-api-adresi>/health` |

`varify-web` tarafındaki `/health` veritabanı bağlantısını da kontrol eder; bu yüzden monitor aynı zamanda DB erişim sorunlarını da yakalar ve UptimeRobot servis düştüğünde e-posta ile bildirir.
