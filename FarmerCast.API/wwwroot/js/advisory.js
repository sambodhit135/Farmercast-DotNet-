/**
 * FarmerCast Advisory module — fetches advisories and renders status cards.
 */

import { t, currentLang } from './i18n.js';

const STATUS_CONFIG = {
  SAFE:    { icon: '✓', cls: 'card--safe',    labelKey: 'status.safe'    },
  CAUTION: { icon: '⚠', cls: 'card--caution', labelKey: 'status.caution' },
  AVOID:   { icon: '✗', cls: 'card--avoid',   labelKey: 'status.avoid'   }
};

/**
 * Fetches all three advisories (Spray, Irrigate, Harvest) for the given crop/location.
 * @param {number} cropId
 * @param {number} lat
 * @param {number} lon
 * @param {string} apiBase - Base URL of the API.
 * @returns {Promise<{spray, irrigate, harvest}>}
 */
export async function fetchAdvisories(cropId, lat, lon, apiBase) {
  const actions = ['spray', 'irrigate', 'harvest'];
  const requests = actions.map(action =>
    fetch(`${apiBase}/api/advisory?cropId=${cropId}&lat=${lat}&lon=${lon}&action=${action}`)
      .then(r => {
        if (!r.ok) throw new Error(`Advisory fetch failed: ${action}`);
        return r.json();
      })
  );
  const [spray, irrigate, harvest] = await Promise.all(requests);
  return { spray, irrigate, harvest };
}

/**
 * Renders an advisory card into the given container element.
 * @param {HTMLElement} container
 * @param {string} actionKey - i18n key like 'advisory.spray'
 * @param {object} advisory - Advisory DTO from API
 */
export function renderAdvisoryCard(container, actionKey, advisory) {
  const status = advisory.status?.toUpperCase() ?? 'SAFE';
  const cfg = STATUS_CONFIG[status] ?? STATUS_CONFIG.SAFE;
  const lang = currentLang();

  const reason = lang === 'hi' ? advisory.reasonHindi
               : lang === 'mr' ? advisory.reasonMarathi
               : advisory.reasonEnglish;

  container.innerHTML = `
    <div class="advisory-card ${cfg.cls}" role="region" aria-label="${t(actionKey)}">
      <div class="advisory-card__header">
        <span class="advisory-card__action">${t(actionKey)}</span>
        <span class="advisory-card__confidence">${advisory.confidencePercent}%</span>
      </div>
      <div class="advisory-card__status-icon" aria-hidden="true">${cfg.icon}</div>
      <div class="advisory-card__status-label">${t(cfg.labelKey)}</div>
      <p class="advisory-card__reason">${reason}</p>
    </div>
  `;
}

/**
 * Renders all three advisory cards into their respective containers.
 * @param {{spray, irrigate, harvest}} advisories
 */
export function renderAllAdvisories(advisories) {
  const sprayEl    = document.getElementById('card-spray');
  const irrigateEl = document.getElementById('card-irrigate');
  const harvestEl  = document.getElementById('card-harvest');

  if (sprayEl)    renderAdvisoryCard(sprayEl,    'advisory.spray',    advisories.spray);
  if (irrigateEl) renderAdvisoryCard(irrigateEl, 'advisory.irrigate', advisories.irrigate);
  if (harvestEl)  renderAdvisoryCard(harvestEl,  'advisory.harvest',  advisories.harvest);
}
