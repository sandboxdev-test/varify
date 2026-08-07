# Scout API

VARify'ın "Scout" sekmesine oyuncu benzerlik arama sonucu dönen hafif Flask servisi.

Kaynak proje: `football-player-position-prediction-and-recommendation-system` (ayrı repo). O projedeki
ResNet18+MLP modeli, `model_data/scout_embeddings_*.npy` dosyalarını üretmek için kullanılıyor; bu servis
o çıktıyı okuyup isim aramasına göre cosine similarity hesaplıyor.

Render'da barınan `app.py` bilinçli olarak hafif tutuluyor:

- PyTorch / torchvision / timm / scikit-learn içermiyor — arama akışı modeli hiç çalıştırmıyor, sadece
  önceden hesaplanmış embedding'ler üzerinde arama yapıyor. `requirements.txt` sadece `flask` + `numpy`
  + `pandas` + `gunicorn` içeriyor, Render free tier'ın 512MB RAM'inde OOM riski yok.
- Fotoğraftan yeni oyuncu ekleme (`add_player`, ResNet18+MLP `EarlyFusionModel`) bu yüzden Render'a değil,
  sadece `desktop_app.py` üzerinden üretilen Windows masaüstü uygulamasına eklendi (aşağıya bak) — PyTorch
  orada sorun değil çünkü kullanıcının kendi bilgisayarında, tek seferlik bir işlem olarak çalışıyor.
  Kaynak: `football-player-position-prediction-and-recommendation-system` reposundaki `scout_app/app.py`
  (model mimarisi, scaler, mean-vector kalibrasyonu birebir oradan taşındı).

## Yerel çalıştırma (geliştirici)

```
pip install -r requirements.txt
python app.py
```

`GET /api/search?query=Icardi&mode=merged` — `mode` ∈ `{merged, all}`.

`SCOUT_API_KEY` ortam değişkeni ayarlanırsa, `/health` ve `/` dışındaki tüm isteklerde `X-Api-Key`
header'ı zorunlu olur.

## Windows masaüstü uygulaması (teknik olmayan kullanıcılar için)

`/scout/download`, `dist/VarifyScout.exe`'yi indirtiyor — PyInstaller ile `desktop_app.py`'den
üretilen, Python kurulumu gerektirmeyen tek dosyalık bir Windows uygulaması. Çift tıklanınca
`gunicorn` yerine Flask'ın kendi sunucusunu `127.0.0.1:8765`'te başlatıyor, model verisi (embedding'ler
+ `scout_model.pth` + `scout_scaler.pkl` + `scout_mean_vector.npy`) exe'nin içine gömülü olduğu için
internet bağlantısı gerekmiyor, ve varsayılan tarayıcıyı otomatik açıyor. `SCOUT_API_KEY` set edilmediği
için (yerel, tek kullanıcılık bağlam) `X-Api-Key` kontrolü devre dışı kalıyor.

