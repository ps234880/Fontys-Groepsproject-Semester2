(function () {
  var script = document.currentScript;
  var feedbackUrl = script.getAttribute('data-feedback') || '';
  var idleSeconds = parseInt(script.getAttribute('data-idle') || '180', 10);
  var KEY = 'tour:state';
  var NAV = 'tour:nav';
  var accounts = { sales: 'milan@example.com', dev: 'sanne@example.com' };
  var password = 'sales2dev-demo';
  var colors = ['#148AFF', '#9F4BD8', '#F13F6F', '#F26925'];

  function load() {
    try { return JSON.parse(sessionStorage.getItem(KEY)) || { on: false, i: 0 }; } catch (e) { return { on: false, i: 0 }; }
  }
  function save(s) {
    try { sessionStorage.setItem(KEY, JSON.stringify(s)); } catch (e) { }
  }
  var state = load();

  function card(title) {
    var heads = document.querySelectorAll('.card .h h2, .card .h');
    for (var n = 0; n < heads.length; n++) {
      var h = heads[n];
      if (h.textContent.replace(/\s+/g, ' ').trim().indexOf(title) === 0) { return h.closest('.card') || h; }
    }
    return null;
  }
  function q(selector) { return function () { return document.querySelector(selector); }; }
  function c(title) { return function () { return card(title); }; }

  function currentRole() {
    var r = document.querySelector('.side-foot .r');
    if (!r) { return null; }
    var t = r.textContent.trim().toLowerCase();
    return t === 'development' ? 'dev' : t === 'sales' ? 'sales' : null;
  }

  function dealUrl() {
    if (state.deal) { return state.deal; }
    return fetch('/Sales', { credentials: 'same-origin' }).then(function (r) { return r.text(); }).then(function (html) {
      var doc = new DOMParser().parseFromString(html, 'text/html');
      var links = doc.querySelectorAll('a[href*="/Deals/Detail/"]');
      var pick = null;
      for (var n = 0; n < links.length; n++) {
        if (/Citizen Portal/i.test(links[n].parentNode.textContent)) { pick = links[n]; break; }
      }
      pick = pick || links[0];
      state.deal = pick ? pick.getAttribute('href') : '/Deals';
      save(state);
      return state.deal;
    });
  }

  function fillExample() {
    var set = function (sel, value) {
      var el = document.querySelector(sel);
      if (!el) { return; }
      el.value = value;
      el.dispatchEvent(new Event('input', { bubbles: true }));
      el.dispatchEvent(new Event('change', { bubbles: true }));
    };
    var select = document.querySelector('select[name$="ExistingClientId"]');
    if (select) { select.value = '0'; select.dispatchEvent(new Event('change', { bubbles: true })); }
    set('input[name$="CompanyName"]', 'Gemeente Eindhoven');
    set('input[name$="FirstName"]', 'Sam');
    set('input[name$="Title"]', 'Parking permits app');
    set('textarea[name$="Goals"]', 'Residents apply for a parking permit online\nLess paperwork at the service desk');
    var d = new Date(); d.setDate(d.getDate() + 120);
    set('input[name$="EstimatedDate"]', d.toISOString().slice(0, 10));
    var details = document.querySelector('details.card.fold');
    if (details) { details.open = true; }
    set('textarea[name$="InScope"]', 'Apply for a permit\nFollow the status of an application');
    set('textarea[name$="OutOfScope"]', 'Online payments');
  }

  var detail = /^\/Deals\/Detail\/\d+/;
  var steps = [
    { role: 'none', path: /^\/$/, url: '/', title: 'Welcome to the Sales-Dev Dashboard', text: 'Sales and Development work on the same deal, before anyone promises anything to the customer. Take a quick tour: it takes about three minutes, and you can click around yourself at any time.', next: 'Start the tour' },
    { role: 'sales', path: /^\/Sales\/?$/, url: '/Sales', target: c('Deals'), title: 'The Sales overview', text: 'Every open deal in one list: its stage, whose turn it is, how likely the customer signs, the production time and whether the date is realistic.' },
    { role: 'sales', path: /^\/Deals\/New/, url: '/Deals/New', target: q('.newdeal'), title: 'Start a new deal', text: 'Sales picks an existing customer or adds a new one, writes down the goals and the scope, and sets an estimated date.', extra: { label: 'Fill in an example', run: fillExample } },
    { role: 'sales', path: detail, url: dealUrl, target: c('Goals'), title: 'Goals', text: 'What the customer wants to achieve, one goal per line.' },
    { role: 'sales', path: detail, url: dealUrl, target: c('Scope'), title: 'Scope: real requirements', text: 'Every scope item has the client\'s own words, a priority, an effort and the modules that cover it. Items can be moved in or out of scope.' },
    { role: 'sales', path: detail, url: dealUrl, target: c('Modules'), title: 'Modules, weeks and price', text: 'Development links modules from the library and sets the weeks for this deal. Sales sets the price per module, and the total is calculated for you.' },
    { role: 'sales', path: detail, url: dealUrl, target: c('Team'), title: 'The team on a deal', text: 'More colleagues from Sales or Development can work on one deal.' },
    { role: 'sales', path: detail, url: dealUrl, target: c('Stage'), title: 'Stage, whose turn and probability', text: 'The deal shows its stage, whose turn it is (Sales, Development or the customer) and how likely it is that the customer signs.' },
    { role: 'sales', path: detail, url: dealUrl, target: c('Comments'), title: 'Comments', text: 'Sales and Development talk about the deal right where the work is. Colleagues get a notification.' },
    { role: 'sales', path: detail, url: dealUrl, target: c('Change history'), title: 'Change history', text: 'Every change to a deal is recorded: who changed what, and when.' },
    { role: 'dev', path: /^\/Development\/?$/, url: '/Development', target: c('Open deals'), title: 'Now Development takes over', text: 'Development sees the same open deals, with the deals that still need modules first, and the latest comments from Sales.' },
    { role: 'dev', path: /^\/Development\/?$/, url: '/Development', target: c('Expected deliveries'), title: 'Expected deliveries', text: 'When is each deal expected to be delivered? A darker bar means the customer is more likely to sign.' },
    { role: 'dev', path: /^\/Notifications/, url: '/Notifications', target: q('.content'), title: 'Notifications', text: 'People are notified when someone changes a deal they own or work on. Development is notified of every new deal.' },
    { role: 'dev', path: /^\/Statistics/, url: '/Statistics', target: q('.content'), title: 'Statistics', text: 'The share of requirements per effort level, the value of the open deals and the number of deals per stage.' },
    { role: 'dev', path: /^\/ModuleLibrary/, url: '/ModuleLibrary', target: q('.content'), title: 'The module library', text: 'Reusable building blocks. Linking an existing module to a deal makes reuse visible before the contract is signed.' },
    { role: 'dev', path: /^\/Search/, url: '/Search?q=portal', target: q('.search'), title: 'Search everything', text: 'The search bar finds deals, customers and modules. Press Ctrl K or Cmd K to jump to it from anywhere.' },
    { role: 'dev', path: /^\/Search/, url: '/Search?q=portal', target: q('.theme-btn'), title: 'Light or dark', text: 'Everyone picks their own theme. The layout also works on a tablet and a phone.' },
    { role: 'dev', path: /^\/Search/, url: '/Search?q=portal', title: 'That was the tour', text: 'Now try it yourself: open a deal, add a comment or switch the theme. Then tell us what you think.', done: true }
  ];

  function el(tag, cls, html) {
    var node = document.createElement(tag);
    if (cls) { node.className = cls; }
    if (html != null) { node.innerHTML = html; }
    return node;
  }
  function esc(s) { return String(s).replace(/&/g, '&amp;').replace(/</g, '&lt;').replace(/>/g, '&gt;'); }

  var panel = null, spot = null, launch = null, target = null, timer = null;

  function clearUi() {
    [panel, spot, launch].forEach(function (n) { if (n && n.parentNode) { n.parentNode.removeChild(n); } });
    panel = spot = launch = target = null;
    if (timer) { clearInterval(timer); timer = null; }
  }

  function token() {
    var t = document.querySelector('#theme-token input[name="__RequestVerificationToken"]') || document.querySelector('input[name="__RequestVerificationToken"]');
    return t ? t.value : '';
  }

  function logout() {
    var body = new URLSearchParams();
    body.set('__RequestVerificationToken', token());
    return fetch('/Logout', { method: 'POST', body: body, credentials: 'same-origin', redirect: 'manual' });
  }

  function go(url) {
    try { sessionStorage.setItem(NAV, JSON.stringify({ url: url, t: Date.now() })); } catch (e) { }
    location.href = url;
  }

  function recentlyNavigated(url) {
    try {
      var n = JSON.parse(sessionStorage.getItem(NAV));
      return n && n.url === url && Date.now() - n.t < 4000;
    } catch (e) { return false; }
  }

  function autoLogin(role) {
    var email = document.querySelector('input[type="email"]');
    var pass = document.querySelector('input[type="password"]');
    var form = email ? email.closest('form') : null;
    if (!form) { return false; }
    email.value = accounts[role];
    pass.value = password;
    state.login = null;
    save(state);
    form.submit();
    return true;
  }

  function place() {
    if (!spot) { return; }
    if (!target || !document.body.contains(target)) { spot.style.display = 'none'; return; }
    var r = target.getBoundingClientRect();
    var pad = 8;
    spot.style.display = 'block';
    spot.style.left = (r.left - pad) + 'px';
    spot.style.top = (r.top - pad) + 'px';
    spot.style.width = (r.width + pad * 2) + 'px';
    spot.style.height = Math.min(r.height + pad * 2, window.innerHeight * 0.92) + 'px';
    if (panel) {
      var overlap = r.right > window.innerWidth - 470 && r.bottom > window.innerHeight - 380;
      panel.classList.toggle('left', overlap);
    }
  }

  function confetti() {
    for (var n = 0; n < 70; n++) {
      var piece = el('div', 'tour-confetti');
      piece.style.left = Math.random() * 100 + 'vw';
      piece.style.background = colors[n % colors.length];
      piece.style.animationDelay = (Math.random() * 0.8) + 's';
      piece.style.animationDuration = (2 + Math.random() * 1.6) + 's';
      document.body.appendChild(piece);
      (function (p) { setTimeout(function () { if (p.parentNode) { p.parentNode.removeChild(p); } }, 4500); })(piece);
    }
  }

  function setLight(role) {
    state.light = state.light || {};
    state.light[role] = true;
    save(state);
    var body = new URLSearchParams();
    body.append('theme', 'light');
    body.append('__RequestVerificationToken', token());
    fetch('/Theme', { method: 'POST', body: body, credentials: 'same-origin' });
    var root = document.documentElement;
    root.setAttribute('data-user-theme', 'light');
    root.setAttribute('data-theme', 'light');
    try { localStorage.setItem('theme', 'light'); } catch (e) { }
  }

  function move(delta) {
    var i = state.i + delta;
    if (i < 0) { i = 0; }
    if (i >= steps.length) { end(); return; }
    state.i = i;
    save(state);
    show();
  }

  function end() {
    state.on = false;
    state.manual = true;
    save(state);
    show();
  }

  function start() {
    state = { on: true, i: 0 };
    save(state);
    show();
  }

  function dots() {
    var html = '';
    for (var n = 0; n < steps.length; n++) {
      html += '<i class="' + (n === state.i ? 'cur' : n < state.i ? 'on' : '') + '"></i>';
    }
    return html;
  }

  function render(step) {
    var last = state.i === steps.length - 1;
    panel = el('div', 'tour-panel');
    panel.setAttribute('role', 'dialog');
    panel.setAttribute('aria-label', 'Guided tour');
    var html = '<div class="tour-k"><span>Step ' + (state.i + 1) + ' of ' + steps.length + '</span></div><h2>' + esc(step.title) + '</h2><p>' + esc(step.text) + '</p><div class="tour-dots">' + dots() + '</div><div class="tour-row">';
    if (state.i > 0) { html += '<button type="button" class="tour-btn" data-act="back">Back</button>'; }
    if (step.extra) { html += '<button type="button" class="tour-btn fun" data-act="extra">' + esc(step.extra.label) + '</button>'; }
    if (step.done) {
      if (feedbackUrl) { html += '<a class="tour-btn pink" style="text-decoration:none" href="' + esc(feedbackUrl) + '" target="_blank" rel="noopener">Give feedback</a>'; }
      html += '<button type="button" class="tour-btn go" data-act="restart">Start again</button>';
    } else {
      html += '<button type="button" class="tour-btn go" data-act="next">' + esc(step.next || 'Next') + '</button>';
    }
    html += '<button type="button" class="tour-end" data-act="end">' + (last ? 'Close' : 'End tour') + '</button></div>';
    panel.innerHTML = html;
    panel.addEventListener('click', function (event) {
      var act = event.target && event.target.getAttribute && event.target.getAttribute('data-act');
      if (act === 'next') { move(1); }
      if (act === 'back') { move(-1); }
      if (act === 'end') { end(); }
      if (act === 'extra') { step.extra.run(); }
      if (act === 'restart') { logout().then(function () { state = { on: true, i: 0 }; save(state); go('/'); }); }
    });
    document.body.appendChild(panel);
    if (step.done) { confetti(); }
  }

  function show() {
    clearUi();
    var role = currentRole();

    if (!state.on) {
      if (role === null && document.querySelector('input[type="password"]')) {
        launch = el('button', 'tour-launch', 'Take the tour');
      } else {
        launch = el('button', 'tour-launch', 'Tour');
      }
      launch.type = 'button';
      launch.addEventListener('click', function () { start(); });
      document.body.appendChild(launch);
      return;
    }

    if (role !== null && !(state.light && state.light[role])) { setLight(role); }

    var step = steps[state.i];

    if (step.role === 'none') {
      if (role !== null) {
        logout().then(function () { go('/'); });
        return;
      }
    } else if (step.role && role !== step.role) {
      if (role !== null) {
        state.login = step.role;
        save(state);
        logout().then(function () { go('/'); });
        return;
      }
      if (document.querySelector('input[type="password"]')) {
        state.login = step.role;
        save(state);
        autoLogin(step.role);
        return;
      }
    }

    if (step.path && !step.path.test(location.pathname)) {
      var dest = typeof step.url === 'function' ? step.url() : step.url;
      Promise.resolve(dest).then(function (u) {
        if (!recentlyNavigated(u)) { go(u); } else { render(step); }
      });
      return;
    }

    spot = el('div', 'tour-spot');
    spot.style.display = 'none';
    document.body.appendChild(spot);
    render(step);
    if (step.target) {
      target = step.target();
      if (target) {
        target.scrollIntoView({ block: 'center', behavior: 'smooth' });
        timer = setInterval(place, 120);
        place();
      }
    }
  }


  var autoOn = script.getAttribute('data-auto') === 'true';
  var aborted = false;
  var autoRunning = false;
  var cursor = null, cap = null, hud = null, hint = null, aspot = null, atimer = null, atarget = null;

  function $(selector) { return document.querySelector(selector); }
  function sleep(ms) {
    return new Promise(function (resolve, reject) {
      setTimeout(function () { if (aborted) { reject('abort'); } else { resolve(); } }, ms);
    });
  }

  function autoUi() {
    if (cursor) { return; }
    cursor = el('div', 'auto-cursor', '<svg viewBox="0 0 46 46" width="64" height="64"><path d="M6 4 L6 36 L14 29 L20 42 L26 39 L20 27 L31 27 Z" fill="#F26925" stroke="#1B2236" stroke-width="3" stroke-linejoin="round"/></svg>');
    cap = el('div', 'auto-cap');
    hint = el('button', 'auto-hint', 'Touch the screen to try it yourself');
    hint.type = 'button';
    aspot = el('div', 'tour-spot');
    aspot.style.display = 'none';
    [aspot, cursor, cap, hint].forEach(function (n) { document.body.appendChild(n); });
    atimer = setInterval(placeAuto, 100);
  }

  function cleanAuto() {
    [cursor, cap, hud, hint, aspot].forEach(function (n) { if (n && n.parentNode) { n.parentNode.removeChild(n); } });
    cursor = cap = hud = hint = aspot = atarget = null;
    if (atimer) { clearInterval(atimer); atimer = null; }
  }

  function placeAuto() {
    if (!aspot) { return; }
    if (!atarget || !document.body.contains(atarget)) { aspot.style.display = 'none'; return; }
    var r = atarget.getBoundingClientRect();
    var pad = 8;
    aspot.style.display = 'block';
    aspot.style.left = (r.left - pad) + 'px';
    aspot.style.top = (r.top - pad) + 'px';
    aspot.style.width = (r.width + pad * 2) + 'px';
    aspot.style.height = Math.min(r.height + pad * 2, window.innerHeight * 0.9) + 'px';
  }

  function caption(text) {
    autoUi();
    cap.textContent = text;
    cap.classList.add('on');
  }

  function hl(node) {
    autoUi();
    atarget = node || null;
    if (node) { node.scrollIntoView({ block: 'center', behavior: 'smooth' }); }
  }

  function setHud(value) {
    autoUi();
    if (!hud) { hud = el('div', 'auto-hud'); document.body.appendChild(hud); }
    hud.innerHTML = '<small>Deal value</small>&euro; ' + Math.round(value).toLocaleString('en-US');
  }

  async function countTo(from, to) {
    var steps = 28;
    for (var n = 1; n <= steps; n++) {
      setHud(from + (to - from) * (n / steps));
      await sleep(40);
    }
  }

  async function moveTo(node) {
    autoUi();
    node.scrollIntoView({ block: 'center', behavior: 'smooth' });
    await sleep(600);
    var r = node.getBoundingClientRect();
    cursor.style.left = (r.left + Math.min(r.width / 2, 60)) + 'px';
    cursor.style.top = (r.top + r.height / 2) + 'px';
    await sleep(1000);
  }

  async function press() {
    cursor.classList.add('down');
    var r = cursor.getBoundingClientRect();
    var ripple = el('div', 'auto-ripple');
    ripple.style.left = (r.left + 6) + 'px';
    ripple.style.top = (r.top + 6) + 'px';
    document.body.appendChild(ripple);
    setTimeout(function () { if (ripple.parentNode) { ripple.parentNode.removeChild(ripple); } }, 700);
    await sleep(200);
    cursor.classList.remove('down');
  }

  async function typeInto(input, text) {
    input.focus();
    input.value = '';
    for (var n = 0; n < text.length; n++) {
      input.value += text.charAt(n);
      input.dispatchEvent(new Event('input', { bubbles: true }));
      await sleep(28);
    }
    input.dispatchEvent(new Event('change', { bubbles: true }));
  }

  async function fillField(selector, text) {
    var node = $(selector);
    if (!node) { return; }
    await moveTo(node);
    await press();
    await typeInto(node, text);
  }

  function nextScene() {
    state.auto.i = (state.auto.i + 1) % autoScenes.length;
    save(state);
  }

  function dealTotal() {
    var t = $('.tfoot .num');
    var m = t ? t.textContent.replace(/[^0-9.]/g, '') : '';
    return m ? parseFloat(m) : 0;
  }

  var autoScenes = [
    { role: 'none', path: /^\/$/, url: '/', run: async function () {
      caption('Sales promises. Development builds.');
      await sleep(2600);
      caption('Now they talk first.');
      await sleep(2200);
      caption('Signing in as Sales');
      var email = $('input[type="email"]'), pass = $('input[type="password"]'), btn = $('button[type="submit"]');
      await moveTo(email); await press(); await typeInto(email, accounts.sales);
      await moveTo(pass); await press(); await typeInto(pass, password);
      await moveTo(btn); await press();
      nextScene();
      btn.closest('form').submit();
      return 'nav';
    } },
    { role: 'sales', path: /^\/Sales\/?$/, url: '/Sales', run: async function () {
      caption('Sales sees every open deal');
      hl(card('Deals'));
      await sleep(3200);
      caption('Stage, whose turn it is, chance to sign, delivery date');
      await sleep(3600);
    } },
    { role: 'sales', path: /^\/Deals\/New/, url: '/Deals/New', run: async function () {
      caption('A customer calls. Sales records the deal.');
      hl($('.newdeal'));
      await sleep(1800);
      await fillField('input[name$="CompanyName"]', 'Gemeente Eindhoven');
      await fillField('input[name$="FirstName"]', 'Sam');
      await fillField('input[name$="Title"]', 'Parking permits app');
      await fillField('textarea[name$="Goals"]', 'Apply for a permit online\nLess paperwork at the desk');
      var d = new Date(); d.setDate(d.getDate() + 120);
      var date = $('input[name$="EstimatedDate"]');
      if (date) { date.value = d.toISOString().slice(0, 10); date.dispatchEvent(new Event('change', { bubbles: true })); }
      caption('Done in seconds, before anything is promised');
      await sleep(3200);
    } },
    { role: 'sales', path: /^\/Deals\/Detail\/\d+/, url: dealUrl, run: async function () {
      caption('Goals and scope, in the customer\'s own words');
      hl(card('Goals'));
      await sleep(2600);
      hl(card('Scope'));
      await sleep(3600);
      caption('Development picks the modules and the weeks');
      hl(card('Modules'));
      await sleep(3400);
      caption('Sales sets the price');
      var input = $('input[name="ModulePriceInEuros"]');
      var from = dealTotal();
      setHud(from);
      await moveTo(input);
      await press();
      var now = parseInt(input.value, 10) || 0;
      await typeInto(input, String(now === 11000 ? 12500 : 11000));
      var save = input.form ? input.form.querySelector('button[type="submit"]') : null;
      if (!save) { return; }
      await moveTo(save);
      await press();
      nextScene();
      save.click();
      return 'nav';
    } },
    { role: 'sales', path: /^\/Deals\/Detail\/\d+/, url: dealUrl, run: async function () {
      var total = dealTotal();
      hl(card('Modules'));
      caption('Price saved. The total is calculated for you.');
      await countTo(total * 0.5, total);
      confetti();
      await sleep(2600);
      caption('Whose turn is it? Everyone can see.');
      hl(card('Stage'));
      await sleep(3200);
      caption('Questions stay with the deal');
      hl(card('Comments'));
      await sleep(3000);
      caption('Every change is logged');
      hl(card('Change history'));
      await sleep(3000);
      if (hud && hud.parentNode) { hud.parentNode.removeChild(hud); hud = null; }
    } },
    { role: 'dev', path: /^\/Development\/?$/, url: '/Development', run: async function () {
      caption('Now Development takes over');
      hl(card('Open deals'));
      await sleep(3400);
      caption('What to build, and when it is due');
      hl(card('Expected deliveries'));
      await sleep(3600);
    } },
    { role: 'dev', path: /^\/Statistics/, url: '/Statistics', run: async function () {
      caption('How much has to be built? Numbers, not guesses.');
      hl($('.content'));
      await sleep(4200);
    } },
    { role: 'dev', path: /^\/ModuleLibrary/, url: '/ModuleLibrary', run: async function () {
      caption('Reuse beats rebuilding: the module library');
      hl($('.content'));
      await sleep(4200);
      hl(null);
      confetti();
      caption('Sales promises. Development builds. Now they talk first.');
      await sleep(3600);
      caption('Touch the screen to try it yourself!');
      await sleep(3600);
      state.auto.i = 0;
      save(state);
      await logout();
      go('/');
      return 'nav';
    } }
  ];

  async function autoRun() {
    if (autoRunning || !state.auto) { return; }
    autoRunning = true;
    aborted = false;
    try {
      while (true) {
        var scene = autoScenes[state.auto.i];
        var role = currentRole();
        var onLogin = !!$('input[type="password"]');
        if (role !== null && !(state.light && state.light[role])) { setLight(role); }
        if (scene.role === 'none') {
          if (role !== null) { await logout(); go('/'); return; }
        } else if (role !== scene.role) {
          state.login = scene.role;
          save(state);
          if (role !== null) { await logout(); go('/'); return; }
          if (onLogin) { autoLogin(scene.role); return; }
        }
        if (!scene.path.test(location.pathname)) {
          var dest = await Promise.resolve(typeof scene.url === 'function' ? scene.url() : scene.url);
          if (!recentlyNavigated(dest)) { go(dest); return; }
        }
        var before = state.auto.i;
        var result = await scene.run();
        if (result === 'nav') { return; }
        hl(null);
        if (state.auto.i === before) { nextScene(); }
      }
    } catch (e) {
      if (e !== 'abort') { throw e; }
    } finally {
      autoRunning = false;
    }
  }

  function takeOver() {
    if (!state.auto) { return; }
    aborted = true;
    state = { on: true, i: 1, manual: true };
    save(state);
    cleanAuto();
    show();
  }

  ['pointerdown', 'keydown', 'touchstart', 'wheel'].forEach(function (name) {
    window.addEventListener(name, function (event) {
      if (event.isTrusted && autoOn && state.auto) { takeOver(); }
    }, true);
  });

  window.addEventListener('resize', place);
  window.addEventListener('scroll', place, true);
  document.addEventListener('keydown', function (event) {
    if (!state.on || !panel) { return; }
    if (event.target && /input|textarea|select/i.test(event.target.tagName)) { return; }
    if (event.key === 'ArrowRight') { move(1); }
    if (event.key === 'ArrowLeft') { move(-1); }
    if (event.key === 'Escape') { end(); }
  });

  var lastActive = Date.now();
  ['mousemove', 'keydown', 'click', 'touchstart', 'scroll'].forEach(function (name) {
    window.addEventListener(name, function () { lastActive = Date.now(); }, true);
  });
  setInterval(function () {
    if (Date.now() - lastActive < idleSeconds * 1000) { return; }
    lastActive = Date.now();
    var onLogin = !!document.querySelector('input[type="password"]');
    if (state.auto) { return; }
    if (autoOn) {
      state = { auto: { i: 0 } };
      save(state);
      if (onLogin) { cleanAuto(); autoRun(); } else { logout().then(function () { go('/'); }); }
      return;
    }
    if (onLogin && !state.on) { return; }
    state = { on: false, i: 0 };
    save(state);
    if (onLogin) { show(); return; }
    logout().then(function () { go('/'); });
  }, 5000);

  if (state.login && document.querySelector('input[type="password"]')) {
    if (autoLogin(state.login)) { return; }
  }
  if (autoOn && !state.on && !state.manual && !state.auto) {
    state = { auto: { i: 0 } };
    save(state);
  }
  if (autoOn && state.auto) {
    autoRun();
  } else {
    show();
  }
})();
