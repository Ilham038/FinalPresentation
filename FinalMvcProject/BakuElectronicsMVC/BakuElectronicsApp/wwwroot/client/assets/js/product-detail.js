"use strict";

// Product Detail
window.changeMainImage = function (element, imageUrl) {
    const mainImage = document.getElementById('mainProductImage');
    if (mainImage) {
        mainImage.style.opacity = '0';
        setTimeout(() => {
            mainImage.src = imageUrl;
            mainImage.style.opacity = '1';
        }, 150);
    }

    const thumbnails = document.querySelectorAll('.thumbnails-track .thumb-item');
    thumbnails.forEach(thumb => thumb.classList.remove('active'));
    element.classList.add('active');
};


// Product Features Read More / Read Less
document.addEventListener("DOMContentLoaded", function () {
    const wrappers = document.querySelectorAll(".features-section .text-collapse-wrapper");

    wrappers.forEach(wrapper => {
        const btn = wrapper.parentElement.querySelector(".read-more-btn");
        if (!btn) return;

        const btnText = btn.querySelector(".btn-text");
        const collapsedHeight = parseInt(window.getComputedStyle(wrapper).maxHeight) || 230;

        const checkNeedToggle = () => {
            wrapper.classList.remove("expanded");
            wrapper.style.maxHeight = collapsedHeight + "px";
            btn.classList.remove("less");

            if (btnText) {
                btnText.textContent = "Daha çox oxu";
            }

            const fullHeight = wrapper.scrollHeight;

            if (fullHeight <= collapsedHeight + 4) {
                wrapper.classList.add("no-toggle");
                wrapper.style.maxHeight = "none";
                btn.classList.add("hidden");
            } else {
                wrapper.classList.remove("no-toggle");
                btn.classList.remove("hidden");
                wrapper.style.maxHeight = collapsedHeight + "px";
            }
        };

        checkNeedToggle();

        btn.addEventListener("click", function () {
            if (btn.classList.contains("hidden")) return;

            const isExpanded = wrapper.classList.contains("expanded");
            const fullHeight = wrapper.scrollHeight;

            if (!isExpanded) {
                wrapper.classList.add("expanded");
                wrapper.style.maxHeight = fullHeight + "px";
                btn.classList.add("less");

                if (btnText) {
                    btnText.textContent = "Daha az oxu";
                }
            } else {
                wrapper.classList.remove("expanded");
                wrapper.style.maxHeight = collapsedHeight + "px";
                btn.classList.remove("less");

                if (btnText) {
                    btnText.textContent = "Daha çox oxu";
                }
            }
        });

        window.addEventListener("resize", checkNeedToggle);
    });
});