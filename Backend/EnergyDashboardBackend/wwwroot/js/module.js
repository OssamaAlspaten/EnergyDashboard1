// ====== إعدادات عامة ======
const API_BASE =
  (location.hostname === "localhost" || location.hostname === "127.0.0.1")
    ? "http://localhost:5035/api"  // تطوير
    : "/api";                      // إنتاج خلف Nginx
const API = API_BASE;
const $   = (sel) => document.querySelector(sel);
const qp  = (name) => new URLSearchParams(location.search).get(name);

// تنسيقات عرض الوقت
const LOCALE   = "en-US";        // ← إنجليزي
const TZ_AMMAN = "Asia/Amman";   // ← توقيت عمّان

// ====== تهيئة الصفحة ======
document.addEventListener("DOMContentLoaded", init);

async function init() {
  const moduleId = qp("module") || "";
  const screenId = qp("screen") || "";

  $("#module-title") && ($("#module-title").textContent = `Module: ${moduleId}`);
  const back = $("#back-link");
  if (back) back.href = `screen.html?id=${encodeURIComponent(screenId)}`;

  await populateSelects();

  $("#log-form")?.addEventListener("submit", saveLog);
  $("#scroll-to-form")?.addEventListener("click", () => {
    $("#log-form").scrollIntoView({ behavior: "smooth", block: "start" });
  });

  await loadLogs(screenId, moduleId);
}

// ====== تعبئة القوائم من الداتابيس ======
async function populateSelects() {
  const noteSel = $("#note");
  const techSel = $("#tech");

  if (noteSel) noteSel.innerHTML = `<option value="" disabled selected>اختر ملاحظة</option>`;
  if (techSel) techSel.innerHTML = `<option value="" disabled selected>اختر فني</option>`;

  try {
    const [notesRes, techsRes] = await Promise.all([
      fetch(`${API}/notes`, { cache: "no-store" }),
      fetch(`${API}/technicians`, { cache: "no-store" })
    ]);

    if (notesRes.ok && noteSel) {
      const notes = await notesRes.json();
      for (const n of Array.isArray(notes) ? notes : []) {
        const opt = document.createElement("option");
        opt.value = n.id;
        opt.textContent = n.title ?? "";
        noteSel.appendChild(opt);
      }
    }

    if (techsRes.ok && techSel) {
      const techs = await techsRes.json();
      for (const t of Array.isArray(techs) ? techs : []) {
        const opt = document.createElement("option");
        opt.value = t.id;
        opt.textContent = t.name ?? "";
        techSel.appendChild(opt);
      }
    }
  } catch (e) {
    console.error("Failed to load selects:", e);
  }
}

// ====== تحميل السجلات ======
async function loadLogs(screenId, moduleId) {
  const tbody = $("#logs tbody");
  if (!tbody) return;
  tbody.innerHTML = `<tr><td colspan="4">Loading…</td></tr>`;

  try {
    // المفضّل: /api/logs/{screenId}/{moduleId}
    let res = await fetch(
      `${API}/logs/${encodeURIComponent(screenId)}/${encodeURIComponent(moduleId)}`,
      { cache: "no-store" }
    );

    // بديل قديم: /api/logs/{moduleId}
    if (!res.ok && (res.status === 404 || res.status === 400)) {
      res = await fetch(`${API}/logs/${encodeURIComponent(moduleId)}`, { cache: "no-store" });
    }
    if (!res.ok) throw new Error(`HTTP ${res.status}`);

    const rows = await res.json();

    if (!Array.isArray(rows) || rows.length === 0) {
      tbody.innerHTML = `<tr><td colspan="4" style="opacity:.7">No logs</td></tr>`;
      return;
    }

    tbody.innerHTML = "";
    for (const r of rows) {
      const tr = document.createElement("tr");
      const dt   = r.date || r.Date || r.logDate || r.LogDate || r.createdAt || r.CreatedAt || r.timestamp || r.Timestamp || "";
      const note = r.note || r.Note || "";
      const tech = r.tech || r.Tech || r.technician || r.Technician || "";
      const action = r.action || r.Action || r.solution || r.Solution || "";

      tr.innerHTML = `
        <td>${escapeHtml(formatDate(dt))}</td>
        <td>${escapeHtml(note)}</td>
        <td>${escapeHtml(tech)}</td>
        <td>${escapeHtml(action)}</td>
      `;
      tbody.appendChild(tr);
    }
  } catch (err) {
    tbody.innerHTML = `<tr><td colspan="4" class="error">Failed to load logs</td></tr>`;
    console.error(err);
  }
}

