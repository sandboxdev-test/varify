# VARify MVP Test Senaryoları

Bu dosya, ZINK Futbol MVP sürümünün temel kullanıcı, admin, yetki, medya, yorum, oy ve veri yönetimi akışlarını test etmek için hazırlanmıştır.

Testlerden önce uygulama çalıştırılmalıdır:

```powershell
dotnet run --project src/ZinkFutbol.Web
```

Varsayılan development adresi:

```text
http://localhost:5281
```

Default admin kullanıcısı:

```text
Email: admin@zinkfutbol.com
Password: Admin123!
```

---

## 1. Auth Testleri

### 1.1 Kayıt Olma

Adres:

```text
/auth/register
```

Test adımları:

```text
1. Yeni kullanıcı adı gir.
2. Yeni email gir.
3. Şifre gir.
4. Kayıt ol butonuna bas.
```

Beklenen sonuç:

```text
Kullanıcı başarıyla oluşmalı.
Ana sayfaya yönlenmeli.
Navbar'da Giriş / Katıl yerine kullanıcı adı görünmeli.
ZINK_AUTH_TOKEN cookie oluşmalı.
```

Kontrol sonucu:

```text
[ ] Başarılı
[ ] Başarısız
```

---

### 1.2 Giriş Yapma

Adres:

```text
/auth/login
```

Test adımları:

```text
1. Var olan kullanıcı email adresini gir.
2. Şifre gir.
3. Giriş yap butonuna bas.
```

Beklenen sonuç:

```text
Ana sayfaya yönlenmeli.
Navbar'da kullanıcı adı görünmeli.
Çıkış Yap butonu görünmeli.
```

Kontrol sonucu:

```text
[ ] Başarılı
[ ] Başarısız
```

---

### 1.3 Çıkış Yapma

Test adımları:

```text
1. Giriş yapmış kullanıcıyla navbar'daki Çıkış Yap butonuna bas.
```

Beklenen sonuç:

```text
Cookie silinmeli.
Navbar'da Giriş / Katıl görünmeli.
Yetkili sayfalara erişim engellenmeli.
```

Kontrol sonucu:

```text
[ ] Başarılı
[ ] Başarısız
```

---

## 2. Profil Testleri

### 2.1 Profil Sayfası

Adres:

```text
/profile
```

Test adımları:

```text
1. Giriş yapmış kullanıcıyla profil sayfasına git.
```

Beklenen sonuç:

```text
DisplayName görünmeli.
Email görünmeli.
Rol bilgisi görünmeli.
Favori takım alanı görünmeli.
Kısayollar görünmeli.
```

Kontrol sonucu:

```text
[ ] Başarılı
[ ] Başarısız
```

---

### 2.2 Favori Takım Güncelleme

Adres:

```text
/profile
```

Test adımları:

```text
1. Favori takım dropdown'ından bir takım seç.
2. Favori takımı güncelle butonuna bas.
```

Beklenen sonuç:

```text
"Favori takımın güncellendi." mesajı görünmeli.
Seçilen takım profil kartında görünmeli.
Sayfa yenilenince seçili takım korunmalı.
```

Kontrol sonucu:

```text
[ ] Başarılı
[ ] Başarısız
```

---

## 3. Takım Testleri

### 3.1 Takım Listesi

Adres:

```text
/teams
```

Test adımları:

```text
1. Takımlar sayfasını aç.
```

Beklenen sonuç:

```text
Takımlar kart olarak listelenmeli.
Logo varsa görünmeli.
Logo yoksa takım baş harfleri görünmeli.
Takım kısa adı görünmeli.
Renk bilgileri görünmeli.
```

Kontrol sonucu:

```text
[ ] Başarılı
[ ] Başarısız
```

---

### 3.2 Admin Takım Yönetimi

Adres:

```text
/admin/teams
```

Test adımları:

```text
1. Admin kullanıcıyla giriş yap.
2. Takım Yönetimi sayfasına git.
```

Beklenen sonuç:

```text
Takımlar listelenmeli.
Takım Ekle butonu görünmeli.
Her takım için Düzenle linki görünmeli.
```

