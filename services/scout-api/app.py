import os

import numpy as np
import pandas as pd
from flask import Flask, jsonify, request

app = Flask(__name__)

BASE_PATH = os.path.join(os.path.dirname(__file__), "model_data")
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
    if request.path == "/health":
        return None

    if API_KEY and request.headers.get("X-Api-Key") != API_KEY:
        return jsonify({"error": "unauthorized"}), 401

    return None


@app.get("/health")
def health():
    return jsonify({"status": "ok"})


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
