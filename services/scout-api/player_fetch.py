"""
Tek bir SofaScore oyuncu profil linkinden istatistik + ısı haritası + takım adı
çeker (data_scraping/sofascore_bot/sofascore_vericek.py'nin toplu/çok-oyunculu
pipeline'ının aksine, tek seferlik canlı bir çağrı için). En son (en güncel)
sezonu kullanır.

DOM okuma stratejisi ORİJİNAL script'in "yapısal düzen" varsayımından (N. çocuk
= stats container) farklı: satırları GÖRSEL Y-konumuna göre eşliyor (bkz.
EXTRACT_STATS_JS). Bu, "Select competition category" gibi SofaScore'un sonradan
eklediği yeni UI parçalarının şablonu bozmasına karşı daha dayanıklı çıktı —
canlı test sırasında orijinal "N. çocuk" yaklaşımı artık boş satır döndürüyordu.

Herhangi bir adım başarısız olursa (engellenme, selector bulunamadı, timeout)
exception'ı yutar ve o alanı None/eksik bırakır — çağıran taraf (desktop_app.py)
eksik alanları kullanıcıya elle doldurtur.
"""
import re

from playwright.sync_api import sync_playwright

GOTO_TIMEOUT = 20000

BLOCK_MARKERS = [
    "attention required", "just a moment", "access denied",
    "are you human", "cf-error-details", "captcha", "verify you are human",
    "unusual traffic", "rate limit",
]

USER_AGENT = ("Mozilla/5.0 (Windows NT 10.0; Win64; x64) AppleWebKit/537.36 "
              "(KHTML, like Gecko) Chrome/124.0.0.0 Safari/537.36")

STEALTH_INIT_SCRIPT = """
Object.defineProperty(navigator, 'webdriver', { get: () => undefined });
"""

TAB_HEADERS = {
    "General": ["MP", "MIN", "GLS", "AST", "ASR"],
    "Shooting": ["MP", "GLS", "TOS", "SOT", "BCM"],
    "Team play": ["MP", "AST", "KEYP", "BCC", "SDR"],
    "Passing": ["MP", "APS", "APS%", "ALB", "LBA%", "ACR", "CA%"],
    "Defending": ["MP", "CLS", "YC", "RC", "ELTG", "DRP", "TACK", "INT", "BLS", "ADW"],
    "Additional": ["MP", "GLS", "xG", "AST", "xA", "GI", "xGI"],
}
STATS_TABS = ["General", "Shooting", "Team play", "Passing", "Defending", "Additional"]
TAB_SELECTORS = {
    "General": "tab-summaryGroup",
    "Shooting": "tab-shootingGroup",
    "Team play": "tab-teamPlayGroup",
    "Passing": "tab-passingGroup",
    "Defending": "tab-defendingGroup",
    "Additional": "tab-additionalGroup",
}

# stat_1..stat_27 sırası - bulk_add_players.py / app.py'deki STATS_COLUMNS ile birebir aynı.
STAT_ORDER = [
    "General_MP", "General_MIN", "General_GLS", "General_AST", "General_ASR",
    "Shooting_TOS", "Shooting_SOT", "Shooting_BCM",
    "Team play_KEYP", "Team play_BCC", "Team play_SDR",
    "Passing_APS", "Passing_APS%", "Passing_ALB", "Passing_LBA%", "Passing_ACR", "Passing_CA%",
    "Defending_CLS", "Defending_YC", "Defending_RC", "Defending_ELTG", "Defending_DRP",
    "Defending_TACK", "Defending_INT", "Defending_BLS", "Defending_ADW",
    "Additional_GI",
]

