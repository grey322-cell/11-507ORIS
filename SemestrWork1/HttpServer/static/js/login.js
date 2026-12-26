document.addEventListener("DOMContentLoaded", () => {
    const backBtn = document.getElementById("back-btn");
    const nextBtn = document.getElementById("next-btn");
    const helperText = document.getElementById("helper-text");

    if (backBtn) {
        backBtn.disabled = false;
        backBtn.removeAttribute("aria-disabled");

        if (backBtn.tagName !== "A") {
            backBtn.type = "button";
            backBtn.addEventListener("click", () => {
                window.location.href = "/";
            });
        }
    }

    if (nextBtn) {
        nextBtn.type = "submit";
        nextBtn.disabled = false;
        nextBtn.removeAttribute("aria-disabled");
    }

    if (helperText) {
        helperText.textContent = "Enter или «Далее» для входа";
    }
});