// ====== عرض التاريخ/الوقت بتوقيت عمّان وبالإنجليزي ======
function formatDate(input) {
  const d = parseDateSmart(input);
  if (!d) return String(input ?? "");
  return d.toLocaleString(LOCALE, {
    timeZone: TZ_AMMAN,
    year: "numeric",
    month: "2-digit",
    day: "2-digit",
    hour: "2-digit",
    minute: "2-digit",
    second: "2-digit",
    hour12: true // 12-hour "3:57 PM"
  });
}

// يحاول فهم الصيغ الشائعة ويعالج نقص الـ timezone (+3h lag)
function parseDateSmart(v) {
  if (!v) return null;

  // إذا جاء ISO بدون Z أو offset (مثال: "2025-09-15T12:34:56")
  // نعامله كـ UTC لنتجنب تأخير 3 ساعات
  if (
    typeof v === "string" &&
    /^\d{4}-\d{2}-\d{2}T\d{2}:\d{2}:\d{2}$/.test(v)
  ) {
    v = v + "Z";
  }

  const d = new Date(v);
  return isNaN(d) ? null : d;
}

// ====== إضافة سجل ======
async function saveLog(e) {
  e.preventDefault();

  const screenId = qp("screen") || "";
  const moduleId = qp("module") || "";
  if (!screenId || !moduleId) return alert("URL missing screen/module");

  const noteEl   = $("#note");
  const techEl   = $("#tech");
  const actEl    = $("#action");
  const statusEl = $("#status");
  const dtEl     = $("#log-dt");   // <input type="datetime-local" id="log-dt" />
  const dEl      = $("#log-date"); // <input type="date" id="log-date" />
  const tEl      = $("#log-time"); // <input type="time" id="log-time" step="60" />

  if (!noteEl || !techEl || !actEl)
    return alert("Form controls not found");

  const noteId       = parseInt(noteEl.value, 10);
  const technicianId = parseInt(techEl.value, 10);
  const solution     = (actEl.value || "").trim();
  const status       = statusEl ? (statusEl.value || "").trim() : null;

  if (!noteId || !technicianId || !solution) {
    return alert("Please select note/technician and write the solution.");
  }

  // نحول دائمًا إلى UTC ISO
  const logDateUtcIso = getUtcIsoFromInputs(dtEl, dEl, tEl);

  const payload = {
    screenId,
    moduleId,
    technicianId,
    noteId,
    solution,
    date: logDateUtcIso,
    logDate: logDateUtcIso,
    createdAt: logDateUtcIso,
    ...(status ? { status } : {})
  };

  try {
    const res = await fetch(`${API}/logs`, {
      method: "POST",
      headers: { "Content-Type": "application/json", "Accept": "application/json" },
      body: JSON.stringify(payload)
    });

    if (!res.ok) {
      const errText = await res.text().catch(() => "");
      throw new Error(`HTTP ${res.status} ${errText}`);
    }

    $("#log-form").reset();
    if ($("#note")) $("#note").selectedIndex = 0;
    if ($("#tech")) $("#tech").selectedIndex = 0;
    if ($("#status")) $("#status").selectedIndex = 0;

    await loadLogs(screenId, moduleId);
  } catch (err) {
    alert("Save failed");
    console.error(err);
  }
}

// يحوّل مدخلات الوقت إلى UTC ISO
function getUtcIsoFromInputs(dtEl, dEl, tEl) {
  // 1) datetime-local واحد
  if (dtEl && dtEl.value) {
    const isoLocal = dtEl.value.length === 16 ? dtEl.value + ":00" : dtEl.value;
    const d = new Date(isoLocal);
    if (!isNaN(d)) return d.toISOString();
  }
  // 2) تاريخ + وقت منفصلين
  if (dEl && tEl && dEl.value && tEl.value) {
    const time = tEl.value.length === 5 ? tEl.value + ":00" : tEl.value;
    const isoLocal = `${dEl.value}T${time}`;
    const d = new Date(isoLocal);
    if (!isNaN(d)) return d.toISOString();
  }
  // 3) fallback
  return new Date().toISOString();
}

// ====== Utilities ======
function escapeHtml(str) {
  return String(str ?? "")
    .replace(/&/g, "&amp;")
    .replace(/</g, "&lt;")
    .replace(/>/g, "&gt;")
    .replace(/"/g, "&quot;");
}
