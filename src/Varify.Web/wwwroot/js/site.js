// Please see documentation at https://learn.microsoft.com/aspnet/core/client-side/bundling-and-minification
// for details on configuring this project to bundle and minify static web assets.

// Write your JavaScript code.

(function () {
    var THEME_STORAGE_KEY = 'zf-theme';
    var toggleButton = document.getElementById('zf-theme-toggle');

    if (!toggleButton) {
        return;
    }

    var icon = toggleButton.querySelector('.zf-theme-toggle-icon');

    function getCurrentTheme() {
        return document.documentElement.getAttribute('data-theme') === 'light' ? 'light' : 'dark';
    }

    function applyIcon(theme) {
        if (icon) {
            icon.textContent = theme === 'light' ? '☀️' : '🌙';
        }
    }

    applyIcon(getCurrentTheme());

    toggleButton.addEventListener('click', function () {
        var nextTheme = getCurrentTheme() === 'light' ? 'dark' : 'light';

        document.documentElement.setAttribute('data-theme', nextTheme);
        localStorage.setItem(THEME_STORAGE_KEY, nextTheme);
        applyIcon(nextTheme);
    });
})();

(function () {
    var hexPattern = /^#[0-9A-Fa-f]{6}$/;

    document.querySelectorAll('.zf-color-field').forEach(function (field) {
        var colorInput = field.querySelector('input[type="color"]');
        var textInput = field.querySelector('input[type="text"]');

        if (!colorInput || !textInput) {
            return;
        }

        colorInput.addEventListener('input', function () {
            textInput.value = colorInput.value.toUpperCase();
        });

        textInput.addEventListener('input', function () {
            if (hexPattern.test(textInput.value)) {
                colorInput.value = textInput.value;
            }
        });
    });
})();

(function () {
    document.addEventListener('click', function (event) {
        var card = event.target.closest('.zf-card-clickable');

        if (!card) {
            return;
        }

        if (event.target.closest('a, button, input, select, textarea, label')) {
            return;
        }

        var href = card.dataset.href;

        if (href) {
            window.location.href = href;
        }
    });
})();

(function () {
    document.querySelectorAll('[data-vote-pct]').forEach(function (el) {
        var pct = parseFloat(el.dataset.votePct);

        if (!isNaN(pct)) {
            el.style.width = pct + '%';
        }
    });

    document.querySelectorAll('[data-team-color]').forEach(function (el) {
        var color = el.dataset.teamColor;

        if (color) {
            el.style.borderColor = color;
            el.style.color = color;
        }
    });

    document.querySelectorAll('[data-team-color-bg]').forEach(function (el) {
        var color = el.dataset.teamColorBg;

        if (color) {
            el.style.background = color;
        }
    });
})();
