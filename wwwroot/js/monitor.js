/* ================================================================
   MONITOR.JS v4 — Viewport-Fit (no scroll, no parallax)
   Original tooltips · Search · Fullscreen · Toast · Shortcuts
   ================================================================ */

const CLOCK_INTERVAL = 1000 * 60;
const UPDATE_INTERVAL = 1000 * 60 * 5;
const OPS_UPDATE_INTERVAL = 1000 * 60 * 30;

const tooltip = document.getElementById("tooltip");
let hideTimeout = null;
let currentWagon = null;

const _escMap = { "&": "&amp;", "<": "&lt;", ">": "&gt;", "\"": "&quot;", "'": "&#39;" };
const esc = str => String(str || "").replace(/[&<>"']/g, m => _escMap[m]);
const pad = n => n.toString().padStart(2, "0");

/* ========== ТЕМА ========== */
function toggleTheme() {
    const next = (document.body.dataset.theme || "light") === "light" ? "dark" : "light";
    document.body.dataset.theme = next;
    localStorage.setItem("depot-theme", next);
}
(function() {
    const saved = localStorage.getItem("depot-theme");
    if (saved) document.body.dataset.theme = saved;
})();

/* ========== ЧАСЫ ========== */
const clock = document.getElementById("updateClock");
const indicator = document.getElementById("updateIndicator");
function updateClock() {
    const now = new Date();
    if (clock) clock.innerHTML = `${pad(now.getHours())}<span class="clock-blink">:</span>${pad(now.getMinutes())}`;
}
updateClock();
setInterval(updateClock, CLOCK_INTERVAL);

/* ========== ТУЛТИП — ОРИГИНАЛЬНЫЙ СТИЛЬ ========== */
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
    tooltip.className = `tooltip ${determineFuelClass(data.prod)}`;
    tooltip.innerHTML = buildTooltipHTML(data);
    positionTooltip(wrap);
    tooltip.classList.add("show");
}

function onWagonLeave() {
    currentWagon = null;
    hideTimeout = setTimeout(() => tooltip.classList.remove("show"), 150);
}

function positionTooltip(el) {
    const r = el.getBoundingClientRect();
    const ttH = tooltip.offsetHeight, ttW = tooltip.offsetWidth;
    const margin = 16;
    let y = r.top - ttH - margin;
    const arrow = y < margin ? "arrow-up" : "arrow-down";
    if (arrow === "arrow-up") y = r.bottom + margin;
    let x = r.left + r.width / 2 - ttW / 2;
    const vw = window.innerWidth;
    if (x < 10) x = 10;
    if (x + ttW > vw - 10) x = vw - ttW - 10;
    tooltip.classList.remove("arrow-up", "arrow-down");
    tooltip.classList.add(arrow);
    tooltip.style.left = x + "px";
    tooltip.style.top = y + "px";
}

/* ========== ПОИСК (Ctrl+K) ========== */
function openSearch() {
    const o = document.getElementById("searchOverlay");
    if (o) { o.classList.add("open"); const inp = o.querySelector(".search-input"); if (inp) { inp.value = ""; inp.focus(); } }
}
function closeSearch() {
    const o = document.getElementById("searchOverlay");
    if (o) o.classList.remove("open");
}
function searchWagon(q) {
    if (!q || q.length < 3) return;
    document.querySelectorAll(".wagon.search-highlight").forEach(el => el.classList.remove("search-highlight"));
    const found = document.querySelector(`.wagon[data-number*="${q}"]`);
    if (found) { closeSearch(); found.classList.add("search-highlight"); setTimeout(() => found.classList.remove("search-highlight"), 5000); }
}

/* ========== FULLSCREEN ========== */
function toggleFullscreen() {
    if (!document.fullscreenElement) {
        document.documentElement.requestFullscreen().catch(() => {});
        document.body.classList.add("fullscreen-mode");
    } else {
        document.exitFullscreen().catch(() => {});
        document.body.classList.remove("fullscreen-mode");
    }
}
document.addEventListener("fullscreenchange", () => { if (!document.fullscreenElement) document.body.classList.remove("fullscreen-mode"); });

/* ========== TOAST ========== */
/* ========== PREMIUM TOAST ========== */
function showToast(title, message, type = "ok") {
    let c = document.querySelector(".toast-container");
    if (!c) { c = document.createElement("div"); c.className = "toast-container"; document.body.appendChild(c); }

    const now = new Date();
    const time = `${pad(now.getHours())}:${pad(now.getMinutes())}:${pad(now.getSeconds())}`;
    const icon = type === "ok" ? "✓" : "⚡";

    const t = document.createElement("div");
    t.className = `toast toast-${type}`;
    t.innerHTML = `
        <div class="toast-icon">${icon}</div>
        <div class="toast-content">
            <div class="toast-title">${esc(title)}</div>
            <div class="toast-msg">${esc(message)}</div>
            <div class="toast-time">${time}</div>
        </div>
        <div class="toast-progress"><div class="toast-progress-fill"></div></div>
    `;
    c.appendChild(t);
    setTimeout(() => { t.classList.add("toast-out"); setTimeout(() => t.remove(), 400); }, 5000);
}

/* ========== КЛАВИАТУРА ========== */
document.addEventListener("keydown", (e) => {
    if (e.target.tagName === "INPUT") return;
    if ((e.ctrlKey || e.metaKey) && e.key === "k") { e.preventDefault(); openSearch(); return; }
    if (e.key === "Escape") { closeSearch(); return; }
    if (e.key === "d" || e.key === "в") { toggleTheme(); return; }
    if (e.key === "f" || e.key === "а") { toggleFullscreen(); return; }
    if (e.key === "r" || e.key === "к") { fetchUpdate(); return; }
    if (e.key >= "1" && e.key <= "4") {
        const cards = document.querySelectorAll(".track-card");
        if (cards[parseInt(e.key) - 1]) cards[parseInt(e.key) - 1].scrollIntoView({ behavior: "smooth", block: "start" });
    }
});

/* ========== MORPHING: сохранение старых значений ========== */
function captureValues() {
    const vals = {};
    document.querySelectorAll(".pipeline-step").forEach(step => {
        const label = step.querySelector(".pipeline-label")?.textContent?.trim();
        const value = step.querySelector(".pipeline-value")?.textContent?.trim();
        const track = step.closest(".track-row")?.querySelector("h3")?.textContent?.trim();
        if (label && track) vals[`${track}|${label}`] = value;
    });
    return vals;
}

function applyMorphing(oldVals) {
    document.querySelectorAll(".pipeline-step").forEach(step => {
        const label = step.querySelector(".pipeline-label")?.textContent?.trim();
        const valueEl = step.querySelector(".pipeline-value");
        const track = step.closest(".track-row")?.querySelector("h3")?.textContent?.trim();
        if (!label || !track || !valueEl) return;

        const key = `${track}|${label}`;
        const oldVal = oldVals[key];
        const newVal = valueEl.textContent.trim();

        if (oldVal && oldVal !== newVal && newVal !== "—") {
            valueEl.classList.add("morph-flash");
            setTimeout(() => valueEl.classList.remove("morph-flash"), 600);
        }
    });
}

/* ========== ОБНОВЛЕНИЕ ========== */
function captureStepStates() {
    const s = {};
    document.querySelectorAll(".track-row").forEach(row => {
        const h = row.querySelector("h3");
        if (!h) return;
        const steps = {};
        row.querySelectorAll(".pipeline-step").forEach(step => {
            const l = step.querySelector(".pipeline-label")?.textContent?.trim();
            const v = step.querySelector(".pipeline-value")?.textContent?.trim();
            const c = step.classList.contains("done") ? "done" : step.classList.contains("current") ? "current" : step.classList.contains("complete") ? "complete" : "pending";
            if (l) steps[l] = { status: c, value: v };
        });
        s[h.textContent.trim()] = steps;
    });
    return s;
}

function detectChanges(o, n) {
    const statusNames = { done: "завершён", current: "активен", complete: "всё готово" };
    for (const [track, steps] of Object.entries(n)) {
        if (!o[track]) continue;
        for (const [label, { status, value }] of Object.entries(steps)) {
            const prev = o[track][label];
            if (!prev) continue;

            if (prev.status !== status && (status === "done" || status === "current" || status === "complete")) {
                const title = status === "complete" ? `${track} — Все этапы завершены!` : `${track} — ${label}`;
                const msg = status === "complete"
                    ? "Все операции на тупике завершены"
                    : `${statusNames[status] || status}${value && value !== "—" ? " · " + value : ""}`;
                showToast(title, msg, status === "complete" ? "ok" : "gold");
            }
        }
    }
}

async function fetchUpdate() {
    try {
        if (indicator) indicator.style.animation = "none";
        const oldStates = captureStepStates();
        const oldVals = captureValues();

        const html = await fetch("/Update", { cache: "no-store" }).then(r => { if (!r.ok) throw r.status; return r.text(); });
        const doc = new DOMParser().parseFromString(html, "text/html");
        const fresh = doc.querySelector(".container");
        if (!fresh) return;
        const cur = document.querySelector(".container");
        if (!cur) return;
        fresh.classList.add("no-anim");
        cur.replaceWith(fresh);
        reattachHandlers();
        updateClock();
        blinkUpdate();

        applyMorphing(oldVals);
        detectChanges(oldStates, captureStepStates());
        loadAllOperations();
        resetCountdown();
    } catch (e) { console.warn("Обновление не удалось", e); }
    finally { if (indicator) indicator.style.animation = "pulse 2s ease-in-out infinite"; }
}

/* ========== 3D TILT ========== */
function initTilt() {
    document.querySelectorAll(".wagon").forEach(wagon => {
        const wrapper = wagon.closest(".wagon-wrapper");
        if (!wrapper || wrapper._tiltInit) return;
        wrapper._tiltInit = true;

        wrapper.addEventListener("mousemove", (e) => {
            const rect = wrapper.getBoundingClientRect();
            const x = e.clientX - rect.left;
            const y = e.clientY - rect.top;
            const centerX = rect.width / 2;
            const centerY = rect.height / 2;

            const rotateX = ((y - centerY) / centerY) * -8;
            const rotateY = ((x - centerX) / centerX) * 8;

            wagon.classList.add("tilt-active");
            wagon.style.transform = `perspective(600px) rotateX(${rotateX}deg) rotateY(${rotateY}deg) scale(1.04)`;
        });

        wrapper.addEventListener("mouseleave", () => {
            wagon.classList.remove("tilt-active");
            wagon.style.transform = "";
        });
    });
}

function reattachHandlers() {
    document.querySelectorAll(".wagons-container").forEach(cnt => {
        cnt.addEventListener("mouseover", e => { const w = e.target.closest(".wagon-wrapper"); if (w) onWagonEnter({ currentTarget: w }); });
        cnt.addEventListener("mouseout", e => { const w = e.target.closest(".wagon-wrapper"); if (w && !w.contains(e.relatedTarget)) onWagonLeave(); });
    });
    initTilt();
}

function blinkUpdate() {
    const i = document.getElementById("updateIndicator");
    if (i) { i.style.animation = "none"; requestAnimationFrame(() => { i.style.animation = "pulse 2s ease-in-out infinite"; }); }
}

document.addEventListener("DOMContentLoaded", () => {
    reattachHandlers();
    loadAllOperations();
    initCountdown();

    /* Данные уже загружены сервером при рендере. Первый fetchUpdate через 5 минут */
    setInterval(fetchUpdate, UPDATE_INTERVAL);

    /* Таблицы операций — каждые 30 минут */
    setInterval(loadAllOperations, OPS_UPDATE_INTERVAL);
});

/* ========== COUNTDOWN — кольцо вокруг pill ========== */
let countdownSeconds = 0;
let countdownInterval = null;
let ringLength = 0;

function initCountdown() {
    const ring = document.getElementById("countdownRing");
    if (ring) {
        try { ringLength = ring.getTotalLength(); } catch(e) { ringLength = 230; }
        ring.style.strokeDasharray = `${ringLength}`;
        ring.style.strokeDashoffset = "0";
    }
    countdownSeconds = UPDATE_INTERVAL / 1000;
    if (countdownInterval) clearInterval(countdownInterval);
    countdownInterval = setInterval(tickCountdown, 1000);
}

function resetCountdown() {
    countdownSeconds = UPDATE_INTERVAL / 1000;
    tickCountdown();
}

function tickCountdown() {
    countdownSeconds = Math.max(0, countdownSeconds - 1);
    const total = UPDATE_INTERVAL / 1000;
    const pct = countdownSeconds / total;

    const ring = document.getElementById("countdownRing");
    const pillRing = document.getElementById("pillRing");
    if (ring && ringLength > 0) {
        ring.style.strokeDashoffset = `${ringLength * (1 - pct)}`;

        if (countdownSeconds <= 10) {
            ring.setAttribute("stroke", "var(--warn)");
            if (pillRing) { pillRing.classList.remove("warn"); pillRing.classList.add("danger"); }
        } else if (countdownSeconds <= 60) {
            ring.setAttribute("stroke", "var(--gold)");
            if (pillRing) { pillRing.classList.remove("danger"); pillRing.classList.add("warn"); }
        } else {
            ring.setAttribute("stroke", "var(--ok)");
            if (pillRing) { pillRing.classList.remove("warn", "danger"); }
        }
    }
}

/* ========== ТАБЛИЦА ОПЕРАЦИЙ ========== */
const OPS_API_BASE = "/api/operations";

async function loadAllOperations() {
    await Promise.all([4, 5, 8, 9].map(n => loadOperations(n)));
}

async function loadOperations(trackNum) {
    const card = document.getElementById(`opsTable-${trackNum}`);
    if (!card) return;
    const container = card.querySelector('.ops-card-body');
    if (!container) return;

    try {
        const resp = await fetch(`${OPS_API_BASE}/${trackNum}`, { cache: "no-store" });
        if (!resp.ok) throw new Error(`HTTP ${resp.status}`);
        const data = await resp.json();

        if (!data.rows || data.rows.length === 0) {
            container.innerHTML = '<div class="ops-table-empty">Нет данных</div>';
            return;
        }

        container.innerHTML = buildOpsTable(data.rows);
        cacheForecastData(trackNum, data.rows);
    } catch (e) {
        console.warn(`Операции тупик ${trackNum}:`, e.message);
        container.innerHTML = '<div class="ops-table-empty">Нет связи</div>';
    }
}

function formatOpsTime(isoStr) {
    if (!isoStr) return "—";
    try {
        const d = new Date(isoStr);
        if (isNaN(d.getTime())) return "—";
        const h = d.getHours().toString().padStart(2, "0");
        const m = d.getMinutes().toString().padStart(2, "0");
        if (h === "00" && m === "00") return "—";
        return `${h}:${m}`;
    } catch { return "—"; }
}

function formatOpsDate(isoStr) {
    if (!isoStr) return "—";
    try {
        const d = new Date(isoStr);
        if (isNaN(d.getTime())) return "—";
        return `${d.getDate().toString().padStart(2,"0")}.${(d.getMonth()+1).toString().padStart(2,"0")}`;
    } catch { return "—"; }
}

function buildOpsTable(rows) {
    const durations = rows.map(r => r.durationMin || 0).filter(d => d > 0);
    const sparkSvg = durations.length >= 2 ? buildSparkline(durations) : "";

    let html = `<table class="ops-table">
        <thead><tr>
            <th class="ops-th-num">N</th>
            <th>Дата</th>
            <th>Подача</th>
            <th>Начало</th>
            <th>Оконч.</th>
            <th>Заверш.</th>
            <th>Лаб.</th>
            <th>Уборка</th>
            <th class="ops-th-dur">Мин</th>
        </tr></thead><tbody>`;

    rows.forEach((row, i) => {
        const resupplyCls = row.isReSupply ? "ops-resupply" : "";
        const dur = row.durationMin || 0;
        const durCls = dur > 360 ? "ops-dur-warn" : dur > 0 ? "ops-dur-ok" : "";
        const isLast = i === rows.length - 1;

        html += `<tr class="${resupplyCls}">
            <td class="ops-num">${i + 1}</td>
            <td>${esc(formatOpsDate(row.supplyTime))}</td>
            <td class="ops-time">${esc(formatOpsTime(row.supplyTime))}</td>
            <td class="ops-time">${esc(formatOpsTime(row.noticeTime))}</td>
            <td class="ops-time">${esc(formatOpsTime(row.endFillTime))}</td>
            <td class="ops-time">${esc(formatOpsTime(row.endOpTime))}</td>
            <td class="ops-time">${esc(formatOpsTime(row.labData))}</td>
            <td class="ops-time">${esc(formatOpsTime(row.removeTime))}</td>
            <td class="ops-dur ${durCls}">${dur > 0 ? dur : "—"}${isLast && sparkSvg ? sparkSvg : ""}</td>
        </tr>`;
    });

    html += "</tbody></table>";
    return html;
}

/* ========== SPARKLINE ========== */
function buildSparkline(values) {
    const w = 48, h = 16, pad = 2;
    const min = Math.min(...values);
    const max = Math.max(...values);
    const range = max - min || 1;

    const points = values.map((v, i) => {
        const x = pad + (i / (values.length - 1)) * (w - pad * 2);
        const y = h - pad - ((v - min) / range) * (h - pad * 2);
        return `${x.toFixed(1)},${y.toFixed(1)}`;
    });

    const polyline = points.join(" ");
    const lastPt = points[points.length - 1];
    const areaPath = `M${points[0]} ${polyline} L${w - pad},${h - pad} L${pad},${h - pad} Z`;

    return `<svg class="sparkline-svg" viewBox="0 0 ${w} ${h}" xmlns="http://www.w3.org/2000/svg">
        <path class="sparkline-area" d="${areaPath}"/>
        <polyline class="sparkline-line" points="${polyline}"/>
        <circle class="sparkline-dot" cx="${lastPt.split(",")[0]}" cy="${lastPt.split(",")[1]}"/>
    </svg>`;
}

/* ========== ПРОГНОЗ ЗАВЕРШЕНИЯ ========== */
const opsDataCache = {};

function cacheForecastData(trackNum, rows) {
    opsDataCache[trackNum] = rows;
    updateForecasts();
}

function updateForecasts() {
    [8, 9, 4, 5].forEach(n => {
        const wrap = document.querySelector(`.t${n} .pipeline-wrap`);
        if (!wrap) return;

        let badge = wrap.querySelector(".forecast-badge");
        const rows = opsDataCache[n];
        if (!rows || rows.length === 0) { if (badge) badge.remove(); return; }

        const durations = rows.filter(r => r.durationMin > 0).map(r => r.durationMin);
        if (durations.length === 0) { if (badge) badge.remove(); return; }

        const avg = Math.round(durations.reduce((a, b) => a + b, 0) / durations.length);

        const lastSupply = rows.filter(r => r.supplyTime).map(r => new Date(r.supplyTime)).filter(d => !isNaN(d.getTime()));
        if (lastSupply.length === 0) { if (badge) badge.remove(); return; }

        const latest = new Date(Math.max(...lastSupply.map(d => d.getTime())));
        const estimated = new Date(latest.getTime() + avg * 60000);
        const estH = estimated.getHours().toString().padStart(2, "0");
        const estM = estimated.getMinutes().toString().padStart(2, "0");

        if (!badge) {
            badge = document.createElement("span");
            badge.className = "forecast-badge";
            wrap.appendChild(badge);
        }
        badge.innerHTML = `<span class="forecast-icon">⏱</span> ~${estH}:${estM} <span style="opacity:.5;font-size:10px">(ср. ${avg} мин)</span>`;
    });
}

