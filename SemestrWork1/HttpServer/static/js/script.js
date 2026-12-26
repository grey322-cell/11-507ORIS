document.addEventListener("DOMContentLoaded", () => {
    const COLUMNS = 3;
    const cards = Array.from(document.querySelectorAll(".card-frame"));
    const leftPanel = document.querySelector(".left-panel");
    const rightPanel = document.querySelector(".right-panel-content");
    const search = document.getElementById("card-search");
    const selects = Array.from(document.querySelectorAll("select[data-filter]"));
    const emptyMessage = document.getElementById("filters-empty");
    let selected = null;

    const visibleCards = () => cards.filter((card) => !card.hidden);

    function showInfo(lines) {
        rightPanel.replaceChildren(...lines.map((text) => {
            const p = document.createElement("p");
            p.textContent = text;
            return p;
        }));
    }

    function showDefaultInfo() {
        const active = selects
            .filter((s) => s.value)
            .map((s) => `${s.parentElement.firstChild.textContent.trim()}: ${s.value}`);

        if (active.length || search.value.trim()) {
            showInfo(["ФИЛЬТРЫ", ...active, `Найдено карт: ${visibleCards().length}`]);
        } else {
            showInfo(["ПРИКОЛЬНЫЙ ТЕКСТ,", "КОТОРЫЙ ЕЩЁ НЕ ПОЯВИЛСЯ"]);
        }
    }

    function selectCard(card) {
        if (!card) return;
        selected?.classList.remove("is-selected");
        selected = card;
        card.classList.add("is-selected");
        card.scrollIntoView({ behavior: "smooth", block: "nearest" });
        showInfo([`ВЫБРАНА КАРТА: ${card.dataset.name}`, "Стрелки — навигация", "Esc — сбросить выбор"]);
    }

    function clearSelection() {
        selected?.classList.remove("is-selected");
        selected = null;
        showDefaultInfo();
    }

    // Поиск и фильтры накладываются друг на друга
    function applyFilters() {
        const query = search.value.trim().toLowerCase();
        cards.forEach((card) => {
            const match = (card.dataset.name || "").toLowerCase().includes(query)
                && selects.every((s) => !s.value || card.dataset[s.dataset.filter] === s.value);
            card.hidden = !match;
        });
        emptyMessage.hidden = visibleCards().length > 0;
        clearSelection();
    }

    // Варианты в списках берутся из самих карт
    selects.forEach((select) => {
        const values = new Set(cards.map((c) => c.dataset[select.dataset.filter]).filter(Boolean));
        [...values]
            .sort((a, b) => a.localeCompare(b, "ru", { numeric: true }))
            .forEach((value) => select.add(new Option(value, value)));
        select.addEventListener("change", applyFilters);
    });

    search.addEventListener("input", applyFilters);

    document.getElementById("filters-reset").addEventListener("click", () => {
        selects.forEach((s) => { s.value = ""; });
        applyFilters();
    });

    document.querySelectorAll("[data-toggle]").forEach((button) => {
        button.addEventListener("click", () => {
            const box = document.getElementById(button.dataset.toggle);
            box.hidden = !box.hidden;
            document.querySelectorAll(`[data-toggle="${box.id}"]`)
                .forEach((b) => b.setAttribute("aria-expanded", String(!box.hidden)));
            leftPanel.classList.toggle("is-pinned", !!leftPanel.querySelector(".drawer-box:not([hidden])"));
            if (box.id === "search-box" && !box.hidden) search.focus();
        });
    });

    document.querySelectorAll('[data-action="settings"]').forEach((button) => {
        button.addEventListener("click", () => showInfo(["НАСТРОЙКИ", "Режим макета: каркас", "Esc — сбросить"]));
    });

    cards.forEach((card) => card.addEventListener("click", () => selectCard(card)));

    document.addEventListener("keydown", (event) => {
        // В поле поиска и списках стрелки работают как обычно
        if (event.target.matches("input, select")) return;

        if (event.key === "Escape") {
            clearSelection();
            return;
        }

        const steps = { ArrowRight: 1, ArrowLeft: -1, ArrowDown: COLUMNS, ArrowUp: -COLUMNS };
        if (selected && event.key in steps) {
            event.preventDefault();
            const list = visibleCards();
            selectCard(list[list.indexOf(selected) + steps[event.key]]);
        }
    });
});