import base64
import os
import sys
import tempfile
import threading
import time
import uuid
import webbrowser

# PyInstaller bundles the Chromium headless-shell build under sys._MEIPASS/ms-playwright
# (see --add-data in the build command). Playwright must be told about this BEFORE
# player_fetch (which imports playwright.sync_api) is imported, otherwise it falls back
# to looking for a system-installed browser that won't exist on the end user's machine.
if getattr(sys, "frozen", False):
    os.environ["PLAYWRIGHT_BROWSERS_PATH"] = os.path.join(sys._MEIPASS, "ms-playwright")

import joblib
import numpy as np
import pandas as pd
import sklearn  # noqa: F401 - joblib unpickles a sklearn StandardScaler; keeps PyInstaller's analyzer honest
import torch
import torch.nn as nn
import timm
from flask import redirect, request, session, url_for
from PIL import Image
from torchvision import transforms

import app as app_module
import player_fetch
from app import app

PORT = 8765
DEVICE = "cpu"

app.secret_key = os.urandom(24)

STAT_FIELDS = [
    ("stat_1", "Maç Sayısı (MP)"),
    ("stat_2", "Dakika (MIN)"),
    ("stat_3", "Gol (GLS)"),
    ("stat_4", "Asist (AST)"),
    ("stat_5", "Asist Oranı (ASR)"),
    ("stat_6", "Toplam Şut (TOS)"),
    ("stat_7", "İsabetli Şut (SOT)"),
    ("stat_8", "Kaçan Büyük Şans (BCM)"),
    ("stat_9", "Kilit Pas (KEYP)"),
    ("stat_10", "Yaratılan Şans (BCC)"),
    ("stat_11", "Başarılı Dripling (SDR)"),
    ("stat_12", "İsabetli Pas (APS)"),
    ("stat_13", "Pas Başarı % (APS%)"),
    ("stat_14", "Uzun Top (ALB)"),
    ("stat_15", "Uzun Top % (LBA%)"),
    ("stat_16", "Orta Açma (ACR)"),
    ("stat_17", "Orta % (CA%)"),
    ("stat_18", "Uzaklaştırma (CLS)"),
    ("stat_19", "Sarı Kart (YC)"),
    ("stat_20", "Kırmızı Kart (RC)"),
    ("stat_21", "Gole Sebep Hata (ELTG)"),
    ("stat_22", "Çalım Yeme (DRP)"),
    ("stat_23", "Top Kapma (TACK)"),
    ("stat_24", "Pas Arası (INT)"),
    ("stat_25", "Bloklanan Şut (BLS)"),
    ("stat_26", "Kazanılan Hava Topu (ADW)"),
    ("stat_27", "Genel Etki Puanı (GI)"),
]


class EarlyFusionModel(nn.Module):
    def __init__(self, num_classes=9):
        super().__init__()
        self.img_net = timm.create_model("resnet18", pretrained=False, num_classes=0)
        self.tab_net = nn.Sequential(
            nn.Linear(27, 128), nn.BatchNorm1d(128), nn.ReLU(), nn.Dropout(0.2),
            nn.Linear(128, 256), nn.BatchNorm1d(256), nn.ReLU(),
        )
        self.head = nn.Sequential(
            nn.Linear(512 + 256, 256), nn.ReLU(), nn.Dropout(0.3),
            nn.Linear(256, num_classes),
        )

    def forward_features(self, i, t):
        f_i = torch.nn.functional.normalize(self.img_net(i), p=2, dim=1)
        f_t = torch.nn.functional.normalize(self.tab_net(t), p=2, dim=1)
        return torch.cat((f_i, f_t), dim=1)


_transform = transforms.Compose(
    [
        transforms.Resize((224, 224)),
        transforms.ToTensor(),
        transforms.Normalize(mean=[0.485, 0.456, 0.406], std=[0.229, 0.224, 0.225]),
    ]
)

_scaler = joblib.load(os.path.join(app_module.BASE_PATH, "scout_scaler.pkl"))

_mean_vector_path = os.path.join(app_module.BASE_PATH, "scout_mean_vector.npy")
_mean_vector = (
    np.load(_mean_vector_path) if os.path.exists(_mean_vector_path) else np.zeros((768,))
)

_model = EarlyFusionModel()
_model.load_state_dict(
    torch.load(os.path.join(app_module.BASE_PATH, "scout_model.pth"), map_location=DEVICE),
    strict=False,
)
_model.to(DEVICE)
_model.eval()


