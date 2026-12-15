(function () {
  var root = document.documentElement;

  function readTheme() {
    try {
      return localStorage.getItem('theme');
    } catch (e) {
      return null;
    }
  }

  function saveTheme(theme) {
    try {
      localStorage.setItem('theme', theme);
    } catch (e) {
    }
  }

  function apply(theme) {
    if (theme === 'light') {
      root.setAttribute('data-theme', 'light');
    } else {
      root.removeAttribute('data-theme');
    }
    var button = document.querySelector('[data-theme-toggle]');
    if (button) {
      button.setAttribute('aria-pressed', theme === 'light' ? 'true' : 'false');
    }
  }

  function startTheme() {
    var userTheme = root.getAttribute('data-user-theme');
    return userTheme === 'light' || userTheme === 'dark' ? userTheme : readTheme();
  }

  function saveForUser(theme) {
    var token = document.querySelector('#theme-token input[name="__RequestVerificationToken"]');
    if (!token || !window.fetch) {
      return;
    }
    var body = new URLSearchParams();
    body.append('theme', theme);
    body.append('__RequestVerificationToken', token.value);
    fetch('/Theme', { method: 'POST', body: body, credentials: 'same-origin' });
    root.setAttribute('data-user-theme', theme);
  }

  apply(startTheme());

  document.addEventListener('DOMContentLoaded', function () {
    apply(startTheme());
  });

  document.addEventListener('click', function (event) {
    if (!event.target.closest('[data-theme-toggle]')) {
      return;
    }
    var next = root.getAttribute('data-theme') === 'light' ? 'dark' : 'light';
    saveTheme(next);
    saveForUser(next);
    apply(next);
  });
})();
