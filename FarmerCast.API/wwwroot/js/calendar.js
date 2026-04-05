/**
 * FarmerCast Calendar module — 7-day horizontal scrollable planning grid.
 */

import { t, currentLang } from './i18n.js';

const STATUS_EMOJI = { SAFE: '✓', CAUTION: '⚠', AVOID: '✗' };
const STATUS_CLS   = { SAFE: 'chip--safe', CAUTION: 'chip--caution', AVOID: 'chip--avoid' };

/**
 * Fetches the 7-day calendar for the given crop and location.
 * @param {number} cropId
 * @param {number} lat
 * @param {number} lon
 * @param {string} apiBase
 * @returns {Promise<CalendarDay[]>}
 */
export async function fetchCalendar(cropId, lat, lon, apiBase) {
  const res = await fetch(`${apiBase}/api/calendar/${cropId}/${lat}/${lon}`);
  if (!res.ok) throw new Error('Calendar fetch failed');
  return res.json();
}

/**
 * Renders the calendar strip and detail drawer into #calendar-strip and #calendar-drawer.
 * @param {CalendarDay[]} days
 */
export function renderCalendar(days) {
  const strip  = document.getElementById('calendar-strip');
  const drawer = document.getElementById('calendar-drawer');
  if (!strip || !drawer) return;

  strip.innerHTML = '';
  drawer.innerHTML = '';

  days.forEach((day, index) => {
    const date     = new Date(day.date);
    const dayShort = date.toLocaleDateString('en-IN', { weekday: 'short' });
    const dateNum  = date.getDate();
    const worstStatus = worstOf(
      day.sprayAdvisory?.status,
      day.irrigateAdvisory?.status,
      day.harvestAdvisory?.status
    );
    const chipCls = STATUS_CLS[worstStatus?.toUpperCase()] ?? 'chip--safe';

    const chip = document.createElement('button');
    chip.className = `calendar-chip ${chipCls}`;
    chip.id = `chip-day-${index}`;
    chip.setAttribute('aria-expanded', 'false');
    chip.setAttribute('aria-controls', `drawer-content-${index}`);
    chip.innerHTML = `
      <span class="chip__day">${dayShort}</span>
      <span class="chip__date">${dateNum}</span>
      <span class="chip__icon">${STATUS_EMOJI[worstStatus?.toUpperCase()] ?? '✓'}</span>
      <span class="chip__temp">${Math.round(day.weather?.temperature ?? 0)}°</span>
    `;

    chip.addEventListener('click', () => toggleDrawer(index, day, days, chip));
    strip.appendChild(chip);
  });
}

function toggleDrawer(index, day, days, chip) {
  const drawer = document.getElementById('calendar-drawer');
  const allChips = document.querySelectorAll('.calendar-chip');

  // Collapse if already open
  if (drawer.dataset.openIndex === String(index)) {
    drawer.innerHTML = '';
    drawer.dataset.openIndex = '';
    chip.setAttribute('aria-expanded', 'false');
    allChips.forEach(c => c.classList.remove('chip--active'));
    return;
  }

  allChips.forEach(c => c.classList.remove('chip--active'));
  chip.classList.add('chip--active');
  chip.setAttribute('aria-expanded', 'true');
  drawer.dataset.openIndex = String(index);

  const lang = currentLang();
  const advisory = (adv) => {
    const s = adv?.status?.toUpperCase() ?? 'SAFE';
    const reason = lang === 'hi' ? adv?.reasonHindi
                 : lang === 'mr' ? adv?.reasonMarathi
                 : adv?.reasonEnglish;
    return `<span class="tag tag--${s.toLowerCase()}">${STATUS_EMOJI[s]} ${adv?.status}</span>
            <small>${reason ?? ''}</small>`;
  };

  drawer.innerHTML = `
    <div id="drawer-content-${index}" class="drawer-content" role="region">
      <div class="drawer-weather">
        <span>🌡 ${Math.round(day.weather?.temperature ?? 0)}°C</span>
        <span>💧 ${Math.round(day.weather?.humidity ?? 0)}%</span>
        <span>🌬 ${Math.round(day.weather?.windSpeedKmh ?? 0)} km/h</span>
        <span>🌧 ${Math.round(day.weather?.rainProbability ?? 0)}%</span>
      </div>
      <div class="drawer-advisories">
        <div class="drawer-row"><strong>${t('advisory.spray')}</strong>${advisory(day.sprayAdvisory)}</div>
        <div class="drawer-row"><strong>${t('advisory.irrigate')}</strong>${advisory(day.irrigateAdvisory)}</div>
        <div class="drawer-row"><strong>${t('advisory.harvest')}</strong>${advisory(day.harvestAdvisory)}</div>
      </div>
      <div class="drawer-soil">
        ${t('soil.moisture')}: <strong>${Math.round(day.estimatedSoilMoisture ?? 0)}%</strong>
      </div>
    </div>
  `;
}

// Returns the worst status among the provided ones (AVOID > CAUTION > SAFE)
function worstOf(...statuses) {
  const priority = { AVOID: 3, CAUTION: 2, SAFE: 1 };
  return statuses
    .filter(Boolean)
    .sort((a, b) => (priority[b?.toUpperCase()] ?? 0) - (priority[a?.toUpperCase()] ?? 0))[0] ?? 'SAFE';
}
