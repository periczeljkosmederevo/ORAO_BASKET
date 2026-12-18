/* ORAO BASKET - Uputstvo | Shared Client-Side Logic (offline, zero dependencies) */
(function () {
  const VALID_LANGS = ['sr-latn', 'sr-cyrl', 'en'];
  const PAGE_ORDER = [
    { file: 'index.html', id: 'overview', titles: { 'sr-latn': 'Početna i brzi uvod', 'sr-cyrl': 'Почетна и брзи увод', en: 'Home & Quick Start' } },
    { file: 'orao-computer.html', id: 'orao-computer', titles: { 'sr-latn': 'O računaru ORAO', 'sr-cyrl': 'О рачунару ORAO', en: 'About the ORAO Computer' } },
    { file: 'assembler.html', id: 'assembler', titles: { 'sr-latn': 'MOS 6502 Asembler', 'sr-cyrl': 'MOS 6502 Асемблер', en: 'MOS 6502 Assembler' } },
    { file: 'basic.html', id: 'basic', titles: { 'sr-latn': 'BASIC Editor', 'sr-cyrl': 'BASIC Едитор', en: 'BASIC Editor' } },
    { file: 'image-importer.html', id: 'image-importer', titles: { 'sr-latn': 'Uvoz slike', 'sr-cyrl': 'Увоз слике', en: 'Image Importer' } },
    { file: 'sprites.html', id: 'sprites', titles: { 'sr-latn': 'Dizajner sprajtova', 'sr-cyrl': 'Дизајнер спрајтова', en: 'Sprite Designer' } },
    { file: 'fonts.html', id: 'fonts', titles: { 'sr-latn': 'Dizajner fonta', 'sr-cyrl': 'Дизајнер фонта', en: 'Font Designer' } },
    { file: 'emulator.html', id: 'emulator', titles: { 'sr-latn': 'Ugrađeni ORAO Emulator', 'sr-cyrl': 'Уграђени ORAO Емулатор', en: 'Built-in ORAO Emulator' } },
    { file: 'standalone-emulators.html', id: 'standalone-emulators', titles: { 'sr-latn': 'Samostalni emulatori', 'sr-cyrl': 'Самостални емулатори', en: 'Standalone Emulators' } },
    { file: 'external-tools.html', id: 'external-tools', titles: { 'sr-latn': 'OraoWavCreator i alati', 'sr-cyrl': 'OraoWavCreator и алати', en: 'OraoWavCreator & Tools' } },
    { file: 'reference.html', id: 'reference', titles: { 'sr-latn': 'Referenca i FAQ', 'sr-cyrl': 'Референца и FAQ', en: 'Reference & FAQ' } }
  ];

  const SEARCH_INDEX = [
    { file: 'index.html', kw: 'uvod instalacija folder struktura net 10 f1 help quick start pocetak' },
    { file: 'orao-computer.html', kw: 'orao 102 103 pel varazdin miroslav kocijan istorija 6502 1 mhz 32kb ram 16kb rom 256x256 kasetofon' },
    { file: 'assembler.html', kw: 'assembler asembler disasembler heksdamp hexdump 6502 start address data end data label lda jsr rts e762 tap wav emulator' },
    { file: 'basic.html', kw: 'basic bejzik osnovni finalni dokument numeracija labela kompresija duzina linije 72 yuscii orao temp sintaksa parser' },
    { file: 'image-importer.html', kw: 'slika image importer bmp png jpg 1bpp 255x255 monohrom dithering floyd steinberg msbo lsbo 32-w 6000 byte line array' },
    { file: 'sprites.html', kw: 'sprite sprajt 16x16 move smove crtanje kopiranje okretanje izvoz' },
    { file: 'fonts.html', kw: 'font slovo letter designer 3 seta 32 karaktera velika mala specijalni znaci' },
    { file: 'emulator.html', kw: 'emulator kasetofon tap wav zvuk beeper turbo rom cpu brzina dmem lmem orao dmp reset monitor floppy printer' },
    { file: 'standalone-emulators.html', kw: 'oraoemulator.exe oraoemu.exe oraoemulator.ini oraoemu.zip oraoemu15.zip josip perusanec bas12 bas13 crt12 crt13' },
    { file: 'external-tools.html', kw: 'oraowavcreator makewav.exe wav pravi orao kasetofon audio kabl lmem load' },
    { file: 'reference.html', kw: 'memorijska mapa yuscii tabela precice f1 faq greske e762 e75f 6000 7fff' }
  ];

  function parseHash() {
    const raw = (location.hash || '').replace(/^#/, '');
    if (!raw) return {};
    const parts = raw.split('/');
    const lang = VALID_LANGS.includes(parts[0]) ? parts[0] : null;
    const section = parts.length > 1 ? parts[1] : null;
    return { lang, section };
  }

  function getSavedLang() {
    const h = parseHash();
    if (h.lang) return h.lang;
    try {
      const saved = localStorage.getItem('orao_manual_lang');
      if (VALID_LANGS.includes(saved)) return saved;
    } catch (_) {}
    return 'sr-latn';
  }

  function setLang(lang) {
    if (!VALID_LANGS.includes(lang)) lang = 'sr-latn';
    document.documentElement.setAttribute('data-active-lang', lang);
    document.documentElement.setAttribute('lang', lang === 'en' ? 'en' : 'sr');
    try { localStorage.setItem('orao_manual_lang', lang); } catch (_) {}
    document.querySelectorAll('.lang-btn').forEach(btn => {
      btn.classList.toggle('active', btn.dataset.setLang === lang);
    });
    const searchInput = document.getElementById('searchInput');
    if (searchInput) {
      searchInput.placeholder = lang === 'sr-cyrl'
        ? 'Претражи упутство...'
        : (lang === 'en' ? 'Search manual...' : 'Pretraži uputstvo...');
    }
    const baseHash = parseHash();
    if (baseHash.lang !== lang) {
      const nextHash = baseHash.section ? `#${lang}/${baseHash.section}` : `#${lang}`;
      history.replaceState(null, '', nextHash);
    }
  }

  function getSavedTheme() {
    try { return localStorage.getItem('orao_manual_theme') || 'dark'; } catch (_) { return 'dark'; }
  }

  function setTheme(theme) {
    document.documentElement.setAttribute('data-theme', theme);
    try { localStorage.setItem('orao_manual_theme', theme); } catch (_) {}
    const btn = document.getElementById('themeToggle');
    if (btn) btn.textContent = theme === 'light' ? '🌙' : '☀️';
  }

  function initCopyButtons() {
    document.querySelectorAll('.copy-btn').forEach(btn => {
      btn.addEventListener('click', () => {
        const pre = btn.closest('.code-block').querySelector('pre');
        if (!pre) return;
        const text = pre.innerText;
        const done = () => {
          const old = btn.textContent;
          const lang = document.documentElement.getAttribute('data-active-lang') || 'sr-latn';
          btn.textContent = lang === 'sr-cyrl' ? 'Копирано!' : (lang === 'en' ? 'Copied!' : 'Kopirano!');
          setTimeout(() => { btn.textContent = old; }, 1400);
        };
        if (navigator.clipboard && navigator.clipboard.writeText) {
          navigator.clipboard.writeText(text).then(done).catch(() => {});
        } else {
          const ta = document.createElement('textarea');
          ta.value = text;
          document.body.appendChild(ta);
          ta.select();
          try { document.execCommand('copy'); done(); } catch (_) {}
          document.body.removeChild(ta);
        }
      });
    });
  }

  function initLightbox() {
    let lb = document.getElementById('lightbox');
    if (!lb) {
      lb = document.createElement('div');
      lb.id = 'lightbox';
      lb.className = 'lightbox';
      lb.innerHTML = '<img src="" alt=""><p></p>';
      document.body.appendChild(lb);
    }
    const lbImg = lb.querySelector('img');
    const lbCap = lb.querySelector('p');
    document.querySelectorAll('figure.shot img').forEach(img => {
      img.addEventListener('click', () => {
        lbImg.src = img.src;
        lbImg.alt = img.alt;
        const fig = img.closest('figure');
        const capEl = fig ? fig.querySelector('figcaption [data-lang="' + (document.documentElement.getAttribute('data-active-lang') || 'sr-latn') + '"], figcaption') : null;
        lbCap.textContent = capEl ? capEl.textContent.trim() : img.alt;
        lb.classList.add('open');
      });
    });
    lb.addEventListener('click', () => lb.classList.remove('open'));
    document.addEventListener('keydown', e => {
      if (e.key === 'Escape') lb.classList.remove('open');
    });
  }

  function initSearch() {
    const input = document.getElementById('searchInput');
    const box = document.getElementById('searchResults');
    if (!input || !box) return;
    input.addEventListener('input', () => {
      const q = input.value.trim().toLowerCase();
      if (!q) { box.classList.remove('open'); box.innerHTML = ''; return; }
      const lang = document.documentElement.getAttribute('data-active-lang') || 'sr-latn';
      const matches = PAGE_ORDER.filter(p => {
        const idx = SEARCH_INDEX.find(s => s.file === p.file);
        const titleStr = (p.titles['sr-latn'] + ' ' + p.titles['sr-cyrl'] + ' ' + p.titles.en).toLowerCase();
        return titleStr.includes(q) || (idx && idx.kw.includes(q));
      });
      if (!matches.length) {
        const empty = lang === 'sr-cyrl' ? 'Нема резултата' : (lang === 'en' ? 'No results found' : 'Nema rezultata');
        box.innerHTML = `<div class="search-item"><small>${empty}</small></div>`;
      } else {
        box.innerHTML = matches.map(p =>
          `<a class="search-item" href="${p.file}#${lang}"><strong>${p.titles[lang]}</strong><small>${p.file}</small></a>`
        ).join('');
      }
      box.classList.add('open');
    });
    document.addEventListener('click', e => {
      if (!e.target.closest('.search-wrap')) box.classList.remove('open');
    });
  }

  function maybeRedirectFromIndex() {
    const h = parseHash();
    const curFile = (location.pathname.split('/').pop() || 'index.html').toLowerCase();
    if (curFile === 'index.html' && h.section) {
      const target = PAGE_ORDER.find(p => p.id === h.section);
      if (target && target.file !== 'index.html') {
        location.replace(`${target.file}#${h.lang || getSavedLang()}`);
      }
    }
  }

  function init() {
    setTheme(getSavedTheme());
    setLang(getSavedLang());
    maybeRedirectFromIndex();

    document.querySelectorAll('.lang-btn').forEach(btn => {
      btn.addEventListener('click', () => setLang(btn.dataset.setLang));
    });
    const themeBtn = document.getElementById('themeToggle');
    if (themeBtn) {
      themeBtn.addEventListener('click', () => {
        const cur = document.documentElement.getAttribute('data-theme') || 'dark';
        setTheme(cur === 'light' ? 'dark' : 'light');
      });
    }
    const menuBtn = document.getElementById('menuToggle');
    const sidebar = document.getElementById('sidebar');
    if (menuBtn && sidebar) {
      menuBtn.addEventListener('click', () => sidebar.classList.toggle('open'));
    }

    initCopyButtons();
    initLightbox();
    initSearch();

    window.addEventListener('hashchange', () => {
      const h = parseHash();
      if (h.lang) setLang(h.lang);
      maybeRedirectFromIndex();
    });
  }

  if (document.readyState === 'loading') {
    document.addEventListener('DOMContentLoaded', init);
  } else {
    init();
  }
})();