def _local_data_dir():
    if getattr(sys, "frozen", False):
        base = os.path.dirname(sys.executable)
    else:
        base = os.path.dirname(__file__)

    path = os.path.join(base, "scout_local_data")
    os.makedirs(path, exist_ok=True)
    return path


def _load_local_additions():
    local_dir = _local_data_dir()

    for mode in app_module.MODES:
        emb_path = os.path.join(local_dir, f"local_embeddings_{mode}.npy")
        meta_path = os.path.join(local_dir, f"local_metadata_{mode}.csv")

        if not (os.path.exists(emb_path) and os.path.exists(meta_path)):
            continue

        extra_emb = np.load(emb_path)
        extra_meta = pd.read_csv(meta_path)

        app_module._data[mode]["embeddings"] = np.vstack(
            [app_module._data[mode]["embeddings"], extra_emb]
        )
        app_module._data[mode]["metadata"] = pd.concat(
            [app_module._data[mode]["metadata"], extra_meta], ignore_index=True
        )


def _append_local_addition(mode, vector_row):
    local_dir = _local_data_dir()
    emb_path = os.path.join(local_dir, f"local_embeddings_{mode}.npy")

    if os.path.exists(emb_path):
        combined = np.vstack([np.load(emb_path), vector_row])
    else:
        combined = vector_row

    np.save(emb_path, combined)


def _append_local_metadata(mode, name, position):
    local_dir = _local_data_dir()
    meta_path = os.path.join(local_dir, f"local_metadata_{mode}.csv")
    new_row = pd.DataFrame({"scout_name": [name], "position_label": [position]})

    if os.path.exists(meta_path):
        combined = pd.concat([pd.read_csv(meta_path), new_row], ignore_index=True)
    else:
        combined = new_row

    combined.to_csv(meta_path, index=False)


def _stat_fields_html(prefill=None):
    prefill = prefill or {}
    inputs = []

    for field_name, label in STAT_FIELDS:
        value = prefill.get(field_name, "")
        value_attr = f' value="{value}"' if value != "" else ""
        inputs.append(
            f'<input type="number" step="0.01" name="{field_name}" placeholder="{label}"{value_attr} required />'
        )

    return "\n        ".join(inputs)


