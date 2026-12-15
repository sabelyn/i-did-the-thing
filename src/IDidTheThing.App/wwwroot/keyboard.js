(() => {
    const root = document.documentElement;
    let width = window.innerWidth;
    let fullHeight = window.innerHeight;

    window.addEventListener("resize", () => {
        if (window.innerWidth !== width) {
            width = window.innerWidth;
            fullHeight = window.innerHeight;
        }
        fullHeight = Math.max(fullHeight, window.innerHeight);
        root.classList.toggle("keyboard-open", window.innerHeight < fullHeight * 0.8);
    });
})();
