const tooltip = document.getElementById('tooltip');
let hideTimeout, currentWagon = null;


/* ---------- экранирование ---------- */
const esc = str => str.replace(/[&<>"']/g, m => ({ '&': '&amp;', '<': '&lt;', '>': '&gt;', '"': '&quot;', "'": '&#39;' }[m]));

/* ---------- делегирование ---------- */
document.querySelectorAll('.wagons-container').forEach(cnt => {
    cnt.addEventListener('mouseover', e => {
        const wrap = e.target.closest('.wagon-wrapper');
        if (wrap) onWagonEnter({ currentTarget: wrap });
    });
    cnt.addEventListener('mouseout', e => {
        const wrap = e.target.closest('.wagon-wrapper');
        if (wrap && !wrap.contains(e.relatedTarget))
            onWagonLeave({ currentTarget: wrap });
    });
});

function onWagonEnter(ev) {
    clearTimeout(hideTimeout);
    const wrap = ev.currentTarget;
    const wagon = wrap.querySelector('.wagon');
    if (currentWagon === wagon) return;
    currentWagon = wagon;

    const num = esc(wagon.dataset.number || 'Неизвестно');
    const prod = esc(wagon.dataset.productfull || wagon.dataset.product || 'Неизвестно');
    const fr = esc(wagon.dataset.fromunder || 'Неизвестно');
    const mod = esc(wagon.dataset.model || 'Неизвестно');
    const load = esc(wagon.dataset.loadcapacity || 'Неизвестно');
    const rh = esc(wagon.dataset.rh || '');

    let fuelClass = 'fuel-oil';
    if (prod.toLowerCase().includes('бензин')) fuelClass = 'fuel-gasoline';
    else if (prod.toLowerCase().includes('диз')) fuelClass = 'fuel-diesel';
    else if (prod.toLowerCase().includes('маз')) fuelClass = 'fuel-mazut';
    else if (prod.toLowerCase().includes('кер')) fuelClass = 'fuel-kerosene';

    tooltip.className = `tooltip ${fuelClass}`;
    tooltip.innerHTML = `
        <div style="text-align:center;margin-bottom:16px">
            <strong style="font-size:20px;color:var(--accent)">🚂 Вагон №${num}</strong>
        </div>
        <div style="background:linear-gradient(90deg,rgba(255,215,0,.1),transparent);padding:12px;border-radius:8px;margin-bottom:12px">
            <strong style="color:var(--gold-dark)">🛢️ Продукт:</strong><br>
            <span style="font-size:18px;font-weight:600">${prod}</span>
        </div>
        <div style="display:grid;grid-template-columns:1fr 1fr;gap:12px;margin-bottom:12px">
            <div><strong style="color:var(--accent)">📦 Из-под:</strong><br><span>${fr}</span></div>
            <div><strong style="color:var(--accent)">🔧 Модель:</strong><br><span>${mod}</span></div>
        </div>
        <div style="text-align:center;padding:8px;background:linear-gradient(90deg,rgba(44,160,108,.1),transparent);border-radius:6px">
            <strong style="color:var(--ok)">⚖️ Грузоподъёмность:</strong> <span style="font-size:18px;font-weight:700">${load} т</span>
        </div>
        ${rh ? `<div style="margin-top:12px;padding:12px;background:linear-gradient(90deg,rgba(198,40,40,.1),transparent);border-radius:8px;border-left:4px solid var(--warn)"><strong style="color:var(--warn)">⚠️ Неисправность:</strong><br><span style="color:var(--warn);font-weight:600">${rh}</span></div>` : ''}
    `;
    positionTooltip(wrap);
    tooltip.classList.add('show');
}

function onWagonLeave() {
    currentWagon = null;
    hideTimeout = setTimeout(() => tooltip.classList.remove('show'), 150);
}

function positionTooltip(el) {
    const r = el.getBoundingClientRect();
    const ttH = tooltip.offsetHeight;
    const margin = 16;                       // отступ от вагона
    let y = r.top - ttH - margin;     // пробуем сверху
    const arrow = y < margin ? 'arrow-up'   // не хватает места – снизу
        : 'arrow-down';

    if (arrow === 'arrow-up') y = r.bottom + margin;

    let x = r.left + r.width / 2 - tooltip.offsetWidth / 2;
    const vw = window.innerWidth;
    if (x < 10) x = 10;
    if (x + tooltip.offsetWidth > vw - 10) x = vw - tooltip.offsetWidth - 10;

    tooltip.classList.remove('arrow-up', 'arrow-down');
    tooltip.classList.add(arrow);
    tooltip.style.left = x + 'px';
    tooltip.style.top = y + 'px';
}

/* ---------- переключатель темы ---------- */
function toggleTheme() {
    const body = document.body;
    const cur = body.dataset.theme || 'light';
    const next = cur === 'light' ? 'dark' : 'light';
    body.dataset.theme = next;
    document.querySelector('.theme-toggle').textContent = next === 'light' ? '🌙' : '☀️';
}

/* ---------- throttle на скролл/ресайз ---------- */
function throttle(fn, wait) {
    let t = 0;
    return function (...a) {
        const now = performance.now();
        if (now - t > wait) { t = now; fn.apply(this, a); }
    };
}
/* ---------- электронные часы ---------- */
const clock = document.getElementById('updateClock');
const indicator = document.getElementById('updateIndicator');

function pad(n) { return n.toString().padStart(2, '0'); }

function updateClock() {
    const now = new Date();
    clock.textContent = `${pad(now.getHours())}:${pad(now.getMinutes())}`;
}
updateClock();
setInterval(updateClock, 1000);

/* ---------- авто-обновление данных ---------- */
const UPDATE_INTERVAL = 10_000; // 60-1 минута
let lastUpdateTime = new Date();

async function fetchUpdate() {
    try {
        const response = await fetch('/Update', { method: 'GET' });
        if (!response.ok) throw new Error('network');
        const data = await response.json(); // [{number:8,wagons:[...]}, ...]
        renderUpdate(data);
        lastUpdateTime = new Date();
    } catch (e) {
        console.warn('Обновление не удалось', e);
    }
}

function renderUpdate(tracks) {
    tracks.forEach(track => {
        const row = document.querySelector(`.track-row.t${track.number}`);
        if (!row) return;

        /* 1. обновляем статус-блоки */
        const lastField = track.lastField || '';
        row.querySelectorAll('.status-item').forEach(item => {
            item.classList.toggle('last-filled', item.dataset.label === lastField);
        });

        /* 2. перерисовываем вагоны – картинка БЕЗ ИЗМЕНЕНИЯ пути */
        const container = row.querySelector('.wagons-container');
        if (container) {
            container.innerHTML = ''; // очищаем
            const imgUrl = '/img/tank'; // ← один раз формируем URL
            track.wagons.forEach(w => {
                const card = document.createElement('div');
                card.className = 'wagon-wrapper';
                card.innerHTML = `
                    <div class="wagon ${w.rhNumber ? 'damaged' : 'healthy'}"
                         data-number="${w.number}"
                         data-product="${w.product}"
                         data-productfull="${w.productFullName}"
                         data-fromunder="${w.fromUnder}"
                         data-model="${w.model}"
                         data-loadcapacity="${w.loadCapacity}"
                         data-rh="${w.rhNumber || ''}">
                        <div class="wagon-fuel">${w.product}</div>
                       <picture class="wagon-img">
            <img src="${imgUrl}" width="80" height="50"
                 role="presentation" alt="Цистерна">
        </picture>
                        <div class="wagon-number">${w.number}</div>
                        <div class="wagon-category">${w.category}</div>
                        ${w.rhNumber ? `<div class="wagon-fault">Неисправность: ${w.rhNumber}</div>` : ''}
                    </div>`;
                container.appendChild(card);
            });
        }
    });

    blinkUpdate();
}

function blinkUpdate() {
    indicator.style.animation = 'none';
    setTimeout(() => indicator.style.animation = 'pulse 1.5s infinite', 10);
}

/* ---------- первое обновление и таймер ---------- */
document.addEventListener('DOMContentLoaded', fetchUpdate);
setInterval(fetchUpdate, UPDATE_INTERVAL);

/* ---------- throttle на скролл/ресайз ---------- */
function throttle(fn, wait) {
    let t = 0;
    return function (...a) {
        const now = performance.now();
        if (now - t > wait) { t = now; fn.apply(this, a); }
    };
}
window.addEventListener('scroll', throttle(() => tooltip.classList.remove('show'), 150), { passive: true });
window.addEventListener('resize', throttle(() => tooltip.classList.remove('show'), 150), { passive: true });
