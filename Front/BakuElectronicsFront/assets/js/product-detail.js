"use strict";

// Product Detail
window.changeMainImage = function(element, imageUrl) {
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