Kontrol sonucu:

```text
[ ] Başarılı
[ ] Başarısız
```

---

### 3.3 Takım Ekleme

Adres:

```text
/admin/teams/create
```

Test adımları:

```text
1. Takım adı gir.
2. Kısa ad gir.
3. Logo URL gir veya boş bırak.
4. Ana renk gir.
5. İkincil renk gir.
6. Slug gir veya boş bırak.
7. Takımı oluştur butonuna bas.
```

Beklenen sonuç:

```text
Takım oluşturulmalı.
Admin takım listesine yönlenmeli.
Yeni takım /admin/teams sayfasında görünmeli.
Yeni takım /teams sayfasında görünmeli.
```

Kontrol sonucu:

```text
[ ] Başarılı
[ ] Başarısız
```

---

### 3.4 Takım Düzenleme

Adres:

```text
/admin/teams/{id}/edit
```

Test adımları:

```text
1. Var olan takımın Düzenle linkine bas.
2. Takım adını, kısa adını veya renklerini değiştir.
3. Takımı güncelle butonuna bas.
```

Beklenen sonuç:

```text
Takım güncellenmeli.
Admin takım listesine yönlenmeli.
Güncel bilgiler /teams sayfasında görünmeli.
```

Kontrol sonucu:

```text
[ ] Başarılı
[ ] Başarısız
```

---

## 4. Lig Testleri

### 4.1 Lig Yönetimi

Adres:

```text
/admin/leagues
```

Test adımları:

```text
1. Admin kullanıcıyla Lig Yönetimi sayfasına git.
```

Beklenen sonuç:

```text
Ligler listelenmeli.
Lig Ekle butonu görünmeli.
Her lig için Düzenle linki görünmeli.
```

Kontrol sonucu:

```text
[ ] Başarılı
[ ] Başarısız
```

---

### 4.2 Lig Ekleme

Adres:

```text
/admin/leagues/create
```

Test adımları:

```text
1. Lig adı gir.
2. Ülke bilgisi gir.
3. Logo URL gir veya boş bırak.
4. Slug gir veya boş bırak.
5. Ligi oluştur butonuna bas.
```

Beklenen sonuç:

```text
Lig oluşturulmalı.
Admin lig listesine yönlenmeli.
Yeni lig /admin/leagues sayfasında görünmeli.
```

Kontrol sonucu:

```text
[ ] Başarılı
[ ] Başarısız
```

---

### 4.3 Lig Düzenleme

Adres:

```text
/admin/leagues/{id}/edit
```

Test adımları:

```text
1. Var olan ligin Düzenle linkine bas.
2. Lig bilgilerini değiştir.
3. Ligi güncelle butonuna bas.
```

Beklenen sonuç:

```text
Lig güncellenmeli.
Admin lig listesine yönlenmeli.
Güncel bilgiler görünmeli.
```

Kontrol sonucu:

```text
[ ] Başarılı
[ ] Başarısız
```

---

## 5. Sezon Testleri

### 5.1 Sezon Yönetimi

Adres:

```text
/admin/seasons
```

Test adımları:

```text
1. Admin kullanıcıyla Sezon Yönetimi sayfasına git.
```

Beklenen sonuç:

```text
Sezonlar listelenmeli.
Aktif / Pasif etiketi görünmeli.
Sezon Ekle butonu görünmeli.
Her sezon için Düzenle linki görünmeli.
```

Kontrol sonucu:

```text
[ ] Başarılı
[ ] Başarısız
```

---

### 5.2 Sezon Ekleme

Adres:

```text
/admin/seasons/create
```

Test adımları:

```text
1. Lig seç.
2. Sezon adı gir.
3. Başlangıç tarihi gir.
4. Bitiş tarihi gir.
5. İsteğe bağlı olarak "Bu sezon aktif olsun" seçeneğini işaretle.
6. Sezonu oluştur butonuna bas.
```

Beklenen sonuç:

```text
Sezon oluşturulmalı.
Admin sezon listesine yönlenmeli.
Yeni sezon /admin/seasons sayfasında görünmeli.
Yeni sezon maç oluşturma sayfasındaki sezon dropdown'ında görünmeli.
```

