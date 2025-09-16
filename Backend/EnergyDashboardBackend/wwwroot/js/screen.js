// ===== Config =====
const API_BASE =
  (location.hostname === "localhost" || location.hostname === "127.0.0.1")
    ? "http://localhost:5035/api"  // تطوير
    : "/api";                      // إنتاج خلف Nginx

// هل تريد إظهار Id الموديول داخل الخانة أم لا؟
const SHOW_MODULE_ID = true;

/* ================= Helpers ================= */
function getScreenId() {
  const p = new URLSearchParams(location.search);
  return p.get("id");
}
function escapeHtml(str) {
  return String(str ?? "")
    .replace(/&/g, "&amp;").replace(/</g, "&lt;")
    .replace(/>/g, "&gt;").replace(/"/g, "&quot;");
}

/* ================= Data ================= */
async function getScreenMeta(screenId) {
  try {
    const res = await fetch(`${API_BASE}/screens`, { cache: "no-store" });
    if (!res.ok) return null;
    const all = await res.json();
    return all.find(x => (x.id || x.Id) === screenId) || null;
  } catch { return null; }
}
async function getModules(screenId) {
  const res = await fetch(`${API_BASE}/modules/${encodeURIComponent(screenId)}`, { cache: "no-store" });
  if (!res.ok) throw new Error("Failed to load modules");
  return await res.json();
}
function statusClass(status) {
  if (!status) return "status-unknown";
  const s = String(status).toLowerCase();
  if (s.includes("fault") || s.includes("عطل") || s.includes("bad")) return "status-faulty";
  if (s.includes("risk")  || s.includes("خطر")) return "status-risky";
  if (s.includes("normal")|| s.includes("ok")   || s.includes("سليم")) return "status-normal";
  return "status-unknown";
}
function groupByRack(modules) {
  const g = {};
  for (const m of modules || []) {
    const id = m.id || m.Id || "";
    const match = /R(\d+)-M(\d+)/i.exec(id);
    let r = "R1", slot = 0;
    if (match) { r = `R${parseInt(match[1], 10)}`; slot = parseInt(match[2], 10) || 0; }
    if (!g[r]) g[r] = {};
    g[r][slot] = m;
  }
  return g;
}

/* ================= UI ================= */
/*
الترتيب المطلوب:
9→1, 10→2, 11→3, 12→4, 8→5, 7→6, 6→7, 5→8, 1→9, 2→10, 3→11, 4→12
*/
const RACK_ORDER = [9,10,11,12,8,7,6,5,1,2,3,4];

function renderRacks(grouped, screenId) {
  const host = document.getElementById("racks");
  if (!host) return;
  host.innerHTML = "";

  RACK_ORDER.forEach((rackNum, idx) => {
    const rackKey = `R${rackNum}`;
    const bucket = grouped[rackKey] || {};

    const rack = document.createElement("div");
    rack.className = "rack";

    const displayNum = idx + 1;
    rack.innerHTML = `
      <div class="rack-head">
      
        <span style="opacity:.7">${escapeHtml(screenId || "")}</span>
      </div>
      <div class="rack-body">
        <div class="grid"></div>
      </div>
    `;
    const grid = rack.querySelector(".grid");

    for (let m = 1; m <= 8; m++) {
      const slot = document.createElement("div");
      slot.className = "slot";
      slot.setAttribute("role","button");
      slot.tabIndex = 0;
      //slot.innerHTML = `<span class="chip">M${m}</span>`;

      const mod = bucket[m];
      // حتى لو لا توجد بيانات، نستخدم Id افتراضي للانتقال لصفحة الموديول
      const modId = mod ? (mod.id || mod.Id) : `R${rackNum}-M${m}`;
      const cls   = statusClass(mod?.status || mod?.Status);

      // لا نطبع أي نص حالة إطلاقًا (نعتمد على لون النقطة فقط)
      // نعرض Id الموديول كسطر واحد فقط إذا كانت الميزة مفعّلة
      slot.classList.add("has-module");
      slot.innerHTML = `
       
        <span class="status-dot ${cls}"></span>
        ${SHOW_MODULE_ID ? `<div class="module-id">${escapeHtml(modId)}</div>` : ``}
      `;

      const go = () =>
        location.href = `module.html?module=${encodeURIComponent(modId)}&screen=${encodeURIComponent(screenId)}`;
      slot.onclick = go;
      slot.onkeyup = (e) => { if (e.key === "Enter") go(); };

      grid.appendChild(slot);
    }

    host.appendChild(rack);
  });
}

/* ================= Boot ================= */
async function loadPage() {
  const screenId = getScreenId();
  const titleEl = document.getElementById("screen-title");

  const meta = await getScreenMeta(screenId);
  if (meta) {
    const name = meta.name || meta.Name || screenId || "";
    const loc  = meta.location || meta.Location || "";
    if (titleEl) titleEl.textContent = `${name}${loc ? " - " + loc : ""}`;
  } else if (titleEl) {
    titleEl.textContent = screenId || "الشاشة";
  }

  try {
    const modules = await getModules(screenId);
    const grouped = groupByRack(modules);
    renderRacks(grouped, screenId);
  } catch (err) {
    console.error(err);
    const host = document.getElementById("racks");
    if (host) host.innerHTML = `<div class="slot error">تعذّر تحميل الموديولات</div>`;
  }
}
document.addEventListener("DOMContentLoaded", loadPage);
