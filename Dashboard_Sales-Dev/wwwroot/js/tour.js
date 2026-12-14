(function () {
  var script = document.currentScript;
  var feedbackUrl = script.getAttribute('data-feedback') || '';
  var idleSeconds = parseInt(script.getAttribute('data-idle') || '180', 10);

  var LANGKEY = 'tour:lang';
  var lang = (function () {
    try { var l = localStorage.getItem(LANGKEY); if (l === 'nl' || l === 'en') { return l; } } catch (e) { }
    return script.getAttribute('data-lang') === 'nl' ? 'nl' : 'en';
  })();
  var NLD = {
    'Welcome to the Sales-Dev Dashboard': 'Welkom bij het Sales-Dev Dashboard',
    'Sales and Development work on the same deal, before anyone promises anything to the customer. Take a quick tour: it takes about three minutes, and you can click around yourself at any time.': 'Sales en Development werken samen aan dezelfde deal, nog voordat er iets aan de klant wordt beloofd. Neem een korte rondleiding van ongeveer drie minuten. Je kunt altijd zelf gaan klikken.',
    'Start the tour': 'Start de rondleiding',
    'The Sales overview': 'Het Sales-overzicht',
    'Every open deal in one list: its stage, whose turn it is, how likely the customer signs, the production time and whether the date is realistic.': 'Alle open deals in een lijst: de fase, wie er aan de beurt is, hoe groot de kans is dat de klant tekent, de productietijd en of de datum realistisch is.',
    'Start a new deal': 'Een nieuwe deal starten',
    'Sales picks an existing customer or adds a new one, writes down the goals and the scope, and sets an estimated date.': 'Sales kiest een bestaande klant of voegt een nieuwe toe, schrijft de doelen en de scope op en zet een verwachte datum.',
    'Fill in an example': 'Voorbeeld invullen',
    'Goals': 'Doelen',
    'What the customer wants to achieve, one goal per line.': 'Wat de klant wil bereiken, een doel per regel.',
    'Scope: real requirements': 'Scope: echte requirements',
    'Every scope item has the client\'s own words, a priority, an effort and the modules that cover it. Items can be moved in or out of scope.': 'Elk scope-item heeft de eigen woorden van de klant, een prioriteit, een inspanning en de modules die het afdekken. Items kunnen in of uit de scope.',
    'Modules, weeks and price': 'Modules, weken en prijs',
    'Development links modules from the library and sets the weeks for this deal. Sales sets the price per module, and the total is calculated for you.': 'Development koppelt modules uit de bibliotheek en zet de weken voor deze deal. Sales zet de prijs per module en het totaal wordt voor je uitgerekend.',
    'The team on a deal': 'Het team bij een deal',
    'More colleagues from Sales or Development can work on one deal.': 'Meer collega\'s van Sales of Development kunnen aan een deal werken.',
    'Stage, whose turn and probability': 'Fase, wie is aan de beurt en kans',
    'The deal shows its stage, whose turn it is (Sales, Development or the customer) and how likely it is that the customer signs.': 'De deal toont zijn fase, wie er aan de beurt is (Sales, Development of de klant) en hoe groot de kans is dat de klant tekent.',
    'Comments': 'Opmerkingen',
    'Sales and Development talk about the deal right where the work is. Colleagues get a notification.': 'Sales en Development praten over de deal precies waar het werk staat. Collega\'s krijgen een melding.',
    'Change history': 'Wijzigingsgeschiedenis',
    'Every change to a deal is recorded: who changed what, and when.': 'Elke wijziging aan een deal wordt vastgelegd: wie wat veranderde, en wanneer.',
    'Now Development takes over': 'Nu neemt Development het over',
    'Development sees the same open deals, with the deals that still need modules first, and the latest comments from Sales.': 'Development ziet dezelfde open deals, met eerst de deals die nog modules nodig hebben, en de laatste opmerkingen van Sales.',
    'Expected deliveries': 'Verwachte opleveringen',
    'When is each deal expected to be delivered? A darker bar means the customer is more likely to sign.': 'Wanneer wordt elke deal verwacht opgeleverd? Een donkerdere balk betekent dat de klant waarschijnlijker tekent.',
    'Notifications': 'Meldingen',
    'People are notified when someone changes a deal they own or work on. Development is notified of every new deal.': 'Mensen krijgen een melding als iemand een deal wijzigt waar ze aan werken. Development krijgt een melding bij elke nieuwe deal.',
    'Statistics': 'Statistieken',
    'The share of requirements per effort level, the value of the open deals and the number of deals per stage.': 'Het aandeel requirements per inspanningsniveau, de waarde van de open deals en het aantal deals per fase.',
    'The module library': 'De modulebibliotheek',
    'Reusable building blocks. Linking an existing module to a deal makes reuse visible before the contract is signed.': 'Herbruikbare bouwstenen. Een bestaande module aan een deal koppelen maakt hergebruik zichtbaar voordat het contract getekend is.',
    'Search everything': 'Zoek overal in',
    'The search bar finds deals, customers and modules. Press Ctrl K or Cmd K to jump to it from anywhere.': 'De zoekbalk vindt deals, klanten en modules. Druk op Ctrl K of Cmd K om er overal naartoe te springen.',
    'Light or dark': 'Licht of donker',
    'Everyone picks their own theme. The layout also works on a tablet and a phone.': 'Iedereen kiest zijn eigen thema. De layout werkt ook op een tablet en een telefoon.',
    'That was the tour': 'Dat was de rondleiding',
    'Now try it yourself: open a deal, add a comment or switch the theme. Then tell us what you think.': 'Probeer het nu zelf: open een deal, plaats een opmerking of wissel van thema. Vertel ons daarna wat je ervan vindt.',
    'Step': 'Stap', 'of': 'van', 'Back': 'Terug', 'Next': 'Volgende', 'Close': 'Sluiten', 'End tour': 'Stop rondleiding',
    'Give feedback': 'Feedback geven', 'Start again': 'Opnieuw beginnen', 'Guided tour': 'Rondleiding', 'Take the tour': 'Neem de rondleiding', 'Tour': 'Rondleiding',
    'Try it yourself': 'Zelf proberen', 'Play the demo': 'Demo afspelen', 'Sales': 'Sales', 'Development': 'Development', 'Switch account': 'Van account wisselen',
    'Demo restarts after a minute of silence': 'De demo start opnieuw na een minuut stilte',
    'Sales logs the deal': 'Sales legt de deal vast', 'Dev estimates the work': 'Dev schat het werk in', 'Sales sets the price': 'Sales zet de prijs', 'Dev takes over': 'Dev neemt het over',
    'Sales promises. Development builds.': 'Sales belooft. Development bouwt.',
    'Now they talk first.': 'Nu praten ze eerst met elkaar.',
    'Signing in as Sales': 'Inloggen als Sales',
    'Sales sees every open deal': 'Sales ziet elke open deal',
    'Stage, whose turn it is, chance to sign, delivery date': 'Fase, wie aan de beurt is, kans om te tekenen, opleverdatum',
    'A customer calls. Sales records the deal.': 'Een klant belt. Sales legt de deal vast.',
    'Done in seconds, before anything is promised': 'In seconden klaar, voordat er iets beloofd wordt',
    'Goals and scope, in the customer\'s own words': 'Doelen en scope, in de woorden van de klant',
    'Development estimates the work': 'Development schat het werk in',
    'It picks reusable modules from the library': 'Het kiest herbruikbare modules uit de bibliotheek',
    'and says how many weeks each one takes': 'en zegt hoeveel weken elk onderdeel kost',
    'Total: 7 weeks. Sales knows it before promising.': 'Totaal: 7 weken. Sales weet het voordat er iets beloofd wordt.',
    'Sales sets the price': 'Sales zet de prijs',
    'Price saved. The total is calculated for you.': 'Prijs opgeslagen. Het totaal wordt voor je uitgerekend.',
    'Whose turn is it? Everyone can see.': 'Wie is er aan de beurt? Iedereen kan het zien.',
    'Questions stay with the deal': 'Vragen blijven bij de deal',
    'Every change is logged': 'Elke wijziging wordt vastgelegd',
    'What to build, and when it is due': 'Wat er gebouwd moet worden, en wanneer',
    'How much has to be built? Numbers, not guesses.': 'Hoeveel moet er gebouwd worden? Cijfers, geen gokwerk.',
    'Reuse beats rebuilding: the module library': 'Hergebruik wint van opnieuw bouwen: de modulebibliotheek',
    'Sales promises. Development builds. Now they talk first.': 'Sales belooft. Development bouwt. Nu praten ze eerst met elkaar.',
    'Touch the screen to try it yourself!': 'Raak het scherm aan en probeer het zelf!',
    'Deal value': 'Dealwaarde',
    'Gemeente Eindhoven': 'Gemeente Eindhoven',
    'Parking permits app': 'Parkeervergunning-app',
    'Residents apply for a parking permit online\nLess paperwork at the service desk': 'Inwoners vragen online een parkeervergunning aan\nMinder papierwerk aan de balie',
    'Apply for a permit\nFollow the status of an application': 'Een vergunning aanvragen\nDe status van een aanvraag volgen',
    'Online payments': 'Online betalen',
    'Apply for a permit online\nLess paperwork at the desk': 'Online een vergunning aanvragen\nMinder papierwerk aan de balie'
  };
  function tx(text) { return lang === 'nl' && NLD[text] ? NLD[text] : text; }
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
    set('input[name$="CompanyName"]', tx('Gemeente Eindhoven'));
    set('input[name$="FirstName"]', 'Sam');
    set('input[name$="Title"]', tx('Parking permits app'));
    set('textarea[name$="Goals"]', tx('Residents apply for a parking permit online\nLess paperwork at the service desk'));
    var d = new Date(); d.setDate(d.getDate() + 120);
    set('input[name$="EstimatedDate"]', d.toISOString().slice(0, 10));
    var details = document.querySelector('details.card.fold');
    if (details) { details.open = true; }
    set('textarea[name$="InScope"]', tx('Apply for a permit\nFollow the status of an application'));
    set('textarea[name$="OutOfScope"]', tx('Online payments'));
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
    panel.setAttribute('aria-label', tx('Guided tour'));
    var html = '<div class="tour-k"><span>' + tx('Step') + ' ' + (state.i + 1) + ' ' + tx('of') + ' ' + steps.length + '</span></div><h2>' + esc(tx(step.title)) + '</h2><p>' + esc(tx(step.text)) + '</p><div class="tour-dots">' + dots() + '</div><div class="tour-row">';
    if (state.i > 0) { html += '<button type="button" class="tour-btn" data-act="back">' + esc(tx('Back')) + '</button>'; }
    if (step.extra) { html += '<button type="button" class="tour-btn fun" data-act="extra">' + esc(tx(step.extra.label)) + '</button>'; }
    if (step.done) {
      if (feedbackUrl) { html += '<a class="tour-btn pink" style="text-decoration:none" href="' + esc(feedbackUrl) + '" target="_blank" rel="noopener">' + esc(tx('Give feedback')) + '</a>'; }
      html += '<button type="button" class="tour-btn go" data-act="restart">' + esc(tx('Start again')) + '</button>';
    } else {
      html += '<button type="button" class="tour-btn go" data-act="next">' + esc(tx(step.next || 'Next')) + '</button>';
    }
    html += '<button type="button" class="tour-end" data-act="end">' + tx(last ? 'Close' : 'End tour') + '</button></div>';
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

    if (role !== null && !(state.light && state.light[role])) { setLight(role); }

    if (state.home && role !== null) {
      var home = state.home;
      delete state.home;
      save(state);
      if (location.pathname !== home) { go(home); return; }
    }

    if (!state.on) {
      if (role !== null) { renderStrip(); return; }
      if (document.querySelector('input[type="password"]')) {
        launch = el('button', 'tour-launch', tx('Take the tour'));
        launch.type = 'button';
        launch.addEventListener('click', function () { start(); });
        document.body.appendChild(launch);
      }
      renderStrip();
      return;
    }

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
    renderStrip();
  }


  var autoOn = script.getAttribute('data-auto') === 'true';
  var aborted = false;
  var autoRunning = false;
  var cursor = null, cap = null, hud = null, hint = null, aspot = null, atimer = null, atarget = null;
  var strip = null, phase = 0;
  var PHASES = [['1', 'Sales logs the deal', '#148AFF'], ['2', 'Dev estimates the work', '#9F4BD8'], ['3', 'Sales sets the price', '#F26925'], ['4', 'Dev takes over', '#F13F6F']];
  var AUTO_TO_STEP = [0, 1, 2, 3, 5, 10, 13, 14];

  function setPhase(n) { phase = n; renderStrip(); }

  function removeStrip() {
    if (strip && strip.parentNode) { strip.parentNode.removeChild(strip); }
    strip = null;
  }

  function langButtons() {
    return '<span class="ts-lang" data-keep="1"><button type="button" data-keep="1" data-act="lang" data-v="en" class="' + (lang === 'en' ? 'on' : '') + '">EN</button><button type="button" data-keep="1" data-act="lang" data-v="nl" class="' + (lang === 'nl' ? 'on' : '') + '">NL</button></span>';
  }

  function renderStrip() {
    var running = autoOn && !!state.auto && !aborted;
    var role = currentRole();
    var onLoginPage = !!document.querySelector('input[type="password"]');
    var free = !running && (role !== null || onLoginPage);
    if (!running && !free) { removeStrip(); return; }
    var html = '';
    if (running) {
      html += '<div class="ts-steps">';
      for (var n = 0; n < PHASES.length; n++) {
        var cls = (n + 1 === phase ? ' on' : n + 1 < phase ? ' done' : '');
        var style = n + 1 === phase ? ' style="background:' + PHASES[n][2] + '"' : '';
        html += '<span class="ts-chip' + cls + '"' + style + '><i>' + (n + 1 < phase ? '&#10003;' : PHASES[n][0]) + '</i><b>' + esc(tx(PHASES[n][1])) + '</b></span>';
        if (n < PHASES.length - 1) { html += '<em>&rsaquo;</em>'; }
      }
      html += '</div><span class="ts-sep"></span><button type="button" class="ts-try" data-act="try">' + esc(tx('Try it yourself')) + '</button>' + langButtons();
    } else {
      html += '<span class="ts-label">' + esc(tx('Switch account')) + '</span><div class="ts-acc" data-keep="1">';
      html += '<button type="button" data-keep="1" data-act="acc" data-r="sales" class="' + (role === 'sales' ? 'on s' : 's') + '">' + esc(tx('Sales')) + ' <small>Milan</small></button>';
      html += '<button type="button" data-keep="1" data-act="acc" data-r="dev" class="' + (role === 'dev' ? 'on d' : 'd') + '">' + esc(tx('Development')) + ' <small>Sanne</small></button></div>';
      html += '<span class="ts-sep"></span><button type="button" class="ts-btn" data-act="tour">' + esc(tx('Tour')) + '</button>';
      if (autoOn) { html += '<button type="button" class="ts-btn go" data-act="play">&#9654; ' + esc(tx('Play the demo')) + '</button>'; }
      html += langButtons();
    }
    if (!strip) {
      strip = el('div', 'tour-strip');
      strip.addEventListener('click', stripClick);
      document.body.appendChild(strip);
    }
    strip.className = 'tour-strip' + (running ? ' auto' : ' free');
    strip.innerHTML = html;
  }

  function stripClick(event) {
    var node = event.target;
    while (node && node !== strip && !(node.getAttribute && node.getAttribute('data-act'))) { node = node.parentNode; }
    var act = node && node.getAttribute ? node.getAttribute('data-act') : null;
    if (!act) { return; }
    if (act === 'lang') {
      try { localStorage.setItem(LANGKEY, node.getAttribute('data-v')); } catch (e) { }
      location.reload();
    }
    if (act === 'acc') { switchAccount(node.getAttribute('data-r')); }
    if (act === 'tour') { start(); }
    if (act === 'play') { playDemo(); }
  }

  function switchAccount(role) {
    var now = currentRole();
    if (role === now) { return; }
    state = { on: false, i: 0, manual: true, login: role, home: role === 'dev' ? '/Development' : '/Sales', light: state.light };
    save(state);
    if (now === null) { autoLogin(role); return; }
    logout().then(function () { go('/'); });
  }

  function playDemo() {
    state = { auto: { i: 0 }, light: state.light };
    save(state);
    logout().then(function () { go('/'); });
  }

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
    hint = null;
    aspot = el('div', 'tour-spot');
    aspot.style.display = 'none';
    [aspot, cursor, cap].forEach(function (n) { document.body.appendChild(n); });
    atimer = setInterval(placeAuto, 100);
  }

  function cleanAuto() {
    removeStrip();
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
    cap.textContent = tx(text);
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
    hud.innerHTML = '<small>' + tx('Deal value') + '</small>&euro; ' + Math.round(value).toLocaleString('en-US');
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
      setPhase(0);
      caption('Sales promises. Development builds.');
      await sleep(2800);
      caption('Now they talk first.');
      await sleep(2400);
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
      setPhase(1);
      caption('Sales sees every open deal');
      hl(card('Deals'));
      await sleep(3400);
      caption('Stage, whose turn it is, chance to sign, delivery date');
      await sleep(4000);
    } },
    { role: 'sales', path: /^\/Deals\/New/, url: '/Deals/New', run: async function () {
      setPhase(1);
      caption('A customer calls. Sales records the deal.');
      hl($('.newdeal'));
      await sleep(2000);
      await fillField('input[name$="CompanyName"]', tx('Gemeente Eindhoven'));
      await fillField('input[name$="FirstName"]', 'Sam');
      await fillField('input[name$="Title"]', tx('Parking permits app'));
      await fillField('textarea[name$="Goals"]', tx('Apply for a permit online\nLess paperwork at the desk'));
      var d = new Date(); d.setDate(d.getDate() + 120);
      var date = $('input[name$="EstimatedDate"]');
      if (date) { date.value = d.toISOString().slice(0, 10); date.dispatchEvent(new Event('change', { bubbles: true })); }
      caption('Done in seconds, before anything is promised');
      await sleep(3400);
    } },
    { role: 'sales', path: /^\/Deals\/Detail\/\d+/, url: dealUrl, run: async function () {
      setPhase(1);
      caption('Goals and scope, in the customer\'s own words');
      hl(card('Goals'));
      await sleep(2800);
      hl(card('Scope'));
      await sleep(3800);
      setPhase(2);
      caption('Development estimates the work');
      hl(card('Modules'));
      await sleep(3200);
      var names = $('td[data-label="Module"] .t');
      if (names) { caption('It picks reusable modules from the library'); hl(names); await sleep(3200); }
      var weeks = document.querySelectorAll('td[data-label="Weeks"]');
      if (weeks.length) {
        caption('and says how many weeks each one takes');
        for (var w = 0; w < weeks.length; w++) { hl(weeks[w]); await sleep(1700); }
      }
      var foot = $('.tfoot span');
      if (foot) {
        var wk = /(\d+)\s+weeks/.exec(foot.textContent);
        var count = wk ? wk[1] : '';
        caption(lang === 'nl' ? 'Totaal: ' + count + ' weken. Sales weet het voordat er iets beloofd wordt.' : 'Total: ' + count + ' weeks. Sales knows it before promising.');
        hl(foot);
        await sleep(4200);
      }
      setPhase(3);
      caption('Sales sets the price');
      hl(card('Modules'));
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
      setPhase(3);
      var total = dealTotal();
      hl(card('Modules'));
      caption('Price saved. The total is calculated for you.');
      await countTo(total * 0.5, total);
      confetti();
      await sleep(2800);
      caption('Whose turn is it? Everyone can see.');
      hl(card('Stage'));
      await sleep(3400);
      caption('Questions stay with the deal');
      hl(card('Comments'));
      await sleep(3200);
      caption('Every change is logged');
      hl(card('Change history'));
      await sleep(3200);
      if (hud && hud.parentNode) { hud.parentNode.removeChild(hud); hud = null; }
    } },
    { role: 'dev', path: /^\/Development\/?$/, url: '/Development', run: async function () {
      setPhase(4);
      caption('Now Development takes over');
      hl(card('Open deals'));
      await sleep(3600);
      caption('What to build, and when it is due');
      hl(card('Expected deliveries'));
      await sleep(3800);
    } },
    { role: 'dev', path: /^\/Statistics/, url: '/Statistics', run: async function () {
      setPhase(4);
      caption('How much has to be built? Numbers, not guesses.');
      hl($('.content'));
      await sleep(4400);
    } },
    { role: 'dev', path: /^\/ModuleLibrary/, url: '/ModuleLibrary', run: async function () {
      setPhase(4);
      caption('Reuse beats rebuilding: the module library');
      hl($('.content'));
      await sleep(4400);
      hl(null);
      confetti();
      caption('Sales promises. Development builds. Now they talk first.');
      await sleep(3800);
      caption('Touch the screen to try it yourself!');
      await sleep(3800);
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
    var at = AUTO_TO_STEP[state.auto.i] || 0;
    state = { on: true, i: at, manual: true, light: state.light };
    save(state);
    cleanAuto();
    show();
  }

  ['pointerdown', 'keydown', 'touchstart', 'wheel'].forEach(function (name) {
    window.addEventListener(name, function (event) {
      if (event.isTrusted && autoOn && state.auto && !(event.target && event.target.closest && event.target.closest('[data-keep]'))) { takeOver(); }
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
      if (onLogin) { clearUi(); cleanAuto(); autoRun(); } else { logout().then(function () { go('/'); }); }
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
