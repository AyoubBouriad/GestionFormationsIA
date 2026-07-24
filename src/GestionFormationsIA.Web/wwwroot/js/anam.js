(() => {
    const host = document.querySelector('[data-anam-host]');
    if (!host) return;

    const loading = host.querySelector('[data-anam-loading]');
    const error = host.querySelector('[data-anam-error]');
    const script = document.querySelector('[data-anam-script]');
    let settled = false;

    const ready = () => {
        if (settled) return;
        settled = true;
        loading?.setAttribute('hidden', '');
        host.classList.add('is-ready');
    };

    const failed = () => {
        if (settled) return;
        settled = true;
        loading?.setAttribute('hidden', '');
        if (error) error.hidden = false;
        host.classList.add('has-error');
    };

    script?.addEventListener('error', failed, { once: true });
    if (window.customElements?.get('anam-agent')) ready();
    else if (window.customElements) customElements.whenDefined('anam-agent').then(ready).catch(failed);

    window.setTimeout(() => {
        if (!window.customElements?.get('anam-agent')) failed();
    }, 20000);
})();
