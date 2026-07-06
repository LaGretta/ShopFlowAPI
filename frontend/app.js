// ---------- Config & state ----------
const DEFAULT_API = "http://localhost:5103/api";
const store = {
  get apiBase() { return localStorage.getItem("apiBase") || DEFAULT_API; },
  set apiBase(v) { localStorage.setItem("apiBase", v); },
  get token() { return localStorage.getItem("token"); },
  set token(v) { v ? localStorage.setItem("token", v) : localStorage.removeItem("token"); },
  get user() { const u = localStorage.getItem("user"); return u ? JSON.parse(u) : null; },
  set user(v) { v ? localStorage.setItem("user", JSON.stringify(v)) : localStorage.removeItem("user"); },
};

const STATUS_LABELS = ["Pending", "Paid", "Shipped", "Delivered", "Cancelled"];
const money = (n) => "$" + Number(n).toFixed(2);
const isAuthed = () => !!store.token;

// ---------- API layer ----------
async function api(path, { method = "GET", body, auth = false } = {}) {
  const headers = {};
  if (body !== undefined) headers["Content-Type"] = "application/json";
  if (auth) {
    if (!store.token) throw new ApiError("You need to sign in first.", 401);
    headers["Authorization"] = "Bearer " + store.token;
  }

  let res;
  try {
    res = await fetch(store.apiBase + path, {
      method,
      headers,
      body: body !== undefined ? JSON.stringify(body) : undefined,
    });
  } catch (e) {
    throw new ApiError("Cannot reach the API at " + store.apiBase + ". Is it running?", 0);
  }

  if (res.status === 401) {
    logout(false);
    throw new ApiError("Session expired — please sign in again.", 401);
  }
  if (!res.ok) {
    throw new ApiError(await readError(res), res.status);
  }
  if (res.status === 204) return null;
  const text = await res.text();
  return text ? JSON.parse(text) : null;
}

async function readError(res) {
  try {
    const data = await res.json();
    if (typeof data === "string") return data;
    if (data.errors) {
      return Object.values(data.errors).flat().join(" ");
    }
    return data.message || data.title || data.detail || `Request failed (${res.status})`;
  } catch {
    return `Request failed (${res.status})`;
  }
}
class ApiError extends Error {
  constructor(message, status) { super(message); this.status = status; }
}

// ---------- Toast ----------
let toastTimer;
function toast(msg, kind = "") {
  const el = document.getElementById("toast");
  el.textContent = msg;
  el.className = "toast " + kind;
  el.hidden = false;
  clearTimeout(toastTimer);
  toastTimer = setTimeout(() => (el.hidden = true), 3200);
}

// ---------- Auth ----------
function setSession(auth) {
  store.token = auth.token;
  store.user = { username: auth.username, email: auth.email, role: auth.role };
  refreshChrome();
}
function logout(notify = true) {
  store.token = null;
  store.user = null;
  refreshChrome();
  if (notify) toast("Logged out.");
  navigate("catalog");
}

// ---------- Chrome (nav) ----------
function refreshChrome() {
  const authed = isAuthed();
  const user = store.user;
  document.getElementById("loginBtn").hidden = authed;
  document.getElementById("logoutBtn").hidden = !authed;
  const chip = document.getElementById("userChip");
  chip.hidden = !authed;
  if (user) chip.textContent = `${user.username}${user.role === 1 ? " • Admin" : ""}`;
  document.querySelectorAll("[data-auth-only]").forEach((b) => (b.hidden = !authed));
  updateCartBadge();
}

async function updateCartBadge() {
  const badge = document.getElementById("cartBadge");
  if (!isAuthed()) { badge.textContent = "0"; return; }
  try {
    const items = await api("/cart", { auth: true });
    badge.textContent = items.reduce((s, i) => s + i.quantity, 0);
  } catch { /* ignore badge errors */ }
}

// ---------- Router ----------
const views = {};
let currentView = "catalog";

function navigate(view) {
  if ((view === "cart" || view === "orders") && !isAuthed()) {
    toast("Please sign in to continue.", "err");
    view = "auth";
  }
  currentView = view;
  document.querySelectorAll(".nav-btn[data-view]").forEach((b) =>
    b.classList.toggle("active", b.dataset.view === view)
  );
  const app = document.getElementById("app");
  app.innerHTML = `<div class="spinner">Loading…</div>`;
  views[view]().catch((e) => {
    app.innerHTML = `<div class="empty"><div class="big">⚠️</div>${e.message}</div>`;
  });
}

// ---------- Catalog view ----------
let catalogState = { page: 1, pageSize: 8, categoryId: "", search: "", totalPages: 1 };