ADD_PLAYER_HTML = (
    """<!doctype html>
<html lang="tr">
<head>
<meta charset="utf-8" />
<meta name="viewport" content="width=device-width, initial-scale=1.0" />
<title>Yeni Oyuncu Ekle - Scout</title>
<style>
  :root { color-scheme: light; }
  * { box-sizing: border-box; }
  body {
    margin: 0;
    font-family: -apple-system, Segoe UI, Roboto, Helvetica, Arial, sans-serif;
    background: #F8FAFC;
    color: #0F172A;
    min-height: 100vh;
    padding: 32px 16px;
  }
  .wrap { max-width: 720px; margin: 0 auto; }
  h1 { font-size: 1.5rem; margin: 0 0 4px; color: #1D4ED8; }
  .sub { color: #475569; margin: 0 0 20px; font-size: 0.92rem; }
  .back { display: inline-block; margin-bottom: 16px; color: #1D4ED8; font-size: 0.85rem; text-decoration: none; }
  .card {
    background: #FFFFFF;
    border: 1px solid #CBD5E1;
    border-radius: 16px;
    padding: 20px;
    margin-bottom: 16px;
    box-shadow: 0 1px 3px rgba(15, 23, 42, 0.06);
  }
  .section-title { font-weight: 700; margin: 0 0 12px; color: #0F172A; }
  .id-grid { display: grid; grid-template-columns: repeat(3, 1fr); gap: 10px; margin-bottom: 8px; }
  .stats-grid { display: grid; grid-template-columns: repeat(3, 1fr); gap: 10px; }
  input[type=text], input[type=number], input[type=file] {
    background: #F8FAFC;
    border: 1px solid #CBD5E1;
    color: #0F172A;
    border-radius: 10px;
    padding: 10px 12px;
    font-size: 0.9rem;
    width: 100%;
  }
  button {
    background: #2563EB;
    color: #fff;
    border: none;
    border-radius: 10px;
    padding: 12px 20px;
    font-weight: 700;
    font-size: 0.95rem;
    cursor: pointer;
    margin-top: 8px;
  }
  button:hover { background: #1D4ED8; }
  .msg {
    padding: 12px 14px;
    border-radius: 10px;
    margin-bottom: 16px;
    font-size: 0.9rem;
  }
  .msg.success { background: #DCFCE7; color: #166534; }
  .msg.error { background: #FEE2E2; color: #991B1B; }
  .msg.info { background: #DBEAFE; color: #1E3A8A; }
  .fetch-row { display: flex; gap: 10px; }
  .fetch-row input { flex: 1; }
  .fetch-row button { margin-top: 0; white-space: nowrap; }
  .heatmap-preview { max-width: 220px; border-radius: 10px; border: 1px solid #CBD5E1; display: block; margin-top: 10px; }
  .file-optional-hint { color: #475569; font-size: 0.82rem; margin-top: 6px; }
</style>
</head>
<body>
<div class="wrap">
  <a class="back" href="/">&larr; Aramaya dön</a>
  <h1>Yeni Oyuncu Ekle</h1>
  <p class="sub">Veritabanında olmayan bir oyuncuyu ısı haritası görseli ve maç istatistikleriyle sisteme ekle. Bu ekleme sadece bu bilgisayarda saklanır.</p>

  <div class="card">
    <div class="section-title">SofaScore profil linkinden getir (opsiyonel)</div>
    <form method="POST" action="/add-player/fetch" class="fetch-row">
      <input type="text" name="profile_url" placeholder="https://www.sofascore.com/player/..." />
      <button type="submit">Getir</button>
    </form>
    <p class="file-optional-hint">Bulabildiği istatistikleri ve ısı haritasını otomatik doldurur. Çekemediği alanları elle tamamlaman gerekir.</p>
  </div>

  __MESSAGE__

  <form method="POST" enctype="multipart/form-data">
    <div class="card">
      <div class="section-title">Kimlik Bilgileri</div>
      <div class="id-grid">
        <input type="text" name="name" placeholder="Oyuncu Adı" value="__NAME__" required />
        <input type="text" name="team" placeholder="Takım/Lig" value="__TEAM__" required />
        <input type="text" name="position" placeholder="Mevki" required />
      </div>
    </div>

    <div class="card">
      <div class="section-title">Isı Haritası</div>
      __HEATMAP_PREVIEW__
      <input type="file" name="heatmap" accept="image/*" __HEATMAP_REQUIRED__ />
      __HEATMAP_HIDDEN__
    </div>

    <div class="card">
      <div class="section-title">Performans Verileri (Maç Başına / 90dk)</div>
      <div class="stats-grid">
        __STAT_FIELDS__
      </div>
    </div>

    <button type="submit">Kaydet ve Sisteme Ekle</button>
  </form>
</div>
</body>
</html>"""
)


def _render_add_player_page(message="", prefill_stats=None, name="", team="", heatmap_temp_path=None):
    html = ADD_PLAYER_HTML.replace("__STAT_FIELDS__", _stat_fields_html(prefill_stats))
    html = html.replace("__MESSAGE__", message)
    html = html.replace("__NAME__", name)
    html = html.replace("__TEAM__", team)

    if heatmap_temp_path and os.path.exists(heatmap_temp_path):
        with open(heatmap_temp_path, "rb") as f:
            data_uri = "data:image/png;base64," + base64.b64encode(f.read()).decode("ascii")

        html = html.replace(
            "__HEATMAP_PREVIEW__",
            f'<img class="heatmap-preview" src="{data_uri}" alt="Otomatik çekilen ısı haritası" />',
        )
        html = html.replace("__HEATMAP_REQUIRED__", "")
        html = html.replace(
            "__HEATMAP_HIDDEN__",
            f'<input type="hidden" name="prefetched_heatmap_path" value="{heatmap_temp_path}" />',
        )
    else:
        html = html.replace("__HEATMAP_PREVIEW__", "")
        html = html.replace("__HEATMAP_REQUIRED__", "required")
        html = html.replace("__HEATMAP_HIDDEN__", "")

    return html


