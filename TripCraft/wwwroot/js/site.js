// TripCraft UI Interactions

document.addEventListener("DOMContentLoaded", () => {
    // 1. Wishlist / Saved Package Heart Toggle
    const wishButtons = document.querySelectorAll(".tc-wish-btn");
    const savedBadge = document.getElementById("tcSavedCount");
    const storageKey = "tripcraft_saved_packages";

    const getSaved = () => {
        try {
            return JSON.parse(localStorage.getItem(storageKey) || "[]");
        } catch {
            return [];
        }
    };

    const updateBadge = (items) => {
        if (savedBadge) {
            savedBadge.textContent = items.length.toString();
        }
    };

    let savedPackages = getSaved();
    updateBadge(savedPackages);

    wishButtons.forEach((btn) => {
        const pkgId = btn.getAttribute("data-pkg");
        if (pkgId && savedPackages.includes(pkgId)) {
            btn.classList.add("saved");
        }

        btn.addEventListener("click", () => {
            if (!pkgId) return;
            if (savedPackages.includes(pkgId)) {
                savedPackages = savedPackages.filter((id) => id !== pkgId);
                btn.classList.remove("saved");
            } else {
                savedPackages.push(pkgId);
                btn.classList.add("saved");
            }
            localStorage.setItem(storageKey, JSON.stringify(savedPackages));
            updateBadge(savedPackages);
        });
    });

    // 2. Trusted Partners Strip Scroll Buttons
    const partnersList = document.getElementById("tcPartnersList");
    const prevBtn = document.getElementById("tcPartnerPrev");
    const nextBtn = document.getElementById("tcPartnerNext");

    if (partnersList && prevBtn && nextBtn) {
        prevBtn.addEventListener("click", () => {
            partnersList.scrollBy({ left: -160, behavior: "smooth" });
        });
        nextBtn.addEventListener("click", () => {
            partnersList.scrollBy({ left: 160, behavior: "smooth" });
        });
    }

    // 3. Deals & Offers Category Filter Tabs
    const offerTabs = document.querySelectorAll("[data-offer-filter]");
    const offerCards = document.querySelectorAll("#tcOffersGrid [data-offer-cat]");

    if (offerTabs.length && offerCards.length) {
        offerTabs.forEach((tab) => {
            tab.addEventListener("click", () => {
                const filter = tab.getAttribute("data-offer-filter");
                offerTabs.forEach((t) => t.classList.remove("active"));
                tab.classList.add("active");

                offerCards.forEach((card) => {
                    const cat = card.getAttribute("data-offer-cat");
                    if (filter === "all" || cat === filter) {
                        card.classList.remove("d-none");
                    } else {
                        card.classList.add("d-none");
                    }
                });
            });
        });
    }
});
