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

    const setMenuOpen = (open) => {
        const header = document.querySelector('[data-site-header]');
        if (!header) return;
        header.toggleAttribute('data-open', open);
        header.querySelector('[data-menu-toggle]')?.setAttribute('aria-expanded', String(open));
    };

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
            return;
        }

        if (target.closest('[data-menu-toggle]')) {
            const header = document.querySelector('[data-site-header]');
            setMenuOpen(!header?.hasAttribute('data-open'));
            return;
        }

        // Any other click (a menu link, or outside the menu) closes it.
        setMenuOpen(false);
    });

    document.addEventListener('keydown', (event) => {
        if (event.key === 'Escape') setMenuOpen(false);
    });
})();