Arama sayfasındaki "+ Yeni Oyuncu Ekle" linki `/add-player`'a gidiyor: isim/takım/mevki, bir ısı
haritası görseli ve 27 performans istatistiği alıp `EarlyFusionModel` (ResNet18 görsel dalı + MLP
istatistik dalı) ile bir embedding üretiyor, mean-vector'e göre kalibre edip mevcut arama havuzuna
ekliyor. **Bu ekleme sadece o bilgisayarda kalıcı** — exe'nin yanındaki `scout_local_data/` klasörüne
yazılıyor (exe'nin kendi içi salt-okunur, PyInstaller onefile her çalıştırmada geçici bir klasöre açılıyor).
4 kişiden biri bir oyuncu eklerse diğer 3 kişinin kopyasında görünmez; "resmi" veri setine kalıcı olarak
girmesi için o kişinin `scout_local_data/local_*.npy/csv` dosyalarını elle asıl `model_data/`'ya
birleştirip exe'yi yeniden derlemek gerekir.

### Profil linkinden otomatik doldurma

"Yeni Oyuncu Ekle" sayfasındaki "SofaScore profil linkinden getir" kutusu, `player_fetch.py`
(Playwright, bundled Chromium headless-shell ile) üzerinden o oyuncunun kariyer istatistik
tablosunu (en güncel sezon), takım adını ve ısı haritasını canlı çeker; 27 stat alanını ve ısı
haritasını otomatik doldurur. Bu, `data_scraping/sofascore_bot/sofascore_vericek.py`'nin TOPLU
(çok oyunculu, ligler arası) pipeline'ından farklı — tek oyunculu, anlık bir çağrı, ayrı ve
basitleştirilmiş bir DOM okuma stratejisi kullanıyor (bkz. `player_fetch.py`'nin başındaki not:
orijinal script'in "N. çocuk = stats container" varsayımı, SofaScore'un sonradan eklediği "Select
competition category" dropdown'ı yüzünden artık boş satır döndürüyordu; burada satırlar GÖRSEL
Y-konumuna göre eşleniyor, bu daha dayanıklı çıktı).

Herhangi bir alan çekilemezse (SofaScore engelleme, selector değişikliği, oyuncunun o istatistiği
hiç yoksa) o alan boş bırakılıyor, kullanıcı elle tamamlıyor — hiçbir adım sert bir hata fırlatmıyor.

Yeniden derlemek için (model verisi güncellendiğinde ya da `app.py`/`desktop_app.py`/`player_fetch.py`
değiştiğinde):

```
pip install -r requirements-desktop.txt pyinstaller
python -m playwright install chromium
```

Sonra `%LOCALAPPDATA%\ms-playwright\`'ta hangi `chromium_headless_shell-XXXX` klasörünün indiğine bak
(sürüm numarası playwright sürümüyle değişir) ve build komutuna onu ver:

```
pyinstaller --onefile --name VarifyScout ^
  --collect-all sklearn ^
  --collect-all playwright ^
  --add-data "model_data;model_data" ^
  --add-data "%LOCALAPPDATA%\ms-playwright\chromium_headless_shell-XXXX;ms-playwright\chromium_headless_shell-XXXX" ^
  --distpath dist --workpath build --specpath . ^
  desktop_app.py
```

Notlar:
- `--collect-all sklearn` şart — `scout_scaler.pkl`, joblib ile pickle'lanmış bir `sklearn.StandardScaler`,
  PyInstaller bunu statik analizde göremiyor, olmadan exe açılışta `ModuleNotFoundError: No module
  named 'sklearn'` ile çöküyor.
- `--collect-all playwright`, Playwright'ın kendi Node.js sürücüsünü (`playwright/driver/node.exe` +
  JS dosyaları, ~100MB) pakete dahil ediyor — Chromium'un KENDİSİ bu paketin içinde değil, o yüzden
  `--add-data` ile ayrıca eklemek gerekiyor.
- Tam `chromium-XXXX` yerine bilerek `chromium_headless_shell-XXXX` kullanılıyor — `headless=True`
  ile başlatılan tarayıcı sadece bunu arıyor, ~150MB daha küçük.
- `desktop_app.py`'nin en başında `PLAYWRIGHT_BROWSERS_PATH`'i `sys._MEIPASS/ms-playwright`'e
  ayarlayan kod var (sadece `sys.frozen` iken) — bu, `--add-data`'nın koyduğu klasör adıyla BİREBİR
  eşleşmeli (`chromium_headless_shell-XXXX` kısmı dahil), yoksa Playwright kullanıcının makinesinde
  hiç var olmayan bir sistem kurulumu arar.

`requirements-desktop.txt`, `requirements.txt`'in üzerine `torch`/`torchvision`/`timm`/`scikit-learn`/
`Pillow`/`joblib`/`playwright` ekliyor — bunlar sadece masaüstü build'i için, Render'daki `app.py`'yi
etkilemiyor.

### Üretilen exe'yi dağıtma (R2, GitHub'a DEĞİL)

`dist/VarifyScout.exe` ~470MB (bundled PyTorch + Chromium) — GitHub'ın normal push'larda uyguladığı
100MB'lık sert dosya limitini aşıyor, bu yüzden **git'e commit edilmiyor** (`.gitignore`'da
`services/scout-api/dist/`). Zaten medya depolamak için kullandığımız Cloudflare R2'ye elle
yükleniyor:

R2 dashboard'unun drag-and-drop yükleyicisi **300MB ile sınırlı** — `VarifyScout.exe` bunu aşıyor,
"Use the S3 Compatibility API" hatası verir. Bunun yerine `upload_to_r2.py` (boto3, S3-uyumlu API)
kullanılıyor (`pip install boto3` gerekir, `requirements*.txt`'e dahil değil — sadece bu tek seferlik
admin script'i için):

1. `venv\Scripts\python.exe upload_to_r2.py` — `services/scout-api` klasöründe çalıştır.
2. İstendiğinde Render'daki `varify-web` servisinin Environment sekmesinden `R2__AccountId` /
   `R2__AccessKeyId` / `R2__SecretAccessKey` değerlerini gir (script bunları hiçbir yere yazmaz/kaydetmez,
   sadece o an R2'ye bağlanmak için kullanır).
3. Yükleme bitince R2 dashboard'unda `varify-media` bucket'ında `VarifyScout.exe`'ye tıklayıp public
   URL'sini (Object URL) kopyala.
4. Render'da `varify-web` servisinin `Scout__DesktopAppUrl` ortam değişkenini bu URL'ye ayarla.

`ScoutController.Download()` bu URL varsa doğrudan oraya 302 yönlendirme yapıyor (Render'ın kendi
bant genişliği kotasına hiç dokunmuyor — R2 egress'i zaten $0). `Scout__DesktopAppUrl` set edilmemişse
(yerel geliştirme gibi) `services/scout-api/dist/VarifyScout.exe`'yi diskten arayıp direkt servis
ediyor — o yüzden yerelde test ederken R2'ye yüklemene gerek yok, sadece `dist/` klasöründe dursun
yeterli.

**Model verisini güncelledikçe** (`scout_model.pth`, embedding'ler) exe'yi yeniden derleyip R2'deki
dosyanın üzerine tekrar yüklemen ve (URL değişmediyse) `Scout__DesktopAppUrl`'a dokunmana gerek yok.
