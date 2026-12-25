document.addEventListener("DOMContentLoaded", () => {
    const cards = Array.from(document.querySelectorAll(".card-frame"));
    const rightPanelContent = document.querySelector(".right-panel-content");
    const actionControls = Array.from(document.querySelectorAll("[data-action]"));
    let selectedIndex = -1;

    function selectCard(index) {
        if (index < 0 || index >= cards.length) {
            return;
        }

        cards.forEach((card) => card.classList.remove("is-selected"));

        selectedIndex = index;
        const activeCard = cards[selectedIndex];
        activeCard.classList.add("is-selected");
        activeCard.scrollIntoView({ behavior: "smooth", block: "nearest" });

        const cardId = activeCard.dataset.id;
        if (rightPanelContent) {
            rightPanelContent.innerHTML = `
                <p>ВЫБРАНА РАМКА: #${cardId}</p>
                <p>Стрелки — навигация</p>
                <p>Esc — сбросить выбор</p>
            `;
        }
    }

    function clearSelection() {
        cards.forEach((card) => card.classList.remove("is-selected"));
        selectedIndex = -1;

        if (rightPanelContent) {
            rightPanelContent.innerHTML = `
                <p>ПРИКОЛЬНЫЙ ТЕКСТ,</p>
                <p>КОТОРЫЙ ЕЩЁ НЕ ПОЯВИЛСЯ</p>
            `;
        }
    }

    actionControls.forEach((control) => {
        control.addEventListener("click", () => {
            const action = control.dataset.action;
            if (!rightPanelContent) {
                return;
            }

            if (action === "filters") {
                rightPanelContent.innerHTML = `
                    <p>ФИЛЬТРЫ</p>
                    <p>Активные фильтры: нет</p>
                    <p>Esc — сбросить</p>
                `;
            } else if (action === "settings") {
                rightPanelContent.innerHTML = `
                    <p>НАСТРОЙКИ</p>
                    <p>Режим макета: каркас</p>
                    <p>Esc — сбросить</p>
                `;
            }
        });
    });

    cards.forEach((card, index) => {
        card.addEventListener("click", () => selectCard(index));
    });

    document.addEventListener("keydown", (event) => {
        if (event.key === "Escape") {
            clearSelection();
            return;
        }

        if (selectedIndex === -1) {
            return;
        }

        if (event.key === "ArrowRight") {
            selectCard(selectedIndex + 1);
        } else if (event.key === "ArrowLeft") {
            selectCard(selectedIndex - 1);
        } else if (event.key === "ArrowDown") {
            selectCard(selectedIndex + 3);
        } else if (event.key === "ArrowUp") {
            selectCard(selectedIndex - 3);
        }
    });
});