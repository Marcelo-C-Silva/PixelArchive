// Visualizador das imagens do jogo: botões, setas do teclado, deslizar o dedo e Esc para fechar.
(() => {
    const viewer = () => document.querySelector('[data-viewer]');
    const links = () => [...document.querySelectorAll('[data-shots] a')];
    let current = 0;
    let touch = null;

    function show(index) {
        const all = links();
        current = (index + all.length) % all.length;
        const link = all[current];
        const thumbnail = link.querySelector('img');
        const image = viewer().querySelector('.stage img');

        // A miniatura já está carregada: aparece na hora, enquanto a imagem grande não chega.
        image.src = thumbnail.src;
        image.alt = thumbnail.alt;
        const full = new Image();
        full.onload = () => { if (links()[current] === link) image.src = full.src; };
        full.src = link.href;
        // Adianta a próxima.
        new Image().src = all[(current + 1) % all.length].href;

        viewer().querySelector('[data-viewer-count]').textContent = `${current + 1} de ${all.length}`;
        for (const button of viewer().querySelectorAll('[data-viewer-step]')) button.hidden = all.length < 2;
    }

    document.addEventListener('click', event => {
        const link = event.target.closest('[data-shots] a');
        if (link) {
            // Ctrl, Shift e afins continuam abrindo em outra aba ou janela.
            if (event.ctrlKey || event.metaKey || event.shiftKey || event.altKey || !viewer()?.showModal) return;
            event.preventDefault();
            show(links().indexOf(link));
            viewer().showModal();
            return;
        }

        const step = event.target.closest('[data-viewer-step]');
        if (step) show(current + Number(step.dataset.viewerStep));
        // O clique fora do conteúdo chega com o próprio <dialog> como alvo.
        else if (event.target.closest('[data-viewer-close]') || event.target === viewer()) viewer().close();
    });

    document.addEventListener('keydown', event => {
        if (!viewer()?.open || links().length < 2) return;
        if (event.key === 'ArrowRight') show(current + 1);
        else if (event.key === 'ArrowLeft') show(current - 1);
    });

    document.addEventListener('touchstart', event => {
        // Com dois dedos é zoom, não troca de imagem.
        touch = event.touches.length === 1 && event.target.closest('[data-viewer] .stage') ? event.touches[0] : null;
    }, { passive: true });
    document.addEventListener('touchend', event => {
        if (!touch || links().length < 2) return;
        const x = event.changedTouches[0].clientX - touch.clientX;
        const y = event.changedTouches[0].clientY - touch.clientY;
        touch = null;
        if (Math.abs(x) > 40 && Math.abs(x) > Math.abs(y)) show(current + (x < 0 ? 1 : -1));
    }, { passive: true });

    // O Blazor troca de página sem recarregar: o visualizador não pode ficar aberto na página seguinte.
    window.Blazor?.addEventListener('enhancedload', () => { if (viewer()?.open) viewer().close(); });
})();
