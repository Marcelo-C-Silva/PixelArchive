// Registra a visita e mostra o total. O servidor só soma na primeira visita de cada navegador.
(async () => {
    const box = document.querySelector('[data-visitors]');
    if (!box) return;
    try {
        const response = await fetch('visitantes', { method: 'POST' });
        if (!response.ok) return;
        const total = await response.json();
        const digits = box.querySelector('.digits');
        digits.setAttribute('aria-label', `${total} ${total === 1 ? 'visitante' : 'visitantes'}`);
        digits.replaceChildren(...String(total).padStart(6, '0').split('').map(digit => {
            const span = document.createElement('span');
            span.textContent = digit;
            return span;
        }));
        box.hidden = false;
    } catch { }
})();