Kontrol sonucu:

```text
[ ] Başarılı
[ ] Başarısız
```

---

### 5.3 Sezon Düzenleme

Adres:

```text
/admin/seasons/{id}/edit
```

Test adımları:

```text
1. Var olan sezonun Düzenle linkine bas.
2. Sezon adı, tarih aralığı, lig veya aktiflik bilgisini değiştir.
3. Sezonu güncelle butonuna bas.
```

Beklenen sonuç:

```text
Sezon güncellenmeli.
Aktif/Pasif etiketi doğru görünmeli.
Maç oluşturma sayfasında güncel bilgiler görünmeli.
```

Kontrol sonucu:

```text
[ ] Başarılı
[ ] Başarısız
```

---

## 6. Maç Testleri

### 6.1 Maç Listeleme

Adres:

```text
/matches
```

Test adımları:

```text
1. Maçlar sayfasını aç.
```

Beklenen sonuç:

```text
Maçlar listelenmeli.
Takım adları görünmeli.
Skor varsa görünmeli.
Lig ve sezon bilgisi görünmeli.
Tarih görünmeli.
Maç durumu Türkçe görünmeli.
Detay linki çalışmalı.
```

Kontrol sonucu:

```text
[ ] Başarılı
[ ] Başarısız
```

---

### 6.2 Maç Oluşturma

Adres:

```text
/admin/matches/create
```

Test adımları:

```text
1. Sezon seç.
2. Ev sahibi takım seç.
3. Deplasman takımı seç.
4. Maç tarihi gir.
5. İsteğe bağlı skor gir.
6. Stadyum bilgisi gir.
7. Hakem bilgisi gir.
8. VAR hakemi bilgisi gir.
9. Maçı oluştur butonuna bas.
```

Beklenen sonuç:

```text
Maç oluşturulmalı.
Maç detay sayfasına yönlenmeli.
Maç /matches listesinde görünmeli.
```

Kontrol sonucu:

```text
[ ] Başarılı
[ ] Başarısız
```

---

### 6.3 Aynı Takımla Maç Oluşturma

Adres:

```text
/admin/matches/create
```

Test adımları:

```text
1. Ev sahibi ve deplasman takımını aynı seç.
2. Maçı oluştur butonuna bas.
```

Beklenen sonuç:

```text
"Ev sahibi ve deplasman takımı aynı olamaz." hatası görünmeli.
Maç oluşturulmamalı.
```

Kontrol sonucu:

```text
[ ] Başarılı
[ ] Başarısız
```

---

### 6.4 Maç Detayı

Adres:

```text
/matches/{id}
```

Test adımları:

```text
1. Herhangi bir maçın Detay linkine bas.
```

Beklenen sonuç:

```text
Ev sahibi takım görünmeli.
Deplasman takımı görünmeli.
Skor görünmeli.
Lig/sezon görünmeli.
Maç tarihi görünmeli.
Hakem bilgileri görünmeli.
Onaylanmış pozisyonlar görünmeli.
Pozisyon Ekle butonu görünmeli.
```

Kontrol sonucu:

```text
[ ] Başarılı
[ ] Başarısız
```

---

## 7. Pozisyon Testleri

### 7.1 Pozisyon Ekleme

Adres:

```text
/matches/{matchId}/incidents/create
```

Test adımları:

```text
1. Dakika gir.
2. Uzatma dakikası varsa gir.
3. Pozisyon türü seç.
4. Başlık gir.
5. Açıklama gir.
6. Hakem kararı seç.
7. VAR kararı seç.
8. Pozisyonu gönder butonuna bas.
```

Beklenen sonuç:

```text
Pozisyon oluşturulmalı.
Durumu Onay Bekliyor olmalı.
Pozisyon detayına yönlenmeli.
```

Kontrol sonucu:

```text
[ ] Başarılı
[ ] Başarısız
```

---

### 7.2 Pozisyon Dropdown Türkçe Kontrolü

Adres:

```text
/matches/{matchId}/incidents/create
```

