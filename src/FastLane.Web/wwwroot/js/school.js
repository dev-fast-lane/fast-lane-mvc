// School screen: hub -> help a student / study / exam. Content comes from data-school
// (Models/SchoolContent.cs). The exam is a normal form that GameController.Answer checks.
(function () {
    const root = document.querySelector('.school');
    if (!root) return;

    const data = JSON.parse(root.dataset.school);
    const stage = root.querySelector('.school-stage');
    const hasExam = root.dataset.hasExam === '1';
    const lockExam = true;           // the exam opens after the help step, since only then does it pay gold
    const EXAM_SECONDS = 60;

    const $ = (sel, from) => (from || root).querySelector(sel);
    const $$ = (sel, from) => Array.from((from || root).querySelectorAll(sel));

    // Scale the 960x540 stage to the panel width
    function fit() { stage.style.transform = 'scale(' + (root.clientWidth / 960) + ')'; }
    new ResizeObserver(fit).observe(root);
    fit();

    // Which steps are done, kept per school while the tab is open (the exam reloads the page)
    const storeKey = 'school-done-' + root.dataset.building;
    let done = { help: false, study: false, exam: false };
    try { done = Object.assign(done, JSON.parse(sessionStorage.getItem(storeKey) || '{}')); } catch (e) { }
    // The server decides if the help step counts in this school's current cycle (see MoneyService)
    done.help = root.dataset.helpPaid === '1';
    if (!done.help) done.study = false;
    function markDone(step) {
        done[step] = true;
        try { sessionStorage.setItem(storeKey, JSON.stringify(done)); } catch (e) { }
        renderSteps();
    }

    const labels = { help: ['1 · HJELP ELEV', 'FERDIG'], study: ['2 · STUDER', 'FERDIG'], exam: ['3 · EKSAMEN', 'BESTÅTT'] };
    function renderSteps() {
        $$('.sc-step').forEach(el => el.classList.toggle('done', done[el.dataset.step]));
        $$('[data-tag]').forEach(el => {
            const k = el.dataset.tag;
            el.textContent = labels[k][done[k] ? 1 : 0];
            el.classList.toggle('done', done[k]);
        });
        $('[data-help-bubble] span').textContent = done.help ? 'Takk! Nå virker det.' : 'Hjelp! Koden min virker ikke.';
    }

    function show(view) {
        clearInterval(examTimer);
        $$('.sc-view').forEach(v => v.hidden = v.dataset.view !== view);
        $('.sc-top').hidden = view === 'exam';
        const exitBtn = document.querySelector('.exit-btn');
        if (exitBtn) exitBtn.hidden = view !== 'hub';
        if (view === 'hub') closeLady();
    }

    // ---- Hub ----
    const ladyAsk = $('[data-lady-ask]'), ladyIdle = $('[data-lady-idle]');
    function closeLady() { ladyAsk.hidden = true; ladyIdle.hidden = false; }
    function openLady() {
        const can = hasExam && (!lockExam || done.help);
        $('[data-can-exam]').hidden = !can;
        $('[data-cant-exam]').hidden = can;
        ladyAsk.hidden = false; ladyIdle.hidden = true;
    }

    root.addEventListener('click', e => {
        const go = e.target.closest('[data-go]');
        if (go) {
            const v = go.dataset.go;
            if (v === 'lady') openLady();
            else { if (v === 'help') startHelp(); if (v === 'study') resetStudy(); show(v); }
        }
        if (e.target.closest('[data-close-lady]')) closeLady();
        if (e.target.closest('[data-start-exam]')) startExam();
    });

    // Gold for helping the student; the server answers with the new total
    function reward() {
        const token = root.querySelector('input[name=__RequestVerificationToken]');
        fetch('/Game/Reward', {
            method: 'POST',
            headers: { 'Content-Type': 'application/x-www-form-urlencoded' },
            body: new URLSearchParams({ buildingId: root.dataset.building, __RequestVerificationToken: token ? token.value : '' })
        }).then(r => r.ok ? r.json() : null)
          .then(j => { if (j && window.fastLaneMoney) window.fastLaneMoney.set(j.money, j.delta); })
          .catch(() => { });
    }

    // ---- Step 1: help a student ----
    let wrong = [], solved = false;
    function startHelp() { wrong = []; solved = false; renderHelp(); }
    function renderHelp() {
        $('[data-help-ask]').textContent = data.helpAsk;
        $('[data-help-file]').textContent = data.helpFile;
        const box = $('[data-help-lines]');
        box.textContent = '';
        data.helpLines.forEach((text, i) => {
            const isBug = i === data.helpBugIndex;
            const row = document.createElement('div');
            row.className = 'sc-line' + (solved && isBug ? ' bug' : wrong.includes(i) ? ' wrong' : '');
            row.innerHTML = '<span class="n"></span><span class="t"></span><span class="m"></span>';
            row.children[0].textContent = i + 1;
            row.children[1].textContent = text;
            row.children[2].textContent = solved && isBug ? 'FEILEN' : wrong.includes(i) ? 'IKKE HER' : '';
            row.addEventListener('click', () => {
                if (solved || wrong.includes(i)) return;
                if (isBug) { solved = true; if (!done.help) reward(); markDone('help'); } else wrong.push(i);
                renderHelp();
            });
            box.appendChild(row);
        });
        $('[data-help-found]').hidden = !solved;
        $('[data-help-found]').textContent = 'FUNNET! +30 GULL';
        const t = $('[data-help-text]');
        t.textContent = solved ? data.helpFix : 'Les koden og finn linjen som gir feil.';
        t.classList.toggle('found', solved);
    }

    // ---- Step 2: study ----
    let sq;
    function resetStudy() {
        sq = { phase: 'intro', qs: [], i: 0, answered: false, results: [] };
        renderStudy();
    }
    function pick3(n) {
        const a = [...Array(n).keys()];
        for (let i = a.length - 1; i > 0; i--) { const j = Math.floor(Math.random() * (i + 1)); [a[i], a[j]] = [a[j], a[i]]; }
        return a.slice(0, 3);
    }
    function startStudy() {
        sq = { phase: 'q', qs: pick3(data.studyPool.length), i: 0, answered: false, results: [] };
        renderStudy();
    }
    function answer(right, picked) {
        if (sq.answered) return;
        sq.answered = true; sq.right = right; sq.picked = picked;
        sq.results.push(right);
        renderStudy();
    }
    function checkFill() {
        const cur = data.studyPool[sq.qs[sq.i]], input = $('[data-study-input]');
        const v = input.value.trim();
        if (sq.answered || !v) return;
        sq.value = v;
        answer(cur.answer.includes(v.toLowerCase()));
    }
    function nextStudy() {
        if (sq.i >= 2) { sq.phase = 'done'; markDone('study'); }
        else { sq.i++; sq.answered = false; sq.picked = null; sq.value = ''; }
        renderStudy();
    }

    function renderStudy() {
        $('[data-study-topic]').textContent = data.studyTopic;
        $('[data-study-text]').textContent = data.studyText;
        $('[data-study-code]').textContent = data.studyCode;
        $$('[data-study-phase]').forEach(p => p.hidden = p.dataset.studyPhase !== sq.phase);

        const pips = $('[data-study-pips]');
        pips.textContent = '';
        [0, 1, 2].forEach(i => {
            const d = document.createElement('div');
            const r = sq.results[i];
            d.style.background = r === true ? '#38b764' : r === false ? '#b13e53' : (sq.phase === 'q' && i === sq.i ? '#73eff7' : '#1a1c2c');
            pips.appendChild(d);
        });

        if (sq.phase === 'done') { $('[data-study-score]').textContent = sq.results.filter(Boolean).length + '/3 RIKTIGE'; return; }
        if (sq.phase !== 'q') return;

        const cur = data.studyPool[sq.qs[sq.i]];
        $('[data-study-n]').textContent = 'OPPGAVE ' + (sq.i + 1) + ' AV 3';
        $('[data-study-type]').textContent = { fill: 'FYLL INN', output: 'HVA SKRIVES UT?', tf: 'SANT ELLER USANT' }[cur.type];
        $('[data-study-prompt]').textContent = cur.prompt;
        const code = $('[data-study-qcode]');
        code.hidden = !cur.code; code.textContent = cur.code || '';

        const fill = $('[data-study-fill]'), input = $('[data-study-input]'), check = $('[data-study-check]');
        fill.hidden = cur.type !== 'fill';
        if (cur.type === 'fill') {
            if (!sq.answered && input.dataset.q !== String(sq.i) + sq.qs.join()) { input.value = ''; }
            input.dataset.q = String(sq.i) + sq.qs.join();
            input.disabled = sq.answered;
            input.classList.toggle('right', sq.answered && sq.right);
            input.classList.toggle('wrong', sq.answered && !sq.right);
            check.hidden = sq.answered;
            check.classList.toggle('ready', !!input.value.trim());
            if (!sq.answered) input.focus();
        }

        const opts = $('[data-study-opts]');
        opts.hidden = cur.type === 'fill';
        opts.textContent = '';
        if (cur.type !== 'fill') {
            const list = cur.type === 'tf' ? ['SANT', 'USANT'] : cur.options;
            const corr = cur.type === 'tf' ? (cur.correctBool ? 0 : 1) : cur.correct;
            list.forEach((text, i) => {
                const b = document.createElement('button');
                b.type = 'button'; b.className = 'sc-opt'; b.disabled = sq.answered;
                b.innerHTML = '<span></span><small></small>';
                b.firstChild.textContent = text;
                if (sq.answered) {
                    if (i === corr) { b.classList.add('right'); b.lastChild.textContent = 'RIKTIG'; }
                    else if (i === sq.picked) { b.classList.add('picked'); b.lastChild.textContent = 'DITT SVAR'; }
                    else b.classList.add('dim');
                }
                b.addEventListener('click', () => answer(i === corr, i));
                opts.appendChild(b);
            });
        }

        const res = $('[data-study-result]');
        res.hidden = !sq.answered;
        if (sq.answered) {
            const corrText = cur.type === 'fill' ? cur.answer[0] : cur.type === 'tf' ? (cur.correctBool ? 'sant' : 'usant') : cur.options[cur.correct];
            const badge = $('[data-study-res]');
            badge.textContent = sq.right ? 'RIKTIG' : 'FEIL';
            badge.classList.toggle('bad', !sq.right);
            const fb = $('[data-study-feedback]');
            fb.textContent = sq.right ? cur.explanation : 'Riktig svar: ' + corrText + '. ' + cur.explanation;
            fb.style.color = '#f4f4f4';
        }
    }

    $$('[data-study-start]').forEach(b => b.addEventListener('click', startStudy));
    $('[data-study-next]').addEventListener('click', nextStudy);
    $('[data-study-check]').addEventListener('click', checkFill);
    $('[data-study-input]').addEventListener('input', () => $('[data-study-check]').classList.toggle('ready', !!$('[data-study-input]').value.trim()));
    $('[data-study-input]').addEventListener('keydown', e => {
        if (e.key !== 'Enter') return;
        e.preventDefault();
        sq.answered ? nextStudy() : checkFill();
    });

    // ---- Step 3: exam ----
    let examTimer = null;
    function startExam() {
        if (!hasExam) return;
        show('exam');
        const form = $('.sc-sheet'), submit = $('.sc-submit'), timer = $('.sc-timer');
        let t = EXAM_SECONDS;
        const tick = () => {
            $('[data-timer-text]').textContent = '00:' + String(t).padStart(2, '0');
            $('[data-timer-bar]').style.width = (t / EXAM_SECONDS * 100) + '%';
            timer.classList.toggle('low', t <= 15);
        };
        tick();
        examTimer = setInterval(() => {
            t--; tick();
            if (t > 0) return;
            clearInterval(examTimer);
            // Time is up: hand in what is chosen, or leave the exam if nothing is
            if (form.querySelector('input[name=chosenIndex]:checked')) form.submit();
            else show('hub');
        }, 1000);
        form.addEventListener('change', () => { submit.disabled = !form.querySelector('input[name=chosenIndex]:checked'); });
    }

    renderSteps();
    resetStudy();
    show('hub');
})();
