(() => {
    const nav = document.querySelector('.academic-nav');
    const updateNav = () => nav?.classList.toggle('is-scrolled', window.scrollY > 12);
    updateNav();
    window.addEventListener('scroll', updateNav, { passive: true });

    document.querySelectorAll('[data-confirm]').forEach(element => {
        element.addEventListener('click', event => {
            if (!window.confirm(element.getAttribute('data-confirm'))) event.preventDefault();
        });
    });
})();