Kontrol edilecek değerler:

```text
Penalty görünmemeli, Penaltı görünmeli.
RedCard görünmemeli, Kırmızı Kart görünmeli.
GoalDecision görünmemeli, Gol Kararı görünmeli.
NoDecision görünmemeli, Karar Yok görünmeli.
PenaltyGiven görünmemeli, Penaltı Verildi görünmeli.
PenaltyNotGiven görünmemeli, Penaltı Verilmedi görünmeli.
GoalGiven görünmemeli, Gol Verildi görünmeli.
GoalCancelled görünmemeli, Gol İptal Edildi görünmeli.
FoulGiven görünmemeli, Faul Verildi görünmeli.
OffsideGiven görünmemeli, Ofsayt Verildi görünmeli.
OnFieldReview görünmemeli, Saha Kenarı İncelemesi görünmeli.
```

Beklenen sonuç:

```text
Tüm dropdown değerleri Türkçe görünmeli.
```

Kontrol sonucu:

```text
[ ] Başarılı
[ ] Başarısız
```

---

### 7.3 Kendi Pozisyonlarım

Adres:

```text
/my/incidents
```

Test adımları:

```text
1. Giriş yapmış kullanıcıyla Pozisyonlarım sayfasına git.
```

Beklenen sonuç:

```text
Kullanıcının eklediği pozisyonlar görünmeli.
Onay Bekliyor / Onaylandı / Reddedildi durumları Türkçe görünmeli.
Detay linkleri çalışmalı.
```

Kontrol sonucu:

```text
[ ] Başarılı
[ ] Başarısız
```

---

## 8. Medya Testleri

### 8.1 Görsel Yükleme

Adres:

```text
/incidents/{id}
```

Test adımları:

```text
1. Giriş yapmış kullanıcıyla kendi Onay Bekliyor pozisyonuna git.
2. PNG, JPG, JPEG veya WEBP dosyası seç.
3. Yükle butonuna bas.
```

Beklenen sonuç:

```text
Görsel başarıyla yüklenmeli.
Medya bölümünde görünmeli.
Dosya wwwroot/uploads/incidents altında oluşmalı.
```

Kontrol sonucu:

```text
[ ] Başarılı
[ ] Başarısız
```

---

### 8.2 Boş Dosya Yükleme

Adres:

```text
/incidents/{id}
```

Test adımları:

```text
1. Dosya seçmeden Yükle butonuna bas.
```

Beklenen sonuç:

```text
"Lütfen bir görsel dosyası seç." hatası görünmeli.
Dosya kaydedilmemeli.
```

Kontrol sonucu:

```text
[ ] Başarılı
[ ] Başarısız
```

---

### 8.3 Yetkisiz Medya Yükleme

Test adımları:

```text
1. Normal kullanıcıyla başka bir kullanıcının pozisyonuna medya yüklemeyi dene.
```

Beklenen sonuç:

```text
İşlem engellenmeli.
Hata mesajı görünmeli.
Dosya kaydedilmemeli.
```

Kontrol sonucu:

```text
[ ] Başarılı
[ ] Başarısız
```

---

## 9. Admin Pozisyon Onay Testleri

### 9.1 Onay Bekleyenler

Adres:

```text
/admin/incidents/pending
```

Test adımları:

```text
1. Admin kullanıcıyla Onay Bekleyenler sayfasına git.
```

Beklenen sonuç:

```text
Onay bekleyen pozisyonlar listelenmeli.
Onayla ve Reddet butonları görünmeli.
Pozisyon detay linki çalışmalı.
```

Kontrol sonucu:

```text
[ ] Başarılı
[ ] Başarısız
```

---

### 9.2 Pozisyon Onaylama

Adres:

```text
/admin/incidents/pending
```

Test adımları:

```text
1. Onay bekleyen bir pozisyon için Onayla butonuna bas.
```

Beklenen sonuç:

```text
Pozisyon Onaylandı durumuna geçmeli.
Onay bekleyenler listesinden çıkmalı.
Maç detayında görünmeli.
Ana sayfadaki trend pozisyonlarda görünebilir.
```

