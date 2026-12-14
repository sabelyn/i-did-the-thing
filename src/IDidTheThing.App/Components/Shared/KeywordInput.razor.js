export function init(input) {
    input.addEventListener("keydown", e => {
        const open = input.getAttribute("aria-expanded") === "true";
        if (e.key === "Enter" || (open && (e.key === "ArrowDown" || e.key === "ArrowUp" || e.key === "Escape"))) {
            e.preventDefault();
        }
    });
}

export function reveal(list, index) {
    const target = index >= 0 ? list.children[index] : list;
    target?.scrollIntoView({ block: "nearest" });
}

export function focusRemoveButton(list, input, index) {
    const buttons = list.querySelectorAll("button");
    if (buttons.length === 0) {
        input.focus();
        return;
    }
    buttons[Math.min(index, buttons.length - 1)].focus();
}
