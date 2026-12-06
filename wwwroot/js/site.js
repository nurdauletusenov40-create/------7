document.querySelectorAll(".notice-close").forEach((button) => {
    button.addEventListener("click", () => button.closest(".notice")?.remove());
});

document.querySelectorAll(".upload-file-input").forEach((input) => {
    input.addEventListener("change", () => {
        const label = input.closest(".upload-card")?.querySelector("[data-upload-name]");
        if (label) {
            label.textContent = input.files?.[0]?.name ?? "Файл таңдалмады";
        }
    });
});
