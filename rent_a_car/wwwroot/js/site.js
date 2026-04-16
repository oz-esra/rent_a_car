// EasyRent - global theme/lang helpers
(function () {
    const savedTheme = localStorage.getItem('theme') || 'light';
    document.body.setAttribute('data-theme', savedTheme);
    updateThemeIcon(savedTheme);

    const savedLang = localStorage.getItem('lang') || 'tr';
    const btn = document.getElementById('langBtn');
    if (btn) btn.innerText = savedLang.toUpperCase();
})();

window.toggleTheme = function () {
    const current = document.body.getAttribute('data-theme') || 'light';
    const next = current === 'dark' ? 'light' : 'dark';
    document.body.setAttribute('data-theme', next);
    localStorage.setItem('theme', next);
    updateThemeIcon(next);
};

function updateThemeIcon(theme) {
    const i = document.getElementById('themeIcon2');
    if (!i) return;
    i.className = theme === 'dark' ? 'fas fa-sun' : 'fas fa-moon';
}

window.setLang = function (lang) {
    localStorage.setItem('lang', lang);
    const btn = document.getElementById('langBtn');
    if (btn) btn.innerText = lang.toUpperCase();
    // Not: Landing sayfası kendi changeLanguage fonksiyonunu kullanıyor.
    if (typeof window.changeLanguage === 'function') {
        window.changeLanguage(lang);
    }
};
