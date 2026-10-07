// Scales the 960x540 character screen (Views/Shared/_CharacterScreen.cshtml) to the panel width
(function () {
    const root = document.querySelector('.char-screen');
    if (!root) return;
    const stage = root.querySelector('.cs-stage');
    const fit = () => { stage.style.transform = 'scale(' + (root.clientWidth / 960) + ')'; };
    new ResizeObserver(fit).observe(root);
    fit();
})();
