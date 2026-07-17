/**
 * Sneat dashboard — Blazor module build
 */

import { Helpers } from '/_content/Portfolio.Admin/js/helpers.js';
import { Menu } from '/_content/Portfolio.Admin/js/menu.js';

// menu.js and helpers.js reference these off window internally
window.Helpers = Helpers;
window.Menu = Menu;

const base = '/_content/Portfolio.Admin/assets';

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

    await loadScript(`${base}/vendor/libs/jquery/jquery.js`);
    await loadScript(`${base}/vendor/libs/popper/popper.js`);
    await loadScript(`${base}/vendor/js/bootstrap.js`);
    // must load before `new Menu(...)` — Menu's constructor reads window.PerfectScrollbar
    await loadScript(`${base}/vendor/libs/perfect-scrollbar/perfect-scrollbar.js`);
    await loadScript(`${base}/vendor/libs/apex-charts/apexcharts.js`);

    vendorsLoaded = true;
}

// ---- state ----
let menuInstance = null;
let tooltips = [];
let listenersBound = false;

// ---------------------------------------------------
// Delegated listeners — bound once
// ---------------------------------------------------

function bindListeners() {
    if (listenersBound) return;
    listenersBound = true;

    document.addEventListener('click', function (e) {
        if (e.target.closest('.layout-menu-toggle')) {
            e.preventDefault();
            Helpers.toggleCollapsed();
        }
    });

    document.addEventListener('show.bs.collapse', function (e) {
        e.target.closest('.accordion-item')?.classList.add('active');
    }, true);

    document.addEventListener('hide.bs.collapse', function (e) {
        e.target.closest('.accordion-item')?.classList.remove('active');
    }, true);
}

// ---------------------------------------------------
// Per-render init
// ---------------------------------------------------

function initMenu() {
    const el = document.getElementById('layout-menu');
    if (!el) return;

    menuInstance = new Menu(el, {
        orientation: 'vertical',
        closeChildren: false
    });

    Helpers.scrollToActive(false);
    Helpers.mainMenu = menuInstance;
}

function initMenuHoverToggle() {
    const menuEl = document.getElementById('layout-menu');
    if (!menuEl) return;

    let timeout = null;

    menuEl.onmouseenter = function () {
        const delay = Helpers.isSmallScreen() ? 0 : 300;
        timeout = setTimeout(() => {
            if (!Helpers.isSmallScreen()) {
                document.querySelector('.layout-menu-toggle')?.classList.add('d-block');
            }
        }, delay);
    };

    menuEl.onmouseleave = function () {
        document.querySelector('.layout-menu-toggle')?.classList.remove('d-block');
        clearTimeout(timeout);
    };
}

function initMenuScrollShadow() {
    const container = document.getElementsByClassName('menu-inner');
    const shadow = document.getElementsByClassName('menu-inner-shadow')[0];
    if (container.length === 0 || !shadow) return;

    container[0].addEventListener('ps-scroll-y', function () {
        shadow.style.display = this.querySelector('.ps__thumb-y')?.offsetTop
            ? 'block' : 'none';
    });
}

function initTooltips() {
    if (!window.bootstrap) return;
    document.querySelectorAll('[data-bs-toggle="tooltip"]').forEach(el => {
        tooltips.push(new bootstrap.Tooltip(el));
    });
}

function adminDestroy() {
    tooltips.forEach(t => t.dispose());
    tooltips = [];

    menuInstance?.destroy();
    menuInstance = null;
}

function adminInit() {
    adminDestroy();

    initMenu();
    initMenuHoverToggle();
    initMenuScrollShadow();
    initTooltips();

    // helpers.js wires update() to DOMContentLoaded, which fires before Blazor renders — call it ourselves
    Helpers.update();
    Helpers.setAutoUpdate(true);
    Helpers.initPasswordToggle();
    Helpers.initSpeechToText();

    if (!Helpers.isSmallScreen()) {
        Helpers.setCollapsed(true, false);
    }
}

// ---- exports for AdminLayout ----

export async function init() {
    await loadVendors();
    bindListeners();
    adminInit();
}

export function run() {
    adminInit();
}

export function dispose() {
    adminDestroy();
    Helpers.setAutoUpdate(false);
}