/**
 * FarmerCast i18n — loads locale JSON files and applies translations to the DOM.
 */

let _locale = {};
let _currentLang = 'en';

/**
 * Fetches and stores the locale JSON for the given language code.
 * @param {string} lang - Language code: 'en', 'hi', or 'mr'.
 */
export async function loadLocale(lang) {
  try {
    const res = await fetch(`/locales/${lang}.json`);
    if (!res.ok) throw new Error(`Locale ${lang} not found`);
    _locale = await res.json();
    _currentLang = lang;
  } catch (err) {
    console.error('[i18n] Failed to load locale:', err);
  }
}

/**
 * Returns the translated string for the given key.
 * Falls back to the key itself if not found.
 * @param {string} key - Locale key (e.g. 'crop.wheat').
 * @returns {string}
 */
export function t(key) {
  return _locale[key] ?? key;
}

/**
 * Sets the active language, loads its locale, and updates all data-i18n elements.
 * @param {string} lang - Language code.
 */
export async function setLanguage(lang) {
  await loadLocale(lang);
  applyTranslations();
  document.documentElement.lang = lang;
  localStorage.setItem('fc_lang', lang);
}

/**
 * Applies translations to every element carrying a [data-i18n] attribute.
 */
export function applyTranslations() {
  document.querySelectorAll('[data-i18n]').forEach(el => {
    const key = el.dataset.i18n;
    el.textContent = t(key);
  });
  document.querySelectorAll('[data-i18n-placeholder]').forEach(el => {
    el.placeholder = t(el.dataset.i18nPlaceholder);
  });
}

/** Returns the currently active language code. */
export function currentLang() {
  return _currentLang;
}
