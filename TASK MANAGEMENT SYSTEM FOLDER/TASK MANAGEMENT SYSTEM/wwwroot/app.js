// =============================================
// Task Management System - Shared JS
// =============================================

const API_BASE = 'http://localhost:5000/api';

// ── HELPERS ──────────────────────────────────

function showAlert(containerId, message, errors = [], type = 'danger') {
    const el = document.getElementById(containerId);
    if (!el) return;
    el.className = `alert alert-${type}`;
    let html = `<strong>${message}</strong>`;
    if (errors.length > 0) {
        html += '<ul>' + errors.map(e => `<li>${e}</li>`).join('') + '</ul>';
    }
    el.innerHTML = html;
    el.style.display = 'block';
    setTimeout(() => { el.style.display = 'none'; }, 5000);
}

function statusBadge(status) {
    if (status === 'Todo') return '<span class="badge badge-todo">Todo</span>';
    if (status === 'In Progress') return '<span class="badge badge-inprog">In Progress</span>';
    if (status === 'Done') return '<span class="badge badge-done">Done</span>';
    return status;
}

function formatDate(dateStr) {
    const d = new Date(dateStr);
    return d.toLocaleDateString('en-GB', { day: '2-digit', month: 'short', year: 'numeric' });
}

function setLoading(btnId, loading) {
    const btn = document.getElementById(btnId);
    if (!btn) return;
    btn.disabled = loading;
    btn.textContent = loading ? 'Please wait...' : btn.dataset.label;
}

// ── USERS API ────────────────────────────────

async function apiGetUsers() {
    const res = await fetch(`${API_BASE}/users`);
    return res.json();
}

async function apiGetUser(id) {
    const res = await fetch(`${API_BASE}/users/${id}`);
    return res.json();
}

async function apiAddUser(data) {
    const res = await fetch(`${API_BASE}/users`, {
        method: 'POST',
        headers: { 'Content-Type': 'application/json' },
        body: JSON.stringify(data)
    });
    return res.json();
}

async function apiGetUserWithTasks(id) {
    const res = await fetch(`${API_BASE}/users/${id}/tasks`);
    return res.json();
}

// ── TASKS API ─────────────────────────────────

async function apiGetTasks() {
    const res = await fetch(`${API_BASE}/tasks`);
    return res.json();
}

async function apiGetTask(id) {
    const res = await fetch(`${API_BASE}/tasks/${id}`);
    return res.json();
}

async function apiSearchTasks(name) {
    const res = await fetch(`${API_BASE}/tasks/search?name=${encodeURIComponent(name)}`);
    return res.json();
}

async function apiAddTask(data) {
    const res = await fetch(`${API_BASE}/tasks`, {
        method: 'POST',
        headers: { 'Content-Type': 'application/json' },
        body: JSON.stringify(data)
    });
    return res.json();
}

async function apiUpdateTask(id, data) {
    const res = await fetch(`${API_BASE}/tasks/${id}`, {
        method: 'PUT',
        headers: { 'Content-Type': 'application/json' },
        body: JSON.stringify(data)
    });
    return res.json();
}

async function apiChangeStatus(id, status) {
    const res = await fetch(`${API_BASE}/tasks/${id}/status`, {
        method: 'PUT',
        headers: { 'Content-Type': 'application/json' },
        body: JSON.stringify({ status })
    });
    return res.json();
}

async function apiDeleteTask(id) {
    const res = await fetch(`${API_BASE}/tasks/${id}`, { method: 'DELETE' });
    return res.json();
}

// ── POPULATE USER DROPDOWN ───────────────────

async function populateUserDropdown(selectId, selectedId = null) {
    const result = await apiGetUsers();
    const select = document.getElementById(selectId);
    if (!select || !result.success) return;
    select.innerHTML = '<option value="">-- Select User --</option>';
    result.data.forEach(u => {
        const opt = document.createElement('option');
        opt.value = u.userId;
        opt.textContent = u.userName;
        if (selectedId && u.userId == selectedId) opt.selected = true;
        select.appendChild(opt);
    });
}