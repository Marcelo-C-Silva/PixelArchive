// Player de música (Components/Shared/MusicPlayer.razor). A música começa sozinha, em ordem aleatória;
// quem clica em parar não ouve de novo até clicar em tocar, mesmo em outra visita.
(() => {
    const player = document.querySelector('[data-player]');
    if (!player) return;

    const tracks = JSON.parse(player.dataset.tracks);
    const find = selector => player.querySelector(selector);
    const button = action => find(`[data-action="${action}"]`);
    const progress = find('[data-progress]');

    // O <audio> fica fora da página, então a música continua quando o Blazor troca o conteúdo.
    const audio = new Audio();

    // O armazenamento pode estar bloqueado no navegador: a escolha vale até recarregar.
    const key = 'musica';
    const save = choice => { try { localStorage.setItem(key, choice); } catch { } };
    let stopped = false;
    try { stopped = localStorage.getItem(key) === 'off'; } catch { }

    // Baixa a faixa junto com a página, para tocar sem espera. Quem parou a música não gasta internet com ela.
    audio.preload = stopped ? 'none' : 'auto';

    const restartThreshold = 3;
    const history = [];
    let index = 0;
    let shuffle = true;
    let wantsToPlay = false;

    function formatTime(seconds) {
        const whole = Number.isFinite(seconds) ? Math.floor(seconds) : 0;
        return `${Math.floor(whole / 60)}:${String(whole % 60).padStart(2, '0')}`;
    }

    function showTime() {
        const percent = audio.duration > 0 ? Math.min(100, audio.currentTime / audio.duration * 100) : 0;
        progress.firstElementChild.style.width = `${percent}%`;
        progress.setAttribute('aria-valuenow', Math.round(percent));
        find('[data-time]').textContent = `${formatTime(audio.currentTime)} / ${formatTime(audio.duration)}`;
    }

    function showPlaying() {
        const playing = !audio.paused;
        player.classList.toggle('is-playing', playing);
        button('toggle').setAttribute('aria-label', playing ? 'Pausar' : 'Tocar');
    }

    function fail() {
        wantsToPlay = false;
        audio.pause();
        showPlaying();
        find('[data-artist]').textContent = 'Não foi possível tocar.';
    }

    function load(nextIndex) {
        index = nextIndex;
        const track = tracks[index];
        audio.src = track.src;
        find('[data-title]').textContent = track.title;
        find('[data-artist]').textContent = track.artist;
        if ('mediaSession' in navigator) navigator.mediaSession.metadata = new MediaMetadata({ title: track.title, artist: track.artist });
        showTime();
    }

    // Os navegadores costumam bloquear som antes do primeiro clique ou tecla: aí a música começa nele.
    function onFirstGesture(event) {
        // No player, a tecla já aciona o botão em foco.
        if (event.type === 'keydown' && player.contains(event.target)) return;
        start();
    }

    function waitForGesture(waiting) {
        const change = waiting ? 'addEventListener' : 'removeEventListener';
        document[change]('click', onFirstGesture);
        document[change]('keydown', onFirstGesture);
    }

    function start() {
        // Depois de um erro, recarrega a faixa para tentar de novo.
        if (audio.error) load(index);
        waitForGesture(false);
        wantsToPlay = true;
        player.classList.add('is-bar');
        audio.play().catch(error => {
            // AbortError só indica que a faixa foi trocada antes de começar a tocar.
            if (error.name === 'AbortError') return;
            if (error.name !== 'NotAllowedError') return fail();
            wantsToPlay = false;
            waitForGesture(true);
        });
    }

    function play() {
        save('on');
        start();
    }

    function pause() {
        save('off');
        waitForGesture(false);
        wantsToPlay = false;
        audio.pause();
    }

    function goTo(nextIndex) {
        load(nextIndex);
        if (wantsToPlay) start();
    }

    function next() {
        history.push(index);
        // No aleatório, sorteia qualquer faixa menos a atual.
        const step = shuffle && tracks.length > 1 ? 1 + Math.floor(Math.random() * (tracks.length - 1)) : 1;
        goTo((index + step) % tracks.length);
    }

    function previous() {
        if (audio.currentTime > restartThreshold) audio.currentTime = 0;
        else goTo(history.pop() ?? (index - 1 + tracks.length) % tracks.length);
    }

    function setExpanded(expanded) {
        player.classList.toggle('is-expanded', expanded);
        button('expand').setAttribute('aria-expanded', expanded);
        button('expand').setAttribute('aria-label', expanded ? 'Menos controles' : 'Mais controles');
    }

    const actions = {
        previous,
        next,
        toggle: () => audio.paused ? play() : pause(),
        shuffle() {
            shuffle = !shuffle;
            button('shuffle').setAttribute('aria-pressed', shuffle);
        },
        expand: () => setExpanded(!player.classList.contains('is-expanded')),
        // No celular, o player sai da barra e volta para o lugar dele no fim da página.
        close() {
            pause();
            audio.currentTime = 0;
            setExpanded(false);
            player.classList.remove('is-bar');
        },
    };

    player.addEventListener('click', event => {
        const clicked = event.target.closest('[data-action]');
        if (clicked) actions[clicked.dataset.action]();
    });

    audio.addEventListener('play', showPlaying);
    audio.addEventListener('pause', showPlaying);
    audio.addEventListener('timeupdate', showTime);
    audio.addEventListener('loadedmetadata', showTime);
    audio.addEventListener('ended', next);
    audio.addEventListener('error', fail);

    // Controles da tela de bloqueio e do teclado multimídia.
    if ('mediaSession' in navigator) {
        for (const [name, action] of Object.entries({ play, pause, nexttrack: next, previoustrack: previous })) {
            navigator.mediaSession.setActionHandler(name, action);
        }
    }

    load(Math.floor(Math.random() * tracks.length));
    player.classList.add('is-bar');
    player.hidden = false;
    if (!stopped) start();
})();
