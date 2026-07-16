# Scout API

VARify'ın "Scout" sekmesine oyuncu benzerlik arama sonucu dönen hafif Flask servisi.

Kaynak proje: `football-player-position-prediction-and-recommendation-system` (ayrı repo). O projedeki
ResNet18+MLP modeli, `model_data/scout_embeddings_*.npy` dosyalarını üretmek için kullanılıyor; bu servis
o çıktıyı okuyup isim aramasına göre cosine similarity hesaplıyor.

Bilinçli olarak burada YOK:

- PyTorch / torchvision / timm / scikit-learn — arama akışı modeli hiç çalıştırmıyor, sadece önceden
  hesaplanmış embedding'ler üzerinde arama yapıyor. Bu servis sadece `numpy` + `pandas` kullanıyor.
- Fotoğraftan yeni oyuncu ekleme (`add_player`) özelliği — PyTorch gerektirdiği için Render free tier'da
  (512MB RAM) OOM riski taşıyor. Bu özellik orijinal projede (`scout_app/app.py`) yerel/manuel bir araç
  olarak kalmaya devam ediyor; yeni oyuncu eklenince üretilen `.npy`/`.csv` dosyaları buraya elle kopyalanabilir.

## Yerel çalıştırma

```
pip install -r requirements.txt
python app.py
```

`GET /api/search?query=Icardi&mode=merged` — `mode` ∈ `{merged, all}`.

`SCOUT_API_KEY` ortam değişkeni ayarlanırsa, `/health` dışındaki tüm isteklerde `X-Api-Key` header'ı
zorunlu olur.
