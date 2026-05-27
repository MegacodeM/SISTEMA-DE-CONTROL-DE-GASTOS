// ControlGastos - app.js

// Toast notification
function showToast(message, type = 'success') {
    const icons = { success: '✅', error: '❌', warning: '⚠️', info: 'ℹ️' };
    const colors = { success: '#06d6a0', error: '#ef476f', warning: '#ffd166', info: '#6c63ff' };
    const container = document.getElementById('toastContainer');
    if (!container) return;

    const toast = document.createElement('div');
    toast.className = 'toast-custom p-3 mb-2';
    toast.innerHTML = `
        <div class="d-flex align-items-center gap-2">
            <span style="font-size:1.3rem">${icons[type]}</span>
            <div style="flex:1;font-size:0.88rem" class="ms-1">${message}</div>
            <button type="button" onclick="this.closest('.toast-custom').remove()" 
                    style="background:none;border:none;color:rgba(255,255,255,0.5);font-size:1.1rem;cursor:pointer;line-height:1">×</button>
        </div>
        <div style="height:3px;border-radius:2px;margin-top:10px;background:${colors[type]};animation:shrink 4s linear forwards"></div>`;

    container.appendChild(toast);
    setTimeout(() => { toast.style.opacity = '0'; toast.style.transition = 'opacity 0.5s'; setTimeout(() => toast.remove(), 500); }, 4000);
}

// Mark active nav link
document.addEventListener('DOMContentLoaded', () => {
    const path = window.location.pathname.toLowerCase();
    document.querySelectorAll('.sidebar .nav-link').forEach(link => {
        const href = link.getAttribute('href')?.toLowerCase() || '';
        if (href !== '/' && path.startsWith(href)) link.classList.add('active');
        else if (href === '/' && (path === '/' || path === '')) link.classList.add('active');
    });

    // Number formatting animation for stat values
    document.querySelectorAll('[data-count]').forEach(el => {
        const target = parseFloat(el.dataset.count);
        const prefix = el.dataset.prefix || '';
        const isDecimal = el.dataset.decimal === 'true';
        let start = 0;
        const duration = 800;
        const step = (timestamp) => {
            if (!start) start = timestamp;
            const progress = Math.min((timestamp - start) / duration, 1);
            const eased = 1 - Math.pow(1 - progress, 3);
            const val = eased * target;
            el.textContent = prefix + (isDecimal ? val.toFixed(2) : Math.floor(val)).toLocaleString('es-PE');
            if (progress < 1) requestAnimationFrame(step);
        };
        requestAnimationFrame(step);
    });
});

// Sidebar toggle (mobile)
function toggleSidebar() {
    document.querySelector('.sidebar').classList.toggle('open');
}

// Confirm delete
function confirmDelete(form) {
    if (confirm('¿Estás seguro de que deseas eliminar este registro? Esta acción no se puede deshacer.')) {
        form.submit();
    }
}
