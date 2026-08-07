document.addEventListener("DOMContentLoaded", function () {

    // ---------- Dark Mode ----------
    const toggleBtn = document.getElementById("darkToggle");

    if (toggleBtn) {
        // restore saved mode
        const saved = localStorage.getItem("darkMode");
        if (saved === "true") {
            document.body.classList.add("dark-mode");
        }

        toggleBtn.addEventListener("click", function () {
            document.body.classList.toggle("dark-mode");
            localStorage.setItem("darkMode", document.body.classList.contains("dark-mode"));
        });
    }

    // ---------- Animated Counters ----------
    const counters = document.querySelectorAll(".counter");

    counters.forEach(counter => {
        counter.innerText = "0";

        const updateCounter = () => {
            const target = Number(counter.getAttribute("data-target")) || 0;
            const current = Number(counter.innerText) || 0;
            const increment = Math.max(1, Math.floor(target / 40));

            if (current < target) {
                counter.innerText = String(Math.min(target, current + increment));
                setTimeout(updateCounter, 20);
            } else {
                counter.innerText = String(target);
            }
        };

        updateCounter();
    });

});