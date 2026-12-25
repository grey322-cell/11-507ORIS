document.addEventListener("DOMContentLoaded", () => {
    const form = document.querySelector(".login-form");
    const input = document.getElementById("auth-input");
    const backBtn = document.getElementById("back-btn");
    const nextBtn = document.getElementById("next-btn");
    const helperText = document.getElementById("helper-text");

    if (backBtn) {
        backBtn.type = "button";
        backBtn.disabled = true;
        backBtn.setAttribute("aria-disabled", "true");
        backBtn.addEventListener("click", (event) => {
            event.preventDefault();
        });
    }

    if (nextBtn) {
        nextBtn.type = "button";
        nextBtn.disabled = true;
        nextBtn.setAttribute("aria-disabled", "true");
        nextBtn.addEventListener("click", (event) => {
            event.preventDefault();
        });
    }

    if (form) {
        form.addEventListener("submit", (event) => {
            event.preventDefault();
        });
    }

    if (input) {
        input.addEventListener("keydown", (event) => {
            if (event.key === "Enter") {
                event.preventDefault();
            }
        });
    }

    if (helperText) {
        helperText.textContent = "Кнопки временно отключены";
    }
});