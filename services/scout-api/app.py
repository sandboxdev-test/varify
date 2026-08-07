import os
import sys

import numpy as np
import pandas as pd
from flask import Flask, jsonify, request

app = Flask(__name__)

# PyInstaller (used for the standalone desktop build) extracts bundled data
# files under sys._MEIPASS at runtime instead of next to this script.
_BASE_DIR = getattr(sys, "_MEIPASS", os.path.dirname(__file__))
BASE_PATH = os.path.join(_BASE_DIR, "model_data")
API_KEY = os.environ.get("SCOUT_API_KEY", "")
MODES = ("merged", "all")
MAX_RESULTS = 10
SELF_MATCH_THRESHOLD = 0.99999

_data = {}


def _load_mode(mode):
    embeddings = np.load(os.path.join(BASE_PATH, f"scout_embeddings_{mode}.npy"))
    norms = np.linalg.norm(embeddings, axis=1, keepdims=True)
    norms[norms == 0] = 1
    metadata = pd.read_csv(os.path.join(BASE_PATH, f"scout_metadata_{mode}.csv"))

    return {"embeddings": embeddings / norms, "metadata": metadata}


for _mode in MODES:
    _data[_mode] = _load_mode(_mode)


@app.before_request
def _check_api_key():
    if request.path in ("/health", "/"):
        return None

    if API_KEY and request.headers.get("X-Api-Key") != API_KEY:
        return jsonify({"error": "unauthorized"}), 401

    return None


@app.get("/health")
def health():
    return jsonify({"status": "ok"})


INDEX_HTML = """<!doctype html>
<html lang="tr">
<head>
<meta charset="utf-8" />
<meta name="viewport" content="width=device-width, initial-scale=1.0" />
<title>Scout - Oyuncu Benzerlik Arama</title>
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
  .wrap { max-width: 640px; margin: 0 auto; }
  .top-row { display: flex; align-items: flex-start; justify-content: space-between; gap: 12px; }
  h1 { font-size: 1.5rem; margin: 0 0 4px; color: #1D4ED8; }
  .sub { color: #475569; margin: 0 0 24px; font-size: 0.92rem; }
  .add-link {
    flex-shrink: 0;
    background: #FFFFFF;
    border: 1px solid #CBD5E1;
    color: #1D4ED8;
    border-radius: 10px;
    padding: 8px 14px;
    font-size: 0.85rem;
    font-weight: 600;
    text-decoration: none;
    white-space: nowrap;
  }
  .add-link:hover { background: #EFF6FF; }
  .card {
    background: #FFFFFF;
    border: 1px solid #CBD5E1;
    border-radius: 16px;
    padding: 20px;
    margin-bottom: 16px;
    box-shadow: 0 1px 3px rgba(15, 23, 42, 0.06);
  }
  form { display: grid; gap: 12px; grid-template-columns: 1fr 1fr; }
  .field { display: grid; gap: 6px; }
  .field.full { grid-column: 1 / -1; }
  label { font-size: 0.82rem; color: #475569; }
  select, input[type=text] {
    background: #F8FAFC;
    border: 1px solid #CBD5E1;
    color: #0F172A;
    border-radius: 10px;
    padding: 10px 12px;
    font-size: 0.95rem;
  }
  button {
    grid-column: 1 / -1;
    background: #2563EB;
    color: #fff;
    border: none;
    border-radius: 10px;
    padding: 12px;
    font-weight: 700;
    font-size: 0.95rem;
    cursor: pointer;
  }
  button:hover { background: #1D4ED8; }
  button:disabled { opacity: 0.6; cursor: default; }
  .row {
    display: flex;
    align-items: center;
    gap: 10px;
    padding: 10px 0;
    border-top: 1px solid #E2E8F0;
  }
  .row:first-of-type { border-top: none; }
  .rank { width: 22px; color: #94A3B8; font-size: 0.85rem; }
  .info { flex: 1; min-width: 0; }
  .name { display: block; font-weight: 600; color: #0F172A; }
  .pos { display: block; font-size: 0.8rem; color: #475569; }
  .bar { width: 100px; height: 8px; border-radius: 999px; background: #E2E8F0; overflow: hidden; }
  .bar > div { height: 100%; background: #2563EB; }
  .score { width: 48px; text-align: right; font-size: 0.85rem; color: #475569; }
  .hint { color: #475569; font-size: 0.85rem; margin: 0; }
  .error { color: #DC2626; }
</style>
</head>
<body>
<div class="wrap">
  <div class="top-row">
    <div>
      <h1>Scout</h1>
      <p class="sub">Bir oyuncu adı gir, oyun tarzı ve istatistiklerine göre en benzer oyuncuları bul. Bu sayfa tamamen bu bilgisayarda çalışıyor.</p>
    </div>
    <!--ADD_PLAYER_LINK-->
  </div>

  <div class="card">
    <form id="f">
      <div class="field">
        <label for="mode">Profil</label>
        <select id="mode" name="mode">
          <option value="merged" selected>Süper Profil (Genel)</option>
          <option value="all">Tüm Sezonlar (Detaylı)</option>
        </select>
      </div>
      <div class="field">
        <label for="playerName">Oyuncu adı</label>
        <input id="playerName" name="playerName" type="text" required />
      </div>
      <button id="submitBtn" type="submit">Analiz Et</button>
    </form>
  </div>

  <div id="result"></div>
</div>

<script>
  var form = document.getElementById('f');
  var btn = document.getElementById('submitBtn');
  var result = document.getElementById('result');

  form.addEventListener('submit', function (event) {
    event.preventDefault();

    var query = document.getElementById('playerName').value.trim();
    var mode = document.getElementById('mode').value;

    if (!query) {
      return;
    }

    btn.disabled = true;
    btn.textContent = 'Aranıyor...';
    result.innerHTML = '';

    fetch('/api/search?query=' + encodeURIComponent(query) + '&mode=' + encodeURIComponent(mode))
      .then(function (res) { return res.json(); })
      .then(function (data) {
        btn.disabled = false;
        btn.textContent = 'Analiz Et';

        if (!data.found) {
          result.innerHTML = '<div class="card error">"' + query + '" bulunamadı.</div>';
          return;
        }

        var html = '<div class="card"><strong>' + data.target.name + '</strong>'
          + '<div class="pos">' + data.target.position + '</div></div>';

        html += '<div class="card">';

        data.similarPlayers.forEach(function (p, i) {
          html += '<div class="row">'
            + '<span class="rank">' + (i + 1) + '.</span>'
            + '<span class="info"><span class="name">' + p.name + '</span><span class="pos">' + p.position + '</span></span>'
            + '<span class="bar"><div style="width:' + p.score + '%"></div></span>'
            + '<span class="score">%' + p.score + '</span>'
            + '</div>';
        });

        html += '</div>';
        result.innerHTML = html;
      })
      .catch(function () {
        btn.disabled = false;
        btn.textContent = 'Analiz Et';
        result.innerHTML = '<div class="card error">Arama sırasında bir hata oluştu.</div>';
      });
  });
</script>
</body>
</html>"""


