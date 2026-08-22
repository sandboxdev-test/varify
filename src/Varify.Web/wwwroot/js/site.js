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
    if ('serviceWorker' in navigator) {
        window.addEventListener('load', function () {
            navigator.serviceWorker.register('/service-worker.js').catch(function () {
                // Service worker kaydı başarısız olsa bile site normal şekilde çalışmaya devam eder.
            });
        });
    }
})();

(function () {
    var installButton = document.getElementById('zf-install-app');

    if (!installButton) {
        return;
    }

    var deferredPrompt = null;

    window.addEventListener('beforeinstallprompt', function (event) {
        event.preventDefault();
        deferredPrompt = event;
        installButton.hidden = false;
    });

    installButton.addEventListener('click', function () {
        if (!deferredPrompt) {
            return;
        }

        installButton.hidden = true;
        deferredPrompt.prompt();
        deferredPrompt = null;
    });

    window.addEventListener('appinstalled', function () {
        installButton.hidden = true;
        deferredPrompt = null;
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

    document.querySelectorAll('[data-scout-pct]').forEach(function (el) {
        var pct = parseFloat(el.dataset.scoutPct);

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

(function () {
    function closeDropdown(dropdown) {
        dropdown.classList.remove('zf-nav-dropdown-open');

        var toggle = dropdown.querySelector('.zf-nav-dropdown-toggle');

        if (toggle) {
            toggle.setAttribute('aria-expanded', 'false');
        }
    }

    document.querySelectorAll('.zf-nav-dropdown-toggle').forEach(function (toggle) {
        var dropdown = toggle.closest('.zf-nav-dropdown');

        if (!dropdown) {
            return;
        }

        toggle.addEventListener('click', function (event) {
            event.stopPropagation();

            var isOpen = dropdown.classList.toggle('zf-nav-dropdown-open');
            toggle.setAttribute('aria-expanded', isOpen ? 'true' : 'false');
        });
    });

    document.addEventListener('click', function (event) {
        document.querySelectorAll('.zf-nav-dropdown.zf-nav-dropdown-open').forEach(function (dropdown) {
            if (!dropdown.contains(event.target)) {
                closeDropdown(dropdown);
            }
        });
    });

    document.addEventListener('keydown', function (event) {
        if (event.key !== 'Escape') {
            return;
        }

        document.querySelectorAll('.zf-nav-dropdown.zf-nav-dropdown-open').forEach(closeDropdown);
    });
})();

(function () {
    document.addEventListener('submit', function (event) {
        var form = event.target;
        var message = form.dataset ? form.dataset.confirm : null;

        if (message && !window.confirm(message)) {
            event.preventDefault();
        }
    });
})();

(function () {
    var minuteInput = document.getElementById('Minute');
    var minuteOutput = document.getElementById('zf-minute-value');
    var extraMinuteGroup = document.getElementById('zf-extra-minute-group');
    var unknownToggle = document.getElementById('zf-minute-unknown');

    if (!minuteInput || !minuteOutput || minuteInput.type !== 'range') {
        return;
    }

    var extraMinuteInput = document.getElementById('ExtraMinute');

    function hideExtraMinute() {
        if (!extraMinuteGroup) {
            return;
        }

        extraMinuteGroup.hidden = true;

        if (extraMinuteInput) {
            extraMinuteInput.value = '';
        }
    }

    function updateMinuteDisplay() {
        if (unknownToggle && unknownToggle.checked) {
            minuteOutput.textContent = '-';
            hideExtraMinute();
            return;
        }

        var minute = parseInt(minuteInput.value, 10) || 0;
        minuteOutput.textContent = minute + "'";

        if (!extraMinuteGroup) {
            return;
        }

        var needsExtraMinute = minute === 45 || minute >= 90;
        extraMinuteGroup.hidden = !needsExtraMinute;

        if (!needsExtraMinute && extraMinuteInput) {
            extraMinuteInput.value = '';
        }
    }

    function updateMinuteDisabled() {
        if (unknownToggle) {
            minuteInput.disabled = unknownToggle.checked;
        }

        updateMinuteDisplay();
    }

    minuteInput.addEventListener('input', updateMinuteDisplay);

    if (unknownToggle) {
        unknownToggle.addEventListener('change', updateMinuteDisabled);
    }

    updateMinuteDisabled();
})();

(function () {
    var fileInput = document.getElementById('file');

    if (!fileInput || fileInput.type !== 'file') {
        return;
    }

    var form = fileInput.form;

    if (!form) {
        return;
    }

    var submitButton = form.querySelector('.zf-upload-button');

    fileInput.addEventListener('change', function () {
        if (!fileInput.files || fileInput.files.length === 0) {
            return;
        }

        if (submitButton) {
            submitButton.disabled = true;
            submitButton.textContent = 'Yükleniyor…';
        }

        form.requestSubmit();
    });
})();

(function () {
    var button = document.getElementById('zf-enable-notifications');

    if (!button || !('serviceWorker' in navigator) || !('PushManager' in window)) {
        return;
    }

    function urlBase64ToUint8Array(base64String) {
        var padding = '='.repeat((4 - (base64String.length % 4)) % 4);
        var base64 = (base64String + padding).replace(/-/g, '+').replace(/_/g, '/');
        var rawData = window.atob(base64);
        var outputArray = new Uint8Array(rawData.length);

        for (var i = 0; i < rawData.length; ++i) {
            outputArray[i] = rawData.charCodeAt(i);
        }

        return outputArray;
    }

    function arrayBufferToBase64(buffer) {
        var bytes = new Uint8Array(buffer);
        var binary = '';

        for (var i = 0; i < bytes.byteLength; i++) {
            binary += String.fromCharCode(bytes[i]);
        }

        return window.btoa(binary);
    }

    function updateButtonState(isSubscribed) {
        button.textContent = isSubscribed ? 'Bildirimler Açık' : 'Bildirimleri Aç';
        button.disabled = isSubscribed;
    }

    navigator.serviceWorker.ready.then(function (registration) {
        registration.pushManager.getSubscription().then(function (subscription) {
            updateButtonState(!!subscription);
        });
    });

    button.addEventListener('click', function () {
        if (Notification.permission === 'denied') {
            window.alert('Bildirimlere izin vermemişsin. Tarayıcı ayarlarından bu site için bildirimlere izin vermen gerekiyor.');
            return;
        }

        button.disabled = true;

        Notification.requestPermission().then(function (permission) {
            if (permission !== 'granted') {
                button.disabled = false;
                return;
            }

            fetch('/api/push/public-key')
                .then(function (response) {
                    if (!response.ok) {
                        throw new Error('Bildirim servisi yapılandırılmamış.');
                    }
                    return response.json();
                })
                .then(function (data) {
                    return navigator.serviceWorker.ready.then(function (registration) {
                        return registration.pushManager.subscribe({
                            userVisibleOnly: true,
                            applicationServerKey: urlBase64ToUint8Array(data.publicKey)
                        });
                    });
                })
                .then(function (subscription) {
                    var rawKey = subscription.getKey('p256dh');
                    var rawAuth = subscription.getKey('auth');

                    return fetch('/api/push/subscribe', {
                        method: 'POST',
                        headers: { 'Content-Type': 'application/json' },
                        body: JSON.stringify({
                            endpoint: subscription.endpoint,
                            p256dh: arrayBufferToBase64(rawKey),
                            auth: arrayBufferToBase64(rawAuth)
                        })
                    });
                })
                .then(function () {
                    updateButtonState(true);
                })
                .catch(function () {
                    button.disabled = false;
                });
        });
    });
})();

(function () {
    var form = document.getElementById('zf-scout-form');

    if (!form) {
        return;
    }

    var submitButton = document.getElementById('zf-scout-submit');
    var loadingHint = document.getElementById('zf-scout-loading-hint');

    form.addEventListener('submit', function () {
        if (submitButton) {
            submitButton.disabled = true;
            submitButton.textContent = 'Analiz ediliyor…';
        }

        if (loadingHint) {
            loadingHint.hidden = false;
        }
    });
})();
