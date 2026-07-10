(function () {
    var storedTheme = localStorage.getItem('zf-theme');

    if (storedTheme === 'light' || storedTheme === 'dark') {
        document.documentElement.setAttribute('data-theme', storedTheme);
    }
})();