@app.get("/")
def index():
    return INDEX_HTML


@app.get("/api/search")
def search():
    query = (request.args.get("query") or "").strip()
    mode = request.args.get("mode", "merged")

    if mode not in _data:
        return jsonify({"error": "invalid mode"}), 400

    if not query:
        return jsonify({"error": "query required"}), 400

    metadata = _data[mode]["metadata"]
    embeddings = _data[mode]["embeddings"]

    matches = metadata[metadata["scout_name"].str.contains(query, case=False, na=False)]

    if len(matches) == 0:
        return jsonify({"found": False})

    target_idx = matches.index[0]
    target_name = matches.iloc[0]["scout_name"]
    target_position = matches.iloc[0]["position_label"]

    target_vector = embeddings[target_idx]
    similarities = embeddings @ target_vector
    ranked_indexes = similarities.argsort()[::-1]

    similar_players = []

    for i in ranked_indexes:
        if similarities[i] > SELF_MATCH_THRESHOLD:
            continue

        name = metadata.iloc[i]["scout_name"]

        if mode == "merged" and name == target_name:
            continue

        score = round(max(0.0, float(similarities[i]) * 100), 1)

        similar_players.append(
            {
                "name": name,
                "position": metadata.iloc[i]["position_label"],
                "score": score,
            }
        )

        if len(similar_players) >= MAX_RESULTS:
            break

    return jsonify(
        {
            "found": True,
            "target": {"name": target_name, "position": target_position},
            "similarPlayers": similar_players,
        }
    )


if __name__ == "__main__":
    app.run(debug=False, port=int(os.environ.get("PORT", 9001)))