@app.get("/add-player")
def add_player_form():
    prefill = session.pop("prefill", None)

    if not prefill:
        return _render_add_player_page()

    error_count = len(prefill.get("errors", []))
    filled_count = sum(1 for v in prefill.get("stats", {}).values() if v)

    if error_count:
        error_list = "".join(f"<li>{e}</li>" for e in prefill["errors"])
        message = (
            f'<div class="msg info">{filled_count}/27 istatistik otomatik dolduruldu. '
            f"Bazı veriler çekilemedi, ilgili alanları elle tamamla:<ul>{error_list}</ul></div>"
        )
    else:
        message = f'<div class="msg success">{filled_count}/27 istatistik ve ısı haritası otomatik dolduruldu.</div>'

    return _render_add_player_page(
        message=message,
        prefill_stats=prefill.get("stats"),
        name="",
        team=prefill.get("team_name") or "",
        heatmap_temp_path=prefill.get("heatmap_temp_path"),
    )


@app.post("/add-player/fetch")
def add_player_fetch():
    profile_url = (request.form.get("profile_url") or "").strip()

    if not profile_url:
        session["prefill"] = {"stats": {}, "errors": ["Profil linki boş bırakılamaz."]}
        return redirect(url_for("add_player_form"))

    result = player_fetch.fetch_player(profile_url)
    stat_fields = player_fetch.stats_to_form_fields(result["stats"])

    heatmap_temp_path = None
    if result.get("heatmap_bytes"):
        heatmap_temp_path = os.path.join(tempfile.gettempdir(), f"scout_heatmap_{uuid.uuid4().hex}.png")
        with open(heatmap_temp_path, "wb") as f:
            f.write(result["heatmap_bytes"])

    session["prefill"] = {
        "stats": stat_fields,
        "team_name": result.get("team_name"),
        "heatmap_temp_path": heatmap_temp_path,
        "errors": result.get("errors", []),
    }
    return redirect(url_for("add_player_form"))


@app.post("/add-player")
def add_player_submit():
    try:
        name = request.form["name"]
        team = request.form["team"]
        position = request.form["position"]
        full_name = f"{name} ({team})"

        stats_list = [float(request.form.get(f"stat_{i}")) for i in range(1, 28)]
        stats_vector = np.array([stats_list])
        stats_scaled = _scaler.transform(stats_vector)
        stats_tensor = torch.FloatTensor(stats_scaled).to(DEVICE)

        prefetched_path = request.form.get("prefetched_heatmap_path")
        uploaded_file = request.files.get("heatmap")

        if uploaded_file and uploaded_file.filename:
            img = Image.open(uploaded_file).convert("RGB")
        elif prefetched_path and os.path.exists(prefetched_path):
            img = Image.open(prefetched_path).convert("RGB")
        else:
            raise ValueError("Isı haritası görseli eksik.")

        img_tensor = _transform(img).unsqueeze(0).to(DEVICE)

        with torch.no_grad():
            raw_dna = _model.forward_features(img_tensor, stats_tensor).cpu().numpy().flatten()

        calibrated_dna = raw_dna - _mean_vector
        norm = np.linalg.norm(calibrated_dna)

        if norm > 0:
            calibrated_dna = calibrated_dna / norm

        final_vector = calibrated_dna.reshape(1, -1)

        for mode in app_module.MODES:
            app_module._data[mode]["embeddings"] = np.vstack(
                [app_module._data[mode]["embeddings"], final_vector]
            )

            new_row = pd.DataFrame({"scout_name": [full_name], "position_label": [position]})
            app_module._data[mode]["metadata"] = pd.concat(
                [app_module._data[mode]["metadata"], new_row], ignore_index=True
            )

            _append_local_addition(mode, final_vector)
            _append_local_metadata(mode, full_name, position)

        if prefetched_path and os.path.exists(prefetched_path):
            try:
                os.remove(prefetched_path)
            except OSError:
                pass

        return _render_add_player_page(
            message=f'<div class="msg success">{full_name} sisteme başarıyla eklendi.</div>'
        )
    except Exception as ex:
        return _render_add_player_page(message=f'<div class="msg error">Hata: {ex}</div>')


def _open_browser():
    time.sleep(1.2)
    webbrowser.open(f"http://127.0.0.1:{PORT}/")


if __name__ == "__main__":
    _load_local_additions()

    app_module.INDEX_HTML = app_module.INDEX_HTML.replace(
        "<!--ADD_PLAYER_LINK-->", '<a href="/add-player" class="add-link">+ Yeni Oyuncu Ekle</a>'
    )

    threading.Thread(target=_open_browser, daemon=True).start()
    app.run(host="127.0.0.1", port=PORT, debug=False)