Kontrol sonucu:

```text
[ ] Başarılı
[ ] Başarısız
```

---

### 9.3 Pozisyon Reddetme

Adres:

```text
/admin/incidents/pending
```

Test adımları:

```text
1. Onay bekleyen bir pozisyon için Reddet butonuna bas.
2. Confirm penceresini onayla.
```

Beklenen sonuç:

```text
Pozisyon Reddedildi durumuna geçmeli.
Onay bekleyenler listesinden çıkmalı.
Maç detayındaki public listede görünmemeli.
Kullanıcının /my/incidents sayfasında Reddedildi görünmeli.
```

Kontrol sonucu:

```text
[ ] Başarılı
[ ] Başarısız
```

---

## 10. Oy Testleri

### 10.1 Oy Verme

Adres:

```text
/incidents/{id}
```

Test adımları:

```text
1. Onaylanmış bir pozisyona git.
2. Evet, doğru veya Hayır, yanlış butonuna bas.
```

Beklenen sonuç:

```text
"Oyun kaydedildi." mesajı görünmeli.
Oy yüzdesi güncellenmeli.
Senin oyun alanı Türkçe görünmeli.
```

Kontrol sonucu:

```text
[ ] Başarılı
[ ] Başarısız
```

---

### 10.2 Oy Değiştirme

Adres:

```text
/incidents/{id}
```

Test adımları:

```text
1. Önce Evet oyu ver.
2. Sonra Hayır oyu ver.
```

Beklenen sonuç:

```text
Kullanıcının oyu güncellenmeli.
Aynı kullanıcının iki ayrı oyu oluşmamalı.
Yüzdeler değişmeli.
```

Kontrol sonucu:

```text
[ ] Başarılı
[ ] Başarısız
```

---

## 11. Yorum Testleri

### 11.1 Yorum Yazma

Adres:

```text
/incidents/{id}
```

Test adımları:

```text
1. Onaylanmış pozisyona yorum yaz.
2. Yorumu gönder butonuna bas.
```

Beklenen sonuç:

```text
"Yorum eklendi." mesajı görünmeli.
Yorum listede görünmeli.
```

Kontrol sonucu:

```text
[ ] Başarılı
[ ] Başarısız
```

---

### 11.2 Boş Yorum

Adres:

```text
/incidents/{id}
```

Test adımları:

```text
1. Boş yorum gönder.
```

Beklenen sonuç:

```text
"Yorum içeriği boş olamaz." hatası görünmeli.
Yorum eklenmemeli.
```

Kontrol sonucu:

```text
[ ] Başarılı
[ ] Başarısız
```

---

### 11.3 Cevap Yazma

Adres:

```text
/incidents/{id}
```

Test adımları:

```text
1. Var olan yorumun altındaki cevap alanından cevap yaz.
2. Cevapla butonuna bas.
```

Beklenen sonuç:

```text
"Cevap eklendi." mesajı görünmeli.
Cevap ana yorumun altında görünmeli.
```

Kontrol sonucu:

```text
[ ] Başarılı
[ ] Başarısız
```

---

## 12. Yetki Testleri

### 12.1 Giriş Yapmamış Kullanıcı

Test edilecek adresler:

```text
/profile
/my/incidents
/admin/teams
/admin/leagues
/admin/seasons
/admin/matches/create
/admin/incidents/pending
```

Test adımları:

```text
1. Çıkış yap.
2. Yukarıdaki adresleri tek tek açmayı dene.
```

Beklenen sonuç:

```text
Yetkisiz erişim engellenmeli.
Login sayfasına yönlenmeli veya 401/403 dönmeli.
```

Kontrol sonucu:

```text
[ ] Başarılı
[ ] Başarısız
```

---

### 12.2 Normal Kullanıcı Admin Sayfasına Giremez

Test edilecek adresler:

```text
/admin/teams
/admin/leagues
/admin/seasons
/admin/matches/create
/admin/incidents/pending
```

Test adımları:

```text
1. Normal kullanıcıyla giriş yap.
2. Yukarıdaki admin adreslerini açmayı dene.
```

