// As animações começam ligadas; o botão para e guarda a escolha da pessoa.
(() => {
    const key = 'animacoes';
    // O armazenamento pode estar bloqueado no navegador: o botão continua valendo até recarregar.
    let choice = null;
    try { choice = localStorage.getItem(key); } catch { }

    const isOn = () => choice !== 'off';

    function apply() {
        const on = isOn();
        document.documentElement.dataset.motion = on ? 'on' : 'off';
        // O <source> traz a imagem parada: "not all" faz o navegador usar o GIF.
        for (const still of document.querySelectorAll('.gif source')) still.media = on ? 'not all' : 'all';
        for (const button of document.querySelectorAll('[data-motion-toggle]')) {
            button.hidden = false;
            button.textContent = on ? 'parar animações' : 'ligar animações';
        }
    }

    document.addEventListener('click', event => {
        if (!event.target.closest('[data-motion-toggle]')) return;
        choice = isOn() ? 'off' : 'on';
        try { localStorage.setItem(key, choice); } catch { }
        apply();
    });
    // O Blazor troca o conteúdo sem recarregar a página.
    window.Blazor?.addEventListener('enhancedload', apply);
    apply();
})();