EXTRACT_STATS_JS = """
(expectedCount) => {
    const root = document.querySelector('#tabpanel-career');
    if (!root) return null;
    const rx = /^\\d{2}\\/\\d{2}$/;

    const seasonSpans = Array.from(root.querySelectorAll('span')).filter(s => rx.test((s.textContent||'').trim()));
    if (!seasonSpans.length) return null;

    function findRowEl(span) {
        let el = span;
        for (let i = 0; i < 6 && el; i++) {
            if (el.getAttribute && el.getAttribute('style') && /height:\\s*\\d+px/.test(el.getAttribute('style'))) return el;
            el = el.parentElement;
        }
        return span.parentElement;
    }
    const seasonRows = seasonSpans.map(s => ({ season: s.textContent.trim(), el: findRowEl(s) }));

    const valueCells = Array.from(root.querySelectorAll('bdi, [role="meter"]'))
        .filter(el => !el.closest('[class*="dropdown"]'));

    function cellValue(el) {
        if (el.matches('[role="meter"]')) return (el.getAttribute('aria-valuenow') || el.textContent || '').trim();
        return (el.textContent || '').trim();
    }
    function yCenter(el) {
        const r = el.getBoundingClientRect();
        return r.top + r.height / 2;
    }

    const result = [];
    for (const {season, el} of seasonRows) {
        const rowRect = el.getBoundingClientRect();
        const cellsInRow = valueCells
            .filter(c => {
                const cy = yCenter(c);
                return cy >= rowRect.top - 2 && cy <= rowRect.bottom + 2;
            })
            .sort((a, b) => a.getBoundingClientRect().left - b.getBoundingClientRect().left)
            .map(cellValue);
        result.push({ season, values: cellsInRow });
    }
    return result;
}
"""

EXTRACT_TEAM_LEAGUE_JS = """
() => {
    const root = document.querySelector('#tabpanel-career');
    if (!root) return null;
    const rx = /^\\d{2}\\/\\d{2}$/;
    const seasonSpan = Array.from(root.querySelectorAll('span')).find(s => rx.test((s.textContent||'').trim()));
    if (!seasonSpan) return null;

    let rowEl = seasonSpan;
    for (let i = 0; i < 6 && rowEl; i++) {
        if (rowEl.getAttribute && rowEl.getAttribute('style') && /height:\\s*\\d+px/.test(rowEl.getAttribute('style'))) break;
        rowEl = rowEl.parentElement;
    }
    if (!rowEl) return null;

    const teamImg = rowEl.querySelector('img[alt]');
    const leagueSpan = Array.from(rowEl.querySelectorAll('span')).find(s => {
        const t = (s.textContent || '').trim();
        return t && t !== seasonSpan.textContent.trim() && !rx.test(t);
    });

    return {
        team: teamImg ? teamImg.getAttribute('alt') : null,
        league: leagueSpan ? leagueSpan.textContent.trim() : null,
    };
}
"""


def _is_blocked(page):
    try:
        title = (page.title()) or ""
        body_text = page.evaluate("document.body ? document.body.innerText.slice(0, 2000) : ''")
        haystack = f"{title} {body_text}".lower()
        return any(marker in haystack for marker in BLOCK_MARKERS)
    except Exception:
        return False


def _safe_goto(page, url):
    for attempt in range(1, 3):
        try:
            response = page.goto(url, wait_until="load", timeout=GOTO_TIMEOUT)
            status = response.status if response else None
            if status in (403, 429) or _is_blocked(page):
                page.wait_for_timeout(3000 * attempt)
                continue
            return True
        except Exception:
            page.wait_for_timeout(2000 * attempt)
    return False


def _pad_or_trim(values, expected_count):
    values = [None if v in (None, "", "-") else v for v in values]

    if len(values) > expected_count:
        return values[-expected_count:]

    if len(values) < expected_count:
        return values + [None] * (expected_count - len(values))

    return values


