(() => {
    const scrollKey = 'bytech:scroll';
    const openJobsKey = 'bytech:open-jobs';

    // The profile's experience boxes. They open without script; this adds the "show all"
    // button and keeps the same boxes open when the language is switched.
    const jobs = [...document.querySelectorAll('[data-job]')];
    const toggleAll = document.querySelector('[data-toggle-all]');

    const updateToggleAll = () => {
        const allOpen = jobs.every((job) => job.open);
        toggleAll.textContent = allOpen ? toggleAll.dataset.labelClose : toggleAll.dataset.labelOpen;
    };

    if (toggleAll && jobs.length > 0) {
        try {
            const openIds = JSON.parse(sessionStorage.getItem(openJobsKey) ?? 'null');
            sessionStorage.removeItem(openJobsKey);
            if (openIds) jobs.forEach((job) => { job.open = openIds.includes(job.id); });
        } catch {
            // Storage can be blocked; the boxes then start as the page was sent.
        }

        updateToggleAll();
        toggleAll.hidden = false;
        toggleAll.addEventListener('click', () => {
            const open = !jobs.every((job) => job.open);
            jobs.forEach((job) => { job.open = open; });
        });
        jobs.forEach((job) => job.addEventListener('toggle', updateToggleAll));
    }

    // Switching language reloads the page; land on the same spot as before.
    try {
        const saved = sessionStorage.getItem(scrollKey);
        sessionStorage.removeItem(scrollKey);
        const fraction = saved === null ? 0 : parseFloat(saved);
        if (fraction > 0) {
            const max = document.documentElement.scrollHeight - window.innerHeight;
            window.scrollTo({ top: fraction * max, behavior: 'instant' });
        }
    } catch {
        // Storage can be blocked; the page then simply starts at the top.
    }

    document.addEventListener('click', (event) => {
        const target = event.target instanceof Element ? event.target : null;
        if (!target) return;

        if (target.closest('[data-lang-toggle]')) {
            try {
                const max = document.documentElement.scrollHeight - window.innerHeight;
                sessionStorage.setItem(scrollKey, max > 0 ? String(window.scrollY / max) : '0');
                if (jobs.length > 0) {
                    sessionStorage.setItem(openJobsKey, JSON.stringify(jobs.filter((job) => job.open).map((job) => job.id)));
                }
            } catch {
                // See above.
            }
        }
    });

    // The sticky header: see-through at the very top, solid once the page has scrolled. Its
    // height goes to --head-h, which app.css uses so that a jump to a section is not hidden.
    const header = document.querySelector('[data-site-header]');
    if (!header) return;

    const links = [...header.querySelectorAll('[data-section-link]')];
    const sections = links.map((link) => document.getElementById(link.hash.slice(1)));
    const row = header.querySelector('.subnav-row');
    let marked = null;

    // The section in view is the last one whose top has passed just below the header; at the
    // very end of the page it is the last one, which may be too short to get that far.
    const markSection = () => {
        const line = header.offsetHeight + 80;
        let index = -1;
        sections.forEach((section, i) => {
            if (section && section.getBoundingClientRect().top <= line) index = i;
        });
        const atEnd = window.innerHeight + window.scrollY >= document.documentElement.scrollHeight - 4;
        if (atEnd && sections.length > 0) index = sections.length - 1;

        const link = links[index] ?? null;
        if (link === marked) return;
        marked?.removeAttribute('aria-current');
        link?.setAttribute('aria-current', 'location');
        marked = link;

        // On a narrow screen the row scrolls sideways; keep the marked link in sight.
        if (link && row && row.scrollWidth > row.clientWidth) {
            row.scrollTo({ left: link.offsetLeft - row.offsetLeft - 20, behavior: 'smooth' });
        }
    };

    const update = () => {
        header.toggleAttribute('data-top', window.scrollY < 8);
        markSection();
    };

    const measure = () => {
        document.documentElement.style.setProperty('--head-h', `${header.offsetHeight}px`);
    };

    measure();
    update();
    window.addEventListener('scroll', update, { passive: true });
    window.addEventListener('resize', () => { measure(); update(); });
})();