views.catalog = async function () {
  const app = document.getElementById("app");
  const [categories, paged] = await Promise.all([
    api("/category").catch(() => []),
    api(`/products?pageNumber=${catalogState.page}&pageSize=${catalogState.pageSize}` +
        (catalogState.categoryId ? `&categoryId=${catalogState.categoryId}` : "") +
        (catalogState.search ? `&search=${encodeURIComponent(catalogState.search)}` : "")),
  ]);
  catalogState.totalPages = paged.totalPages || 1;

  app.innerHTML = `
    <div class="section-head"><h2>Catalog</h2><span class="spacer"></span>
      <span class="muted">${paged.totalCount} product(s)</span></div>
    <div class="toolbar">
      <input type="search" id="search" placeholder="Search products…" value="${escapeHtml(catalogState.search)}" />
      <select id="category">
        <option value="">All categories</option>
        ${categories.map((c) => `<option value="${c.id}" ${String(c.id) === catalogState.categoryId ? "selected" : ""}>${escapeHtml(c.name)}</option>`).join("")}
      </select>
    </div>
    ${paged.items.length === 0
      ? `<div class="empty"><div class="big">📭</div>No products found.</div>`
      : `<div class="grid">${paged.items.map(productCard).join("")}</div>
         <div class="pager">
           <button class="btn small" id="prev" ${catalogState.page <= 1 ? "disabled" : ""}>← Prev</button>
           <span class="muted">Page ${paged.page} of ${catalogState.totalPages}</span>
           <button class="btn small" id="next" ${catalogState.page >= catalogState.totalPages ? "disabled" : ""}>Next →</button>
         </div>`}
  `;

  const search = document.getElementById("search");
  let debounce;
  search.addEventListener("input", () => {
    clearTimeout(debounce);
    debounce = setTimeout(() => { catalogState.search = search.value.trim(); catalogState.page = 1; navigate("catalog"); }, 350);
  });
  document.getElementById("category").addEventListener("change", (e) => {
    catalogState.categoryId = e.target.value; catalogState.page = 1; navigate("catalog");
  });
  const prev = document.getElementById("prev");
  const next = document.getElementById("next");
  if (prev) prev.addEventListener("click", () => { catalogState.page--; navigate("catalog"); });
  if (next) next.addEventListener("click", () => { catalogState.page++; navigate("catalog"); });

  app.querySelectorAll("[data-add]").forEach((btn) =>
    btn.addEventListener("click", () => addToCart(Number(btn.dataset.add)))
  );
};

function productCard(p) {
  const out = p.stockQuantity <= 0;
  return `
    <div class="card">
      <div class="thumb">📦</div>
      <h3>${escapeHtml(p.name)}</h3>
      <div class="desc">${escapeHtml(p.description || "")}</div>
      <div class="meta">
        <span class="price">${money(p.price)}</span>
        <span class="stock ${out ? "out" : ""}">${out ? "Out of stock" : p.stockQuantity + " in stock"}</span>
      </div>
      <button class="btn primary small" data-add="${p.id}" ${out ? "disabled" : ""}>Add to cart</button>
    </div>`;
}

async function addToCart(productId) {
  if (!isAuthed()) { toast("Please sign in to add items.", "err"); return navigate("auth"); }
  try {
    await api("/cart/items", { method: "POST", auth: true, body: { productId, quantity: 1 } });
    toast("Added to cart.", "ok");
    updateCartBadge();
  } catch (e) { toast(e.message, "err"); }
}

// ---------- Cart view ----------
views.cart = async function () {
  const app = document.getElementById("app");
  const items = await api("/cart", { auth: true });

  if (items.length === 0) {
    app.innerHTML = `<div class="empty"><div class="big">🛒</div>Your cart is empty.
      <div style="margin-top:14px"><button class="btn" id="goShop">Browse catalog</button></div></div>`;
    document.getElementById("goShop").addEventListener("click", () => navigate("catalog"));
    return;
  }

  const total = items.reduce((s, i) => s + i.lineTotal, 0);
  app.innerHTML = `
    <div class="section-head"><h2>Your Cart</h2></div>
    <div class="rows">
      ${items.map((i) => `
        <div class="row">
          <div class="grow">
            <strong>${escapeHtml(i.productName)}</strong>
            <div class="muted">${money(i.productPrice)} each</div>
          </div>
          <div class="qty">
            <button data-dec="${i.id}" data-q="${i.quantity}">−</button>
            <span>${i.quantity}</span>
            <button data-inc="${i.id}" data-q="${i.quantity}">+</button>
          </div>
          <div style="width:90px;text-align:right"><strong>${money(i.lineTotal)}</strong></div>
          <button class="btn danger small" data-del="${i.id}">Remove</button>
        </div>`).join("")}
    </div>
    <div class="summary">
      <div><span class="muted">Total</span> <span class="total">${money(total)}</span></div>
      <div style="display:flex;gap:10px;align-items:center">
        <select id="payMethod" class="pay-select">
          <option value="Card">Card</option>
          <option value="Cash">Cash</option>
          <option value="PayPal">PayPal</option>
        </select>
        <button class="btn primary" style="width:auto" id="checkout">Checkout →</button>
      </div>
    </div>
  `;

  app.querySelectorAll("[data-inc]").forEach((b) => b.addEventListener("click", () =>
    updateQty(Number(b.dataset.inc), Number(b.dataset.q) + 1)));
  app.querySelectorAll("[data-dec]").forEach((b) => b.addEventListener("click", () => {
    const q = Number(b.dataset.q);
    q <= 1 ? removeItem(Number(b.dataset.dec)) : updateQty(Number(b.dataset.dec), q - 1);
  }));
  app.querySelectorAll("[data-del]").forEach((b) => b.addEventListener("click", () =>
    removeItem(Number(b.dataset.del))));
  document.getElementById("checkout").addEventListener("click", checkout);
};