def fetch_player(profile_url: str) -> dict:
    """Best-effort: her adımı ayrı ayrı dener, biri patlarsa diğerlerine devam eder."""
    result = {
        "stats": {},
        "team_name": None,
        "league_name": None,
        "heatmap_bytes": None,
        "errors": [],
    }

    try:
        with sync_playwright() as p:
            browser = p.chromium.launch(headless=True)
            page = browser.new_page(
                user_agent=USER_AGENT,
                viewport={"width": 1400, "height": 1000},
            )
            page.add_init_script(STEALTH_INIT_SCRIPT)

            if not _safe_goto(page, profile_url):
                result["errors"].append("Sayfa açılamadı ya da erişim engellendi.")
                browser.close()
                return result

            page.wait_for_timeout(1500)
            for _ in range(10):
                page.mouse.wheel(0, 1500)
                page.wait_for_timeout(250)
            page.wait_for_timeout(500)

            try:
                page.get_by_test_id("tab-career").click(timeout=5000)
                page.wait_for_timeout(1000)
            except Exception:
                result["errors"].append("Kariyer istatistikleri sekmesi bulunamadı.")
                browser.close()
                return result

            for tab_name in STATS_TABS:
                try:
                    page.get_by_test_id(TAB_SELECTORS[tab_name]).click(timeout=5000)
                    page.wait_for_timeout(800)
                    page.wait_for_selector("#tabpanel-career span", state="visible", timeout=5000)

                    expected = len(TAB_HEADERS[tab_name])
                    rows = page.evaluate(EXTRACT_STATS_JS, expected)

                    if not rows:
                        result["errors"].append(f"'{tab_name}' verisi okunamadı.")
                        continue

                    latest = rows[0]
                    values = _pad_or_trim(latest["values"], expected)

                    for header, value in zip(TAB_HEADERS[tab_name], values):
                        result["stats"][f"{tab_name}_{header}"] = value

                    if tab_name == "General":
                        try:
                            info = page.evaluate(EXTRACT_TEAM_LEAGUE_JS)
                            if info:
                                result["team_name"] = info.get("team")
                                result["league_name"] = info.get("league")
                        except Exception:
                            pass
                except Exception:
                    result["errors"].append(f"'{tab_name}' sekmesi işlenemedi.")

            try:
                page.get_by_role("tab", name="Season").click(timeout=5000)
                page.wait_for_timeout(1200)

                tournaments = page.get_by_role("combobox", name="tournaments")
                tournaments.first.click(timeout=5000)
                page.wait_for_timeout(800)

                options = page.evaluate(
                    "Array.from(document.querySelectorAll('[role=option]')).map(e => e.textContent.trim())"
                )

                if options:
                    chosen = result["league_name"] if result["league_name"] in options else options[0]
                    page.get_by_role("option", name=chosen, exact=True).click(timeout=5000)
                    page.wait_for_timeout(1500)

                seasons_combo = page.get_by_role("combobox", name="seasons")
                seasons_combo.first.click(timeout=5000)
                page.wait_for_timeout(800)

                s_options = page.evaluate(
                    "Array.from(document.querySelectorAll('[role=option]')).map(e => e.textContent.trim())"
                )

                if s_options:
                    page.get_by_role("option", name=s_options[0], exact=True).click(timeout=5000)
                    page.wait_for_timeout(1500)

                container = page.locator("#player-page-heatmap")
                container.wait_for(state="attached", timeout=5000)
                container.evaluate("el => el.scrollIntoView({block: 'center', inline: 'center'})")
                container.wait_for(state="visible", timeout=5000)
                page.wait_for_timeout(1200)

                canvas = container.locator("canvas").first
                canvas.wait_for(state="visible", timeout=5000)
                result["heatmap_bytes"] = canvas.screenshot()
            except Exception:
                result["errors"].append("Isı haritası çekilemedi, elle bir görsel yükleyebilirsin.")

            browser.close()
    except Exception as ex:
        result["errors"].append(f"Beklenmeyen hata: {ex}")

    return result


def stats_to_form_fields(stats: dict) -> dict:
    """{"General_MP": "20", ...} -> {"stat_1": "20", ...} (STAT_ORDER sırasıyla)."""
    fields = {}

    for i, key in enumerate(STAT_ORDER, start=1):
        value = stats.get(key)
        fields[f"stat_{i}"] = value if value is not None else ""

    return fields
