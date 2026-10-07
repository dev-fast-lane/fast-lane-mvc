// Money counter (view component MoneyTracker). Counts the amount up or down, flashes green
// for earned and red for spent, and floats the change. Other scripts call fastLaneMoney.set(total, delta).
(function () {
    const fmt = n => n.toLocaleString('nb-NO');

    function run(el, to, delta) {
        const amount = el.querySelector('.money-amount');
        const from = parseInt(amount.dataset.shown || el.dataset.from, 10);
        clearTimeout(el._t); cancelAnimationFrame(el._raf);
        const t0 = performance.now(), dur = 700;
        const step = now => {
            const k = Math.min(1, (now - t0) / dur);
            const v = Math.round(from + (to - from) * (1 - Math.pow(1 - k, 3)));
            amount.textContent = fmt(v); amount.dataset.shown = v;
            if (k < 1) el._raf = requestAnimationFrame(step);
        };
        el._raf = requestAnimationFrame(step);

        if (to === from) return;
        const up = to > from;
        el.classList.remove('up', 'down'); void el.offsetWidth;
        el.classList.add(up ? 'up' : 'down');
        el.querySelector('.money-arrow').textContent = up ? '▲' : '▼';

        const d = delta !== undefined ? delta : to - from;
        el.querySelectorAll('.money-float').forEach(f => f.remove());
        const f = document.createElement('span');
        f.className = 'money-float';
        f.textContent = (d > 0 ? '+' : '−') + Math.abs(d);
        el.appendChild(f);
        el._t = setTimeout(() => {
            el.classList.remove('up', 'down');
            el.querySelector('.money-arrow').textContent = '';
            f.remove();
        }, 1200);
    }

    window.fastLaneMoney = {
        set(total, delta) { document.querySelectorAll('.money').forEach(el => run(el, total, delta)); }
    };

    // On load: count from data-from to data-money (the result page after an exam)
    document.querySelectorAll('.money').forEach(el => {
        const to = parseInt(el.dataset.money, 10), from = parseInt(el.dataset.from, 10);
        if (to !== from) setTimeout(() => run(el, to), 400);
    });
})();
