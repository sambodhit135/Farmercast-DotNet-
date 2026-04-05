/**
 * FarmerCast — Main application entry point.
 * Orchestrates language selection, crop selection, location, advisories, calendar, and SMS.
 */

import { setLanguage, t, applyTranslations, currentLang } from './i18n.js';
import { fetchAdvisories, renderAllAdvisories }            from './advisory.js';
import { fetchCalendar, renderCalendar }                   from './calendar.js';

// ── Configuration ────────────────────────────────────────────────────────────
const API_BASE = '';   // Same origin — served by ASP.NET static files

// ── State ────────────────────────────────────────────────────────────────────
let selectedCropId = 1;
let currentLat = null;
let currentLon = null;

// ── Bootstrap ────────────────────────────────────────────────────────────────
(async () => {
  const savedLang = localStorage.getItem('fc_lang') ?? 'en';
  await setLanguage(savedLang);
  highlightLangBtn(savedLang);
  bindEvents();
  registerServiceWorker();
})();

// ── Event bindings ────────────────────────────────────────────────────────────
function bindEvents() {
  // Language toggle
  document.querySelectorAll('.lang-btn').forEach(btn => {
    btn.addEventListener('click', async () => {
      const lang = btn.dataset.lang;
      await setLanguage(lang);
      highlightLangBtn(lang);
      // Re-render advisories in new language if data is loaded
      if (currentLat !== null) triggerFetch();
    });
  });

  // Crop selector
  document.querySelectorAll('.crop-btn').forEach(btn => {
    btn.addEventListener('click', () => {
      document.querySelectorAll('.crop-btn').forEach(b => b.classList.remove('crop-btn--active'));
      btn.classList.add('crop-btn--active');
      selectedCropId = Number(btn.dataset.cropId);
      if (currentLat !== null) triggerFetch();
    });
  });

  // GPS location
  document.getElementById('btn-gps')?.addEventListener('click', () => {
    if (!navigator.geolocation) {
      showError(t('error.location'));
      return;
    }
    navigator.geolocation.getCurrentPosition(
      pos => {
        currentLat = pos.coords.latitude;
        currentLon = pos.coords.longitude;
        document.getElementById('input-lat').value = currentLat.toFixed(4);
        document.getElementById('input-lon').value = currentLon.toFixed(4);
        triggerFetch();
      },
      () => showError(t('error.location'))
    );
  });

  // Manual fetch button
  document.getElementById('btn-get-advisory')?.addEventListener('click', () => {
    const lat = parseFloat(document.getElementById('input-lat').value);
    const lon = parseFloat(document.getElementById('input-lon').value);
    if (isNaN(lat) || isNaN(lon)) {
      showError('Please enter valid latitude and longitude.');
      return;
    }
    currentLat = lat;
    currentLon = lon;
    triggerFetch();
  });

  // SMS form
  document.getElementById('sms-form')?.addEventListener('submit', async e => {
    e.preventDefault();
    await registerForSms();
  });

  // SMS section toggle
  document.getElementById('btn-sms-toggle')?.addEventListener('click', () => {
    const section = document.getElementById('sms-section');
    if (section) section.hidden = !section.hidden;
  });
}

// ── Core fetch + render ───────────────────────────────────────────────────────
async function triggerFetch() {
  showLoading(true);
  clearError();

  try {
    const [advisories, calendar] = await Promise.all([
      fetchAdvisories(selectedCropId, currentLat, currentLon, API_BASE),
      fetchCalendar(selectedCropId, currentLat, currentLon, API_BASE)
    ]);

    renderAllAdvisories(advisories);
    renderCalendar(calendar);

    // Soil moisture from first day
    const soilMoisture = calendar[0]?.estimatedSoilMoisture ?? 0;
    renderSoilMoisture(soilMoisture);

    document.getElementById('results-section').hidden = false;
  } catch (err) {
    console.error(err);
    showError(t('error.fetch'));
  } finally {
    showLoading(false);
  }
}

// ── UI helpers ────────────────────────────────────────────────────────────────
function showLoading(on) {
  const spinner = document.getElementById('loading-spinner');
  if (spinner) spinner.hidden = !on;
}

function showError(msg) {
  const el = document.getElementById('error-banner');
  if (el) { el.textContent = msg; el.hidden = false; }
}

function clearError() {
  const el = document.getElementById('error-banner');
  if (el) { el.textContent = ''; el.hidden = true; }
}

function highlightLangBtn(lang) {
  document.querySelectorAll('.lang-btn').forEach(btn =>
    btn.classList.toggle('lang-btn--active', btn.dataset.lang === lang)
  );
}

function renderSoilMoisture(pct) {
  const bar    = document.getElementById('soil-bar');
  const label  = document.getElementById('soil-label');
  const clamped = Math.max(0, Math.min(100, pct));
  if (bar)   bar.style.width = `${clamped}%`;
  if (label) label.textContent = `${Math.round(clamped)}%`;
}

// ── SMS registration ──────────────────────────────────────────────────────────
async function registerForSms() {
  const name  = document.getElementById('sms-name')?.value?.trim();
  const phone = document.getElementById('sms-phone')?.value?.trim();
  const lang  = document.getElementById('sms-lang')?.value ?? currentLang();

  if (!name || !phone || currentLat === null) {
    showError('Please fill all fields and load your location first.');
    return;
  }

  try {
    const res = await fetch(`${API_BASE}/api/farmer`, {
      method: 'POST',
      headers: { 'Content-Type': 'application/json' },
      body: JSON.stringify({
        name, phone,
        cropId: selectedCropId,
        latitude: currentLat,
        longitude: currentLon,
        preferredLanguage: lang
      })
    });
    if (!res.ok) throw new Error('Registration failed');
    document.getElementById('sms-success').hidden = false;
    document.getElementById('sms-form').reset();
  } catch (err) {
    showError('SMS registration failed. Please try again.');
  }
}

// ── Service Worker ────────────────────────────────────────────────────────────
function registerServiceWorker() {
  if ('serviceWorker' in navigator) {
    navigator.serviceWorker.register('/sw.js')
      .then(() => console.log('[SW] Registered'))
      .catch(err => console.warn('[SW] Registration failed', err));
  }
}
