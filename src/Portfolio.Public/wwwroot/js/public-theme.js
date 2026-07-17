/**
* Style template — Blazor module build
*/
console.log('[public-theme] module imported');
const base = '/_content/Portfolio.Public/assets/vendor';

function loadScript(src) {
    return new Promise((resolve, reject) => {
        if (document.querySelector(`script[src="${src}"]`)) return resolve();
        const s = document.createElement('script');
        s.src = src;
        s.onload = resolve;
        s.onerror = () => reject(new Error(`Failed to load ${src}`));
        document.head.appendChild(s);
    });
}

let vendorsLoaded = false;

async function loadVendors() {
    if (vendorsLoaded) return;
    await loadScript(`${base}/bootstrap/js/bootstrap.bundle.min.js`);
    await loadScript(`${base}/aos/aos.js`);
    await loadScript(`${base}/purecounter/purecounter_vanilla.js`);
    await loadScript(`${base}/typed.js/typed.umd.js`);
    await loadScript(`${base}/waypoints/noframework.waypoints.js`);
    await loadScript(`${base}/glightbox/js/glightbox.min.js`);
    await loadScript(`${base}/imagesloaded/imagesloaded.pkgd.min.js`);
    await loadScript(`${base}/isotope-layout/isotope.pkgd.min.js`);
    await loadScript(`${base}/swiper/swiper-bundle.min.js`);
    vendorsLoaded = true;
}

// ---- state we clean up between navigations ----
let swipers = [];
let isotopes = [];
let waypoints = [];
let typedInstance = null;
let lightbox = null;

let listenersBound = false;

// ---------------------------------------------------
// Document-level listeners: bound ONCE, delegated.
// ---------------------------------------------------

function toggleScrolled() {
    const body = document.querySelector('body');
    const header = document.querySelector('#header');
    if (!header) return;
    if (!header.classList.contains('scroll-up-sticky') &&
        !header.classList.contains('sticky-top') &&
        !header.classList.contains('fixed-top')) return;
    window.scrollY > 100 ? body.classList.add('scrolled') : body.classList.remove('scrolled');
}

function toggleScrollTop() {
    const scrollTop = document.querySelector('.scroll-top');
    if (!scrollTop) return;
    window.scrollY > 100 ? scrollTop.classList.add('active') : scrollTop.classList.remove('active');
}

function navmenuScrollspy() {
    document.querySelectorAll('.navmenu a').forEach(link => {
        if (!link.hash) return;
        const section = document.querySelector(link.hash);
        if (!section) return;
        const position = window.scrollY + 200;
        if (position >= section.offsetTop && position <= (section.offsetTop + section.offsetHeight)) {
            document.querySelectorAll('.navmenu a.active').forEach(l => l.classList.remove('active'));
            link.classList.add('active');
        } else {
            link.classList.remove('active');
        }
    });
}

function onScroll() {
    toggleScrolled();
    toggleScrollTop();
    navmenuScrollspy();
}

function mobileNavToggle() {
    const btn = document.querySelector('.mobile-nav-toggle');
    if (!btn) return;
    document.querySelector('body').classList.toggle('mobile-nav-active');
    btn.classList.toggle('bi-list');
    btn.classList.toggle('bi-x');
}

function bindListeners() {
    if (listenersBound) return;   // guard: bind exactly once for the app's lifetime
    listenersBound = true;

    document.addEventListener('scroll', onScroll);

    document.addEventListener('click', function (e) {
        if (e.target.closest('.scroll-top')) {
            e.preventDefault();
            window.scrollTo({ top: 0, behavior: 'smooth' });
            return;
        }
        if (e.target.closest('.mobile-nav-toggle')) {
            mobileNavToggle();
            return;
        }
        const toggle = e.target.closest('.navmenu .toggle-dropdown');
        if (toggle) {
            e.preventDefault();
            toggle.parentNode.classList.toggle('active');
            toggle.parentNode.nextElementSibling.classList.toggle('dropdown-active');
            e.stopImmediatePropagation();
            return;
        }
        if (e.target.closest('#navmenu a') && document.querySelector('.mobile-nav-active')) {
            mobileNavToggle();
            return;
        }
        const faq = e.target.closest('.faq-item h3, .faq-item .faq-toggle, .faq-item .faq-header');
        if (faq) {
            faq.parentNode.classList.toggle('faq-active');
        }
    });
}

