
document.addEventListener("DOMContentLoaded", () => {

    // DOM Elements
    const searchInput = document.querySelector(".search-box input");
    const continueCards = document.querySelectorAll(".continue-card");
    const menuItems = document.querySelectorAll(".menu-item");
    const addButton = document.querySelector(".primary-btn");
    const notificationButton = document.querySelector(".notification-btn");
    const continueGrid = document.querySelector(".continue-grid");


    // Search Movies and TV Shows
    searchInput.addEventListener("input", () => {

        const searchValue = searchInput.value.toLowerCase().trim();

        continueCards.forEach(card => {

            const title = card.querySelector("h3").textContent.toLowerCase();

            if (title.includes(searchValue)) {
                card.style.display = "";
            } else {
                card.style.display = "none";
            }

        });

    });


    // Sidebar Active Menu
    menuItems.forEach(item => {

        item.addEventListener("click", event => {

            event.preventDefault();

            menuItems.forEach(menu => {
                menu.classList.remove("active");
            });

            item.classList.add("active");

        });

    });


    // Add New Movie or TV Show
    addButton.addEventListener("click", () => {

        const title = prompt("Enter movie or TV show title:");

        if (!title || !title.trim()) {
            return;
        }

        const type = prompt("Enter type: Movie or TV Series");

        if (!type || !["movie", "tv series"].includes(type.trim().toLowerCase())) {
            alert("Please enter Movie or TV Series.");
            return;
        }

        const card = document.createElement("article");
        card.className = "continue-card";

        const poster = document.createElement("div");
        poster.className = "poster poster-one";

        const tag = document.createElement("span");
        tag.className = "poster-tag";
        tag.textContent = type.trim().toUpperCase();

        poster.appendChild(tag);

        const info = document.createElement("div");
        info.className = "continue-info";

        const details = document.createElement("div");

        const heading = document.createElement("h3");
        heading.textContent = title.trim();

        const description = document.createElement("p");
        description.textContent = "Newly added to Watchlog";

        details.appendChild(heading);
        details.appendChild(description);

        const progressText = document.createElement("span");
        progressText.className = "progress-text";
        progressText.textContent = "0%";

        info.appendChild(details);
        info.appendChild(progressText);

        const progressBar = document.createElement("div");
        progressBar.className = "progress-bar";

        const progressFill = document.createElement("div");
        progressFill.className = "progress-fill";
        progressFill.style.width = "0%";

        progressBar.appendChild(progressFill);

        card.appendChild(poster);
        card.appendChild(info);
        card.appendChild(progressBar);

        continueGrid.appendChild(card);

        alert(`${title.trim()} added successfully!`);

    });


    // Notification Button
    notificationButton.addEventListener("click", () => {
        alert("You're all caught up! No new notifications.");
    });


    // Dashboard Welcome Message
    console.log("Welcome to Watchlog!");
    console.log("Dashboard JavaScript loaded successfully.");

});
