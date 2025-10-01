/* ---------- настройки ---------- */
const CLOCK_INTERVAL = 1000 * 60;       // часы обновляем раз в минуту (минуты меняются)
const UPDATE_INTERVAL = 1000 * 60 * 5;  // каждые 5 минут обновляем контейнер
const FIRST_UPDATE_DELAY = 5000;        // первая подгрузка через 5 секунд (чтобы не ждать)

/* ---------- тултип + часы (рефакторинг, логика не изменена) ---------- */

/* ---------- общие элементы / утилиты ---------- */
const tooltip = document.getElementById("tooltip");
let hideTimeout = null;
let currentWagon = null;

const _escMap = { "&": "&amp;", "<": "&lt;", ">": "&gt;", "\"": "&quot;", "'": "&#39;" };
const esc = str => String(str || "").replace(/[&<>\""]/g, m => _escMap[m]);

const pad = n => n.toString().padStart(2, "0");

/* ---------- тултип: формирование содержимого и показ ---------- */
function determineFuelClass(prod) {
    const p = String(prod || "").toLowerCase();
    if (p.includes("бензин")) return "fuel-gasoline";
    if (p.includes("диз")) return "fuel-diesel";
    if (p.includes("маз")) return "fuel-mazut";
    if (p.includes("кер")) return "fuel-kerosene";
    return "fuel-oil";
}

function buildTooltipHTML({ num, prod, fr, mod, load, rh }) {
    return `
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
        ${rh ? `<div style="margin-top:12px;padding:12px;background:linear-gradient(90deg,rgba(198,40,40,.1),transparent);border-radius:8px;border-left:4px solid var(--warn)"><strong style="color:var(--warn)">⚠️ Неисправность:</strong><br><span style="color:var(--warn);font-weight:600">${rh}</span></div>` : ""}
    `;
}

function onWagonEnter(ev) {
    clearTimeout(hideTimeout);
    const wrap = ev.currentTarget;
    const wagon = wrap.querySelector(".wagon");
    if (!wagon || currentWagon === wagon) return;

    currentWagon = wagon;

    const data = {
        num: esc(wagon.dataset.number || "Неизвестно"),
        prod: esc(wagon.dataset.productfull || wagon.dataset.product || "Неизвестно"),
        fr: esc(wagon.dataset.fromunder || "Неизвестно"),
        mod: esc(wagon.dataset.model || "Неизвестно"),
        load: esc(wagon.dataset.loadcapacity || "Неизвестно"),
        rh: esc(wagon.dataset.rh || "")
    };

    const fuelClass = determineFuelClass(data.prod);
    tooltip.className = `tooltip ${fuelClass}`;
    tooltip.innerHTML = buildTooltipHTML(data);

    positionTooltip(wrap);
    tooltip.classList.add("show");
}

function onWagonLeave() {
    currentWagon = null;
    hideTimeout = setTimeout(() => tooltip.classList.remove("show"), 150);
}

/* ---------- позиционирование тултипа ---------- */
function positionTooltip(el) {
    const r = el.getBoundingClientRect();
    const ttH = tooltip.offsetHeight;
    const margin = 16;

    let y = r.top - ttH - margin;
    const arrow = y < margin ? "arrow-up" : "arrow-down";
    if (arrow === "arrow-up") y = r.bottom + margin;

    let x = r.left + r.width / 2 - tooltip.offsetWidth / 2;
    const vw = window.innerWidth;
    if (x < 10) x = 10;
    if (x + tooltip.offsetWidth > vw - 10) x = vw - tooltip.offsetWidth - 10;

    tooltip.classList.remove("arrow-up", "arrow-down");
    tooltip.classList.add(arrow);
    tooltip.style.left = x + "px";
    tooltip.style.top = y + "px";
}

/* ---------- тема ---------- */
function toggleTheme() {
    const body = document.body;
    const next = (body.dataset.theme || "light") === "light" ? "dark" : "light";
    body.dataset.theme = next;
    const btn = document.querySelector(".theme-toggle");
    if (btn) btn.textContent = next === "light" ? "🌙" : "☀️";
}

/* ---------- часы ---------- */
const clock = document.getElementById("updateClock");
const indicator = document.getElementById("updateIndicator");

function updateClock() {
    const now = new Date();
    if (clock) clock.textContent = `${pad(now.getHours())}:${pad(now.getMinutes())}`;
}
updateClock();
setInterval(updateClock, CLOCK_INTERVAL);

/* ---------- НЕЗАМЕТНАЯ ПЕРЕРИСОВКА ТОЛЬКО .container ---------- */
/*const UPDATE_INTERVAL = 60_000; // 10 с*/

async function fetchUpdate() {
    try {
        if (indicator) indicator.style.animation = "none";

        const html = await fetch("/Update", { cache: "no-store" })
            .then(r => { if (!r.ok) throw r.status; return r.text(); });

        const newDoc = new DOMParser().parseFromString(html, "text/html");
        const freshContainer = newDoc.querySelector(".container");
        if (!freshContainer) { console.warn("нет .container в ответе"); return; }

        const oldContainer = document.querySelector(".container");
        if (!oldContainer) { console.warn("нет текущего .container на странице"); return; }

        freshContainer.classList.add("no-anim");
        oldContainer.replaceWith(freshContainer);

        reattachHandlers();
        blinkUpdate();
    } catch (e) {
        console.warn("Обновление не удалось", e);
    } finally {
        if (indicator) indicator.style.animation = "pulse 1.5s infinite";
    }
    /* перевешиваем обработчики на новый DOM */
}


/* ---------- перевешивание обработчиков на новый DOM ---------- */
function reattachHandlers() {
    const btn = document.querySelector(".theme-toggle");
    if (btn) btn.onclick = toggleTheme;

    document.querySelectorAll(".wagons-container").forEach(cnt => {
        // Используем делегирование по hover-эвентам (как было по логике)
        cnt.addEventListener("mouseover", e => {
            const wrap = e.target.closest(".wagon-wrapper");
            if (wrap) onWagonEnter({ currentTarget: wrap });
        });
        cnt.addEventListener("mouseout", e => {
            const wrap = e.target.closest(".wagon-wrapper");
            if (wrap && !wrap.contains(e.relatedTarget)) onWagonLeave();
        });
    });
}

/* ---------- визуальный индикатор обновления ---------- */
function blinkUpdate() {
    const ind = document.getElementById("updateIndicator");
    if (ind) {
        ind.style.animation = "none";
        setTimeout(() => ind.style.animation = "pulse 1.5s infinite", 10);
    }
}

/* ---------- запуск и таймер ---------- */
document.addEventListener("DOMContentLoaded", () => {
    reattachHandlers();             // <--- сразу вешаем обработчики
    setTimeout(fetchUpdate, FIRST_UPDATE_DELAY);
    setInterval(fetchUpdate, UPDATE_INTERVAL);
});

/* ---------- скрыть тултип при скролле/ресайзе (throttle) ---------- */
const throttle = (fn, wait) => {
    let t = 0;
    return (...a) => {
        const now = performance.now();
        if (now - t > wait) { t = now; fn(...a); }
    };
};
window.addEventListener("scroll", throttle(() => tooltip && tooltip.classList.remove("show"), 150), { passive: true });
window.addEventListener("resize", throttle(() => tooltip && tooltip.classList.remove("show"), 150), { passive: true });