async function updateQty(id, quantity) {
  try {
    await api(`/cart/items/${id}`, { method: "PUT", auth: true, body: { quantity } });
    navigate("cart"); updateCartBadge();
  } catch (e) { toast(e.message, "err"); }
}
async function removeItem(id) {
  try {
    await api(`/cart/items/${id}`, { method: "DELETE", auth: true });
    navigate("cart"); updateCartBadge();
  } catch (e) { toast(e.message, "err"); }
}

async function checkout() {
  const sel = document.getElementById("payMethod");
  const method = sel ? sel.value : "Card";
  try {
    const order = await api("/orders/checkout", {
      method: "POST", auth: true, body: { paymentMethod: method },
    });
    toast(`Order ${order.orderNumber} placed — ${money(order.totalAmount)}`, "ok");
    updateCartBadge();
    navigate("orders");
  } catch (e) { toast(e.message, "err"); }
}

// ---------- Orders view ----------
views.orders = async function () {
  const app = document.getElementById("app");
  const orders = await api("/orders/my", { auth: true });

  if (!orders || orders.length === 0) {
    app.innerHTML = `<div class="empty"><div class="big">🧾</div>No orders yet.</div>`;
    return;
  }
  orders.sort((a, b) => new Date(b.createdAt) - new Date(a.createdAt));

  app.innerHTML = `
    <div class="section-head"><h2>Your Orders</h2></div>
    <div class="rows">
      ${orders.map((o) => `
        <div class="row" style="flex-direction:column;align-items:stretch;gap:10px">
          <div style="display:flex;align-items:center;gap:12px">
            <strong>${escapeHtml(o.orderNumber)}</strong>
            <span class="pill st-${o.status}">${STATUS_LABELS[o.status] ?? o.status}</span>
            <span class="muted">${new Date(o.createdAt).toLocaleString()}</span>
            <span class="grow"></span>
            <strong>${money(o.totalAmount)}</strong>
          </div>
          <div class="muted" style="font-size:13px">
            ${o.items.map((it) => `${it.quantity}× ${escapeHtml(it.productName)} — ${money(it.lineTotal)}`).join(" · ")}
          </div>
        </div>`).join("")}
    </div>
  `;
};

// ---------- Auth view ----------
views.auth = async function () {
  const app = document.getElementById("app");
  const tpl = document.getElementById("tpl-auth").content.cloneNode(true);
  app.innerHTML = "";
  app.appendChild(tpl);

  const loginForm = app.querySelector('[data-form="login"]');
  const registerForm = app.querySelector('[data-form="register"]');
  app.querySelectorAll(".tab").forEach((tab) =>
    tab.addEventListener("click", () => {
      app.querySelectorAll(".tab").forEach((t) => t.classList.toggle("active", t === tab));
      const isLogin = tab.dataset.tab === "login";
      loginForm.hidden = !isLogin;
      registerForm.hidden = isLogin;
    })
  );

  loginForm.addEventListener("submit", (e) => submitAuth(e, "/auth/login"));
  registerForm.addEventListener("submit", (e) => submitAuth(e, "/auth/register"));
};

async function submitAuth(e, path) {
  e.preventDefault();
  const btn = e.target.querySelector("button[type=submit]");
  const body = Object.fromEntries(new FormData(e.target).entries());
  btn.disabled = true;
  try {
    const auth = await api(path, { method: "POST", body });
    setSession(auth);
    toast(`Welcome, ${auth.username}!`, "ok");
    navigate("catalog");
  } catch (err) {
    toast(err.message, "err");
  } finally {
    btn.disabled = false;
  }
}

// ---------- Utils ----------
function escapeHtml(s) {
  return String(s ?? "").replace(/[&<>"']/g, (c) =>
    ({ "&": "&amp;", "<": "&lt;", ">": "&gt;", '"': "&quot;", "'": "&#39;" }[c]));
}

// ---------- Boot ----------
document.querySelectorAll(".nav-btn[data-view]").forEach((b) =>
  b.addEventListener("click", () => navigate(b.dataset.view)));
document.getElementById("brandHome").addEventListener("click", () => navigate("catalog"));
document.getElementById("logoutBtn").addEventListener("click", () => logout());

const apiInput = document.getElementById("apiBase");
apiInput.value = store.apiBase;
apiInput.addEventListener("change", () => {
  store.apiBase = apiInput.value.trim() || DEFAULT_API;
  apiInput.value = store.apiBase;
  toast("API base updated.");
  navigate(currentView);
});

refreshChrome();
navigate("catalog");
