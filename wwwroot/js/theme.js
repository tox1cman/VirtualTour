(function () {
    try {
        var t = localStorage.getItem('theme');
        if (!t) {
            t = window.matchMedia('(prefers-color-scheme: dark)').matches ? 'dark' : 'light';
        }
        document.documentElement.setAttribute('data-bs-theme', t);
    } catch (e) { }
})();

window.themeHelper = {
    get: function () {
        return document.documentElement.getAttribute('data-bs-theme') || 'light';
    },
    set: function (theme) {
        document.documentElement.setAttribute('data-bs-theme', theme);
        try { localStorage.setItem('theme', theme); } catch (e) { }
    }
};