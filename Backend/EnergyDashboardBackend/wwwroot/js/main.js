const API_BASE =
  (location.hostname === "localhost" || location.hostname === "127.0.0.1")
    ? "http://localhost:5035/api"  // تطوير
    : "/api";                      // إنتاج خلف Nginx


document.addEventListener("DOMContentLoaded", loadScreens);

async function loadScreens() {
  const grid = document.getElementById("screens");
  if (!grid) return;

  try {
    const res = await fetch(`${API_BASE}/screens`);
    if (!res.ok) throw new Error(`HTTP ${res.status}`);
    const screens = await res.json();

    if (!Array.isArray(screens) || screens.length === 0) {
      grid.innerHTML = `<div class="error">لا توجد شاشات لعرضها.</div>`;
      return;
    }

    grid.innerHTML = screens.map(s => cardHTML(s)).join("");

    // اربط الضغط على الكروت
    grid.querySelectorAll(".card").forEach(card => {
      card.addEventListener("click", () => {
        const id = card.getAttribute("data-id");
        location.href = `screen.html?id=${encodeURIComponent(id)}`;
      });
    });

  } catch (err) {
    console.error(err);
    grid.innerHTML = `<div class="error">تعذر تحميل الشاشات. تأكد أن الخادم يعمل على المنفذ 5035.</div>`;
  }
}

function cardHTML(s) {
  // نضمن وجود النصوص ونمنع undefined
  const id = s.id ?? s.Id ?? "";
  const name = s.name ?? s.Name ?? "";
  const location = s.location ?? s.Location ?? "";

  return `
    <div class="card" data-id="${escapeHtml(id)}" title="${escapeHtml(name)}">
      <img src="led.png" alt="" class="led">
      <div class="id">${escapeHtml(id)}</div>
      <div class="meta">${escapeHtml(location)}</div>
      <div class="meta" style="margin-top:4px">${escapeHtml(name)}</div>
    </div>
  `;
}

function escapeHtml(str) {
  return String(str)
    .replace(/&/g,"&amp;")
    .replace(/</g,"&lt;")
    .replace(/>/g,"&gt;")
    .replace(/"/g,"&quot;");
}