Beklenen sonuç:

```text
Erişim engellenmeli.
Admin menüleri navbar'da görünmemeli.
```

Kontrol sonucu:

```text
[ ] Başarılı
[ ] Başarısız
```

---

### 12.3 Admin Menüleri

Test adımları:

```text
1. Admin kullanıcıyla giriş yap.
2. Navbar'ı kontrol et.
```

Beklenen sonuç:

```text
Maç Ekle görünmeli.
Takım Yönetimi görünmeli.
Lig Yönetimi görünmeli.
Sezon Yönetimi görünmeli.
Onay Bekleyenler görünmeli.
```

Kontrol sonucu:

```text
[ ] Başarılı
[ ] Başarısız
```

---

## 13. Türkçe UI Kontrolü

Aşağıdaki İngilizce enum değerleri kullanıcı arayüzünde görünmemelidir:

```text
PendingApproval
Approved
Rejected
Penalty
RedCard
GoalDecision
NoDecision
PenaltyGiven
PenaltyNotGiven
GoalGiven
GoalCancelled
FoulGiven
OffsideGiven
OnFieldReview
PlayOn
NotChecked
CheckCompleted
Yes
No
Scheduled
Finished
Admin
Moderator
User
```

Görünürse kontrol edilecek dosya:

```text
ZinkFutbol.Web/Helpers/TurkishTextHelper.cs
```

Kontrol sonucu:

```text
[ ] Başarılı
[ ] Başarısız
```

---

## 14. Seed Kontrolü

Test adımları:

```text
1. Uygulamayı kapat.
2. Uygulamayı tekrar çalıştır.
3. /teams sayfasını aç.
4. /admin/teams sayfasını aç.
5. /admin/leagues sayfasını aç.
6. /admin/seasons sayfasını aç.
```

Beklenen sonuç:

```text
Takımlar tekrar tekrar çoğalmamalı.
Ligler tekrar tekrar çoğalmamalı.
Sezonlar tekrar tekrar çoğalmamalı.
Admin kullanıcı tekrar tekrar oluşmamalı.
Roller tekrar tekrar oluşmamalı.
```

Kontrol sonucu:

```text
[ ] Başarılı
[ ] Başarısız
```

---

## 15. Log Kontrolü

Test adımları:

```text
1. Uygulamayı çalıştır.
2. Birkaç sayfaya gir.
3. Bilinçli olarak hatalı bir endpoint aç.
4. Logs klasörünü kontrol et.
```

Örnek hatalı endpoint:

```text
/not-found-test
```

Beklenen sonuç:

```text
Logs klasöründe log dosyası oluşmalı.
Hatalar log dosyasına yazılmalı.
```

Örnek log dosyası:

```text
Logs/zinkfutbol-20260605.log
```

Kontrol sonucu:

```text
[ ] Başarılı
[ ] Başarısız
```

---

## 16. Final Genel Durum

Aşağıdaki listeyi test sonunda doldur:

```text
[ ] Auth - Register
[ ] Auth - Login
[ ] Auth - Logout
[ ] Profile - Favorite Team
[ ] Teams - List
[ ] Teams - Admin Create
[ ] Teams - Admin Edit
[ ] Leagues - Admin Create
[ ] Leagues - Admin Edit
[ ] Seasons - Admin Create
[ ] Seasons - Admin Edit
[ ] Matches - List
[ ] Matches - Admin Create
[ ] Matches - Detail
[ ] Incidents - Create
[ ] Incidents - My Incidents
[ ] Incidents - Media Upload
[ ] Incidents - Admin Approve
[ ] Incidents - Admin Reject
[ ] Votes - Vote
[ ] Votes - Change Vote
[ ] Comments - Create
[ ] Comments - Reply
[ ] Authorization - Anonymous Cannot Access Protected Pages
[ ] Authorization - Normal User Cannot Access Admin
[ ] Turkish UI
[ ] Seed Not Duplicating
[ ] Logs
```

---

## 17. Test Notları

Test sırasında bulunan hatalar bu alana yazılabilir:

```text
1.
2.
3.
4.
5.
```