// ---------------------------------------------------
// Per-page init / destroy
// ---------------------------------------------------

function initAOS() {
    AOS.init({ duration: 600, easing: 'ease-in-out', once: true, mirror: false });
}

function initTyped() {
    const el = document.querySelector('.typed');
    if (!el) return;
    const strings = el.getAttribute('data-typed-items').split(',');
    typedInstance = new Typed('.typed', {
        strings, loop: true, typeSpeed: 100, backSpeed: 50, backDelay: 2000
    });
}

function initSkills() {
    document.querySelectorAll('.skills-animation').forEach(item => {
        waypoints.push(new Waypoint({
            element: item,
            offset: '80%',
            handler: function () {
                item.querySelectorAll('.progress .progress-bar').forEach(el => {
                    el.style.width = el.getAttribute('aria-valuenow') + '%';
                });
            }
        }));
    });
}

function initLightbox() {
    if (!document.querySelector('.glightbox')) return;
    lightbox = GLightbox({ selector: '.glightbox' });
}

function initIsotope() {
    document.querySelectorAll('.isotope-layout').forEach(function (isotopeItem) {
        const layout = isotopeItem.getAttribute('data-layout') ?? 'masonry';
        const filter = isotopeItem.getAttribute('data-default-filter') ?? '*';
        const sort = isotopeItem.getAttribute('data-sort') ?? 'original-order';
        const container = isotopeItem.querySelector('.isotope-container');
        if (!container) return;

        let instance;
        imagesLoaded(container, function () {
            instance = new Isotope(container, {
                itemSelector: '.isotope-item',
                layoutMode: layout,
                filter: filter,
                sortBy: sort
            });
            isotopes.push(instance);
        });

        isotopeItem.querySelectorAll('.isotope-filters li').forEach(function (btn) {
            btn.addEventListener('click', function () {
                isotopeItem.querySelector('.isotope-filters .filter-active')?.classList.remove('filter-active');
                this.classList.add('filter-active');
                instance?.arrange({ filter: this.getAttribute('data-filter') });
                initAOS();
            }, false);
        });
    });
}

function initSwiper() {
    document.querySelectorAll(".init-swiper").forEach(function (el) {
        if (el.swiper) return;
        const cfgEl = el.querySelector(".swiper-config");
        if (!cfgEl) return;
        const config = JSON.parse(cfgEl.innerHTML.trim());
        swipers.push(new Swiper(el, config));
    });
}

function initCounters() {
    if (!document.querySelector('[data-purecounter-end]')) return;
    new PureCounter();
}

function scrollToHash() {
    if (!window.location.hash) return;
    const section = document.querySelector(window.location.hash);
    if (!section) return;
    setTimeout(() => {
        const margin = parseInt(getComputedStyle(section).scrollMarginTop) || 0;
        window.scrollTo({ top: section.offsetTop - margin, behavior: 'smooth' });
    }, 100);
}

function themeDestroy() {
    swipers.forEach(s => s.destroy(true, true));
    swipers = [];
    isotopes.forEach(i => i.destroy());
    isotopes = [];
    waypoints.forEach(w => w.destroy());
    waypoints = [];
    typedInstance?.destroy();
    typedInstance = null;
    lightbox?.destroy();
    lightbox = null;
}

function themeInit() {
    themeDestroy();

    initAOS();
    initCounters();
    initTyped();
    initSkills();
    initLightbox();
    initIsotope();
    initSwiper();

    onScroll();
    scrollToHash();
}

// ---- exports called from PublicLayout via IJSObjectReference ----

export async function init() {
    await loadVendors();
    bindListeners();
    themeInit();
}

export function run() {
    themeInit();      // re-init after SPA navigation
}

export function dispose() {
    themeDestroy();
}