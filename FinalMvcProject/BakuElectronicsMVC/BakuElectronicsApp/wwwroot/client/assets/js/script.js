"use strict";

document.addEventListener("DOMContentLoaded", function () {
    // --- Elements ---
    const header = document.getElementById("header");
    const hamburgerBtn = document.getElementById("hamburgerBtn");
    const sidebar = document.getElementById("sidebar");
    const sidebarClose = document.getElementById("sidebarClose");
    const overlay = document.getElementById("overlay");
    const themeToggleBtns = document.querySelectorAll("#themeToggle, #sidebarThemeToggle");
    const body = document.body;
    const savedTheme = localStorage.getItem("theme");

    // Mega Menu Elements
    const catalogBtn = document.getElementById('catalogBtn');
    const megaMenu = document.getElementById('megaMenu');
    const btnIconOpen = catalogBtn ? catalogBtn.querySelector('.btn-open') : null;
    const btnIconClose = catalogBtn ? catalogBtn.querySelector('.btn-close') : null;
    const menuItems = document.querySelectorAll('.menu-item');
    const contentPanels = document.querySelectorAll('.content-panel');

    //  Video Popup Elements
    const videoModal = document.getElementById('videoPopup');
    const videoIframe = document.getElementById('videoIframe');
    const youtubeLinkBtn = document.getElementById('viewOnYoutube');

    // Custom Slider Elements 
    const sliderTrack = document.getElementById('sliderTrack');
    const prevBtn = document.getElementById('sliderPrevBtn');
    const nextBtn = document.getElementById('sliderNextBtn');

    // UNIVERSAL DİNAMİC "Read More" Elements
    const readMoreButtons = document.querySelectorAll('.read-more-btn');

    // PRODUCT DETAIL Elements
    const reviewTrigger = document.getElementById('reviewTrigger');
    const reviewDropdown = document.getElementById('reviewDropdown');

    // Mobil Filter Sidebar Elements
    const mobileFilterBtn = document.getElementById('mobileFilterBtn');
    const filterSidebar = document.getElementById('filterSidebar');
    const closeFilterBtn = document.getElementById('closeFilterBtn');

    // Sort By Btns activate Elements
    const sortButtons = document.querySelectorAll('.sort-btn');

    // Sort By Btns activate logic
    if (sortButtons.length > 0) {
        sortButtons.forEach(btn => {
            btn.addEventListener('click', function() {
                sortButtons.forEach(b => b.classList.remove('active'));
                this.classList.add('active');
                
                // Note for backend : 
                // let sortValue = this.getAttribute('data-sort'); 
                // Backend da bura fetch atıb məhsulları həmin "sortValue"-ya görə (yeni, endirim) getirecem.
            });
        });
    }

    // Mobil Filter Sidebar Open/Close
    if (mobileFilterBtn && filterSidebar) {
        mobileFilterBtn.addEventListener('click', () => {
            filterSidebar.classList.add('active');
            if(overlay) overlay.classList.add('active');
            document.body.style.overflow = 'hidden';
        });

        const closeFilter = () => {
            filterSidebar.classList.remove('active');
            if(overlay) overlay.classList.remove('active');
            document.body.style.overflow = 'auto';
        };

        if(closeFilterBtn) closeFilterBtn.addEventListener('click', closeFilter);
        
        if(overlay) overlay.addEventListener('click', () => {
            if(filterSidebar.classList.contains('active')) {
                closeFilter();
            }
        });
    }

    // PRODUCT DETAIL Open/Close Logic
    if (reviewTrigger && reviewDropdown) {
        reviewTrigger.addEventListener('click', function(e) {
            e.stopPropagation();
            reviewDropdown.classList.toggle('show');
        });

        document.addEventListener('click', function(e) {
            if (!reviewTrigger.contains(e.target) && !reviewDropdown.contains(e.target)) {
                reviewDropdown.classList.remove('show');
            }
        });
    }

    // UNIVERSAL DİNAMİC "Read More" Logic
    if (readMoreButtons.length > 0) {
        readMoreButtons.forEach(btn => {
            const wrapper = btn.previousElementSibling;

            if (wrapper && wrapper.classList.contains('text-collapse-wrapper')) {
                const fullHeight = wrapper.scrollHeight;
                const collapsedHeight = parseInt(window.getComputedStyle(wrapper).maxHeight) || 150;
                if (fullHeight <= collapsedHeight) {
                    btn.style.display = 'none';
                }

                btn.addEventListener('click', function () {
                    const isExpanded = wrapper.classList.contains('expanded');

                    if (!isExpanded) {
                        wrapper.style.maxHeight = fullHeight + "px";
                        wrapper.classList.add('expanded');

                        this.textContent = "Daha az oxu";
                        this.classList.add('less');
                    } else {
                        wrapper.style.maxHeight = collapsedHeight + "px";
                        wrapper.classList.remove('expanded');

                        this.textContent = "Daha çox oxu";
                        this.classList.remove('less');
                    }
                });
            }
        });
    }

    // Custom Slider Logic 
    if (sliderTrack && prevBtn && nextBtn) {
        let isDragging = false;
        let startX, startScrollLeft, timeoutId;

        const slideItems = Array.from(sliderTrack.children);
        slideItems.slice(0, 2).forEach(slide => {
            let clone = slide.cloneNode(true);
            clone.classList.add('clone');
            sliderTrack.appendChild(clone);
        });
        slideItems.slice(-2).reverse().forEach(slide => {
            let clone = slide.cloneNode(true);
            clone.classList.add('clone');
            sliderTrack.prepend(clone);
        });

        setTimeout(() => {
            sliderTrack.style.scrollBehavior = 'auto';
            const firstRealSlide = sliderTrack.querySelector('.slide-item:not(.clone)');
            sliderTrack.scrollLeft = firstRealSlide.offsetLeft - 20;
        }, 50);

        const getSlideWidth = () => {
            const slide = sliderTrack.querySelector('.slide-item');
            const gap = parseInt(window.getComputedStyle(sliderTrack).gap) || 30;
            return slide.offsetWidth + gap;
        };

        nextBtn.addEventListener('click', () => {
            sliderTrack.style.scrollBehavior = 'smooth';
            sliderTrack.scrollLeft += getSlideWidth();
            autoPlayHandler();
        });

        prevBtn.addEventListener('click', () => {
            sliderTrack.style.scrollBehavior = 'smooth';
            sliderTrack.scrollLeft -= getSlideWidth();
            autoPlayHandler();
        });

        sliderTrack.addEventListener('scroll', () => {
            if (isDragging) return;

            const maxScrollLeft = sliderTrack.scrollWidth - sliderTrack.clientWidth;
            const slideWidth = getSlideWidth();

            if (sliderTrack.scrollLeft === 0) {
                sliderTrack.style.scrollBehavior = 'auto';
                sliderTrack.scrollLeft = sliderTrack.scrollWidth - (2 * sliderTrack.clientWidth);
            }
            else if (Math.ceil(sliderTrack.scrollLeft) >= maxScrollLeft) {
                sliderTrack.style.scrollBehavior = 'auto';
                sliderTrack.scrollLeft = sliderTrack.clientWidth;
            }
        });

        sliderTrack.addEventListener('mousedown', (e) => {
            isDragging = true;
            sliderTrack.classList.add('dragging');
            startX = e.pageX - sliderTrack.offsetLeft;
            startScrollLeft = sliderTrack.scrollLeft;
            sliderTrack.style.scrollBehavior = 'auto';
            clearTimeout(timeoutId);
        });

        sliderTrack.addEventListener('mousemove', (e) => {
            if (!isDragging) return;
            e.preventDefault();
            const x = e.pageX - sliderTrack.offsetLeft;
            const walk = (x - startX) * 1.5;
            sliderTrack.scrollLeft = startScrollLeft - walk;
        });

        const stopDragging = () => {
            isDragging = false;
            sliderTrack.classList.remove('dragging');
            sliderTrack.style.scrollBehavior = 'smooth';
            autoPlayHandler();
        };

        sliderTrack.addEventListener('mouseup', stopDragging);
        sliderTrack.addEventListener('mouseleave', stopDragging);

        const autoPlayHandler = () => {
            clearTimeout(timeoutId);
            timeoutId = setTimeout(() => {
                sliderTrack.style.scrollBehavior = 'smooth';
                sliderTrack.scrollLeft += getSlideWidth();
            }, 4000);
        };

        sliderTrack.addEventListener('mouseenter', () => clearTimeout(timeoutId));
        sliderTrack.addEventListener('mouseleave', autoPlayHandler);

        autoPlayHandler();
    }

    // Modal/Popup Logic
    if (videoModal) {
        document.querySelectorAll('.video-card').forEach(card => {
            card.addEventListener('click', function () {
                const videoUrl = this.getAttribute('data-video-url');
                videoIframe.src = videoUrl + "?autoplay=1";
                youtubeLinkBtn.href = videoUrl.replace('embed/', 'watch?v=');
            });
        });

        videoModal.addEventListener('hidden.bs.modal', function () {
            videoIframe.src = "";
        });
    }

    // Resize Logic
    window.addEventListener('resize', function () {
        if (window.innerWidth > 992) {
            if (sidebar.classList.contains('active')) {
                sidebar.classList.remove("active");
                overlay.classList.remove("active");
                hamburgerBtn.classList.remove("active");
                document.body.classList.remove("menu-open");
            }

            adjustMenuPosition();
        }
    });

    // Mega Menu Open/Close Logic
    if (catalogBtn && megaMenu) {
        const megaMenuContainer = document.getElementById('megaMenuContainer');
        let closeTimeout;
        catalogBtn.addEventListener('click', function (e) {
            e.stopPropagation();
            megaMenu.classList.toggle('active');
            updateCatalogButtonState();
        });

        // When out of the menu (mouseleave) close Logic
        if (megaMenuContainer) {
            megaMenuContainer.addEventListener('mouseleave', function () {
                closeTimeout = setTimeout(function () {
                    if (megaMenu.classList.contains('active')) {
                        megaMenu.classList.remove('active');
                        updateCatalogButtonState();
                    }
                }, 300);
            });
            megaMenuContainer.addEventListener('mouseenter', function () {
                clearTimeout(closeTimeout);
            });
        }

        document.addEventListener('click', function (e) {
            if (megaMenu.classList.contains('active') && !catalogBtn.contains(e.target) && !megaMenu.contains(e.target)) {
                megaMenu.classList.remove('active');
                updateCatalogButtonState();
            }
        });

        function updateCatalogButtonState() {
            const isActive = megaMenu.classList.contains('active');
            if (isActive) {
                if (btnIconOpen) btnIconOpen.style.display = 'none';
                if (btnIconClose) btnIconClose.style.display = 'block';
                document.body.style.overflow = 'hidden';
            } else {
                if (btnIconOpen) btnIconOpen.style.display = 'flex';
                if (btnIconClose) btnIconClose.style.display = 'none';
                document.body.style.overflow = 'auto';
            }
        }
    }

    //  Category Tab change (left to rigt menu) 
    if (menuItems.length > 0) {
        menuItems.forEach(item => {
            item.addEventListener('mouseenter', function () {
                menuItems.forEach(i => i.classList.remove('active'));
                contentPanels.forEach(p => p.classList.remove('active'));

                this.classList.add('active');

                const targetId = this.getAttribute('data-target');
                const targetPanel = document.getElementById(targetId);
                if (targetPanel) {
                    targetPanel.classList.add('active');
                }
            });
        });
    }

    // Dark Mode Logic
    if (savedTheme === "dark") {
        enableDarkMode();
    }

    themeToggleBtns.forEach(btn => {
        btn.addEventListener("click", () => {
            if (body.getAttribute("data-theme") === "dark") {
                disableDarkMode();
            } else {
                enableDarkMode();
            }
        });
    });

    function enableDarkMode() {
        body.setAttribute("data-theme", "dark");
        localStorage.setItem("theme", "dark");

        themeToggleBtns.forEach(btn => {
            btn.classList.add("active");
            const icon = btn.querySelector("i");
            if (icon) {
                icon.className = "fa-solid fa-sun";
            }
        });
    }

    function disableDarkMode() {
        body.removeAttribute("data-theme");
        localStorage.setItem("theme", "light");

        themeToggleBtns.forEach(btn => {
            btn.classList.remove("active");
            const icon = btn.querySelector("i");
            if (icon) {
                icon.className = "fa-solid fa-moon";
            }
        });
    }

    // Dynamic Padding
    function updateBodyPadding() {
        if (header) {
            const headerHeight = header.offsetHeight;
            document.body.style.paddingTop = headerHeight + "px";
        }
    }

    const headerObserver = new ResizeObserver(() => {
        updateBodyPadding();
    });

    if (header) {
        headerObserver.observe(header);
    }

    window.addEventListener("scroll", () => {
        if (window.scrollY > 50) {
            header.classList.add("sticky");
        } else {
            header.classList.remove("sticky");
        }
        updateBodyPadding();
    });

    // Sidebar Logic
    function toggleSidebar() {
        sidebar.classList.toggle("active");
        overlay.classList.toggle("active");
        hamburgerBtn.classList.toggle("active");
        document.body.classList.toggle("menu-open");
    }

    if (hamburgerBtn) hamburgerBtn.addEventListener("click", toggleSidebar);
    if (sidebarClose) sidebarClose.addEventListener("click", toggleSidebar);

    if (overlay) {
        overlay.addEventListener("click", function () {
            if (sidebar.classList.contains("active")) {
                toggleSidebar();
            }
        });
    }

    console.log("Script worked.");
});


document.addEventListener("DOMContentLoaded", function () {
    const searchForm = document.querySelector(".search-form");
    const searchInput = document.querySelector(".search-input");

    if (searchForm && searchInput) {
        searchForm.addEventListener("submit", function (e) {
            if (!searchInput.value.trim()) {
                e.preventDefault();
            }
        });
    }
});

// Basket + Wishlist Logic
document.addEventListener("DOMContentLoaded", function () {
    const tokenInput = document.querySelector('input[name="__RequestVerificationToken"]');
    const token = tokenInput ? tokenInput.value : "";

    function updateBasketCount(count) {
        document.querySelectorAll(".basket-count").forEach(el => {
            el.textContent = count;
        });
    }

    function updateWishlistCount(count) {
        document.querySelectorAll(".wishlist-count").forEach(el => {
            el.textContent = count;
        });
    }

    function renderWishlistEmptyState() {
        const wishlistContent = document.getElementById("wishlist-content");
        const emptyTemplate = document.getElementById("wishlist-empty-template");

        if (wishlistContent && emptyTemplate) {
            wishlistContent.innerHTML = emptyTemplate.innerHTML;
        }
    }

    function updateWishlistIcons(productId, isInWishlist) {
        document.querySelectorAll(`.js-toggle-wishlist[data-product-id="${productId}"]`).forEach(btn => {
            btn.classList.toggle("active", isInWishlist);

            const icon = btn.querySelector("i");
            if (icon) {
                icon.classList.remove("fa-solid", "fa-regular");
                icon.classList.add("fa-regular", "fa-heart");
                icon.style.color = isInWishlist ? "#111" : "";
            }

            if (isInWishlist) {
                btn.style.backgroundColor = "#ef3b3b";
                btn.style.borderColor = "#ef3b3b";
            } else {
                btn.style.backgroundColor = "";
                btn.style.borderColor = "";
            }

            if (!isInWishlist && window.location.pathname.toLowerCase().includes("/wishlist")) {
                const card = btn.closest(".item-card");
                card?.remove();
            }
        });

        if (window.location.pathname.toLowerCase().includes("/wishlist")) {
            const remaining = document.querySelectorAll("#wishlist .item-card");
            if (remaining.length === 0) {
                renderWishlistEmptyState();
            }
        }
    }

    document.addEventListener("click", async function (e) {
        const wishlistBtn = e.target.closest(".js-toggle-wishlist");
        if (wishlistBtn) {
            e.preventDefault();

            const productId = wishlistBtn.dataset.productId;

            try {
                const response = await fetch("/Wishlist/Toggle", {
                    method: "POST",
                    headers: {
                        "Content-Type": "application/x-www-form-urlencoded",
                        "X-Requested-With": "XMLHttpRequest"
                    },
                    body: `__RequestVerificationToken=${encodeURIComponent(token)}&productId=${encodeURIComponent(productId)}`
                });

                if (response.redirected) {
                    window.location.href = response.url;
                    return;
                }

                if (!response.ok) throw new Error("Wishlist request failed.");

                const result = await response.json();

                if (result.success) {
                    updateWishlistIcons(productId, result.isInWishlist);
                    updateWishlistCount(result.count);
                }

                return;
            } catch {
                window.location.href = "/Account/Login";
                return;
            }
        }

        const basketBtn = e.target.closest(".js-add-basket");
        if (basketBtn) {
            e.preventDefault();

            const productId = basketBtn.dataset.productId;

            try {
                const response = await fetch("/Basket/Add", {
                    method: "POST",
                    headers: {
                        "Content-Type": "application/x-www-form-urlencoded",
                        "X-Requested-With": "XMLHttpRequest"
                    },
                    body: `__RequestVerificationToken=${encodeURIComponent(token)}&productId=${encodeURIComponent(productId)}`
                });

                if (response.redirected) {
                    window.location.href = response.url;
                    return;
                }

                const result = await response.json();

                if (!response.ok) {
                    alert(result.message || "Səbətə əlavə etmək mümkün olmadı.");
                    return;
                }

                if (result.success) {
                    updateBasketCount(result.count);

                    const originalText = basketBtn.innerHTML;
                    basketBtn.innerHTML = `<i class="fa-solid fa-check"></i><span>Əlavə olundu</span>`;
                    basketBtn.disabled = true;

                    setTimeout(() => {
                        basketBtn.innerHTML = originalText;
                        basketBtn.disabled = false;
                    }, 1200);
                }

                return;
            } catch {
                window.location.href = "/Account/Login";
                return;
            }
        }

        const increaseBtn = e.target.closest(".js-basket-increase");
        if (increaseBtn) {
            e.preventDefault();

            const productId = increaseBtn.dataset.productId;

            try {
                const response = await fetch("/Basket/Increase", {
                    method: "POST",
                    headers: {
                        "Content-Type": "application/x-www-form-urlencoded",
                        "X-Requested-With": "XMLHttpRequest"
                    },
                    body: `__RequestVerificationToken=${encodeURIComponent(token)}&productId=${encodeURIComponent(productId)}`
                });

                const data = await response.json();

                if (!response.ok) {
                    alert(data.message || "Məhsul artırıla bilmədi.");
                    return;
                }

                const card = increaseBtn.closest(".basket-card");
                const input = card?.querySelector(".js-basket-count-input");
                if (input) {
                    input.value = parseInt(input.value || "0") + 1;
                }

                document.querySelector(".js-basket-total-amount").textContent = `${Number(data.totalAmount).toFixed(2)} ₼`;
                document.querySelector(".js-basket-total-discount").textContent = `- ${Number(data.totalDiscount).toFixed(2)} ₼`;
                updateBasketCount(data.count);

                return;
            } catch {
                alert("Xəta baş verdi.");
                return;
            }
        }

        const decreaseBtn = e.target.closest(".js-basket-decrease");
        if (decreaseBtn) {
            e.preventDefault();

            const productId = decreaseBtn.dataset.productId;

            try {
                const response = await fetch("/Basket/Decrease", {
                    method: "POST",
                    headers: {
                        "Content-Type": "application/x-www-form-urlencoded",
                        "X-Requested-With": "XMLHttpRequest"
                    },
                    body: `__RequestVerificationToken=${encodeURIComponent(token)}&productId=${encodeURIComponent(productId)}`
                });

                const data = await response.json();

                if (!response.ok) {
                    alert(data.message || "Məhsul azaldıla bilmədi.");
                    return;
                }

                const card = decreaseBtn.closest(".basket-card");
                const input = card?.querySelector(".js-basket-count-input");

                if (input) {
                    const newValue = parseInt(input.value || "0") - 1;

                    if (newValue <= 0) {
                        card?.remove();
                    } else {
                        input.value = newValue;
                    }
                }

                const totalAmountEl = document.querySelector(".js-basket-total-amount");
                const totalDiscountEl = document.querySelector(".js-basket-total-discount");

                if (totalAmountEl) totalAmountEl.textContent = `${Number(data.totalAmount).toFixed(2)} ₼`;
                if (totalDiscountEl) totalDiscountEl.textContent = `- ${Number(data.totalDiscount).toFixed(2)} ₼`;

                updateBasketCount(data.count);

                if (data.count === 0) {
                    location.reload();
                }

                return;
            } catch {
                alert("Xəta baş verdi.");
                return;
            }
        }

        const removeBtn = e.target.closest(".js-basket-remove");
        if (removeBtn) {
            e.preventDefault();

            const productId = removeBtn.dataset.productId;

            try {
                const response = await fetch("/Basket/Remove", {
                    method: "POST",
                    headers: {
                        "Content-Type": "application/x-www-form-urlencoded",
                        "X-Requested-With": "XMLHttpRequest"
                    },
                    body: `__RequestVerificationToken=${encodeURIComponent(token)}&productId=${encodeURIComponent(productId)}`
                });

                const data = await response.json();

                if (!response.ok) {
                    alert(data.message || "Məhsul silinə bilmədi.");
                    return;
                }

                removeBtn.closest(".basket-card")?.remove();

                const totalAmountEl = document.querySelector(".js-basket-total-amount");
                const totalDiscountEl = document.querySelector(".js-basket-total-discount");

                if (totalAmountEl) totalAmountEl.textContent = `${Number(data.totalAmount).toFixed(2)} ₼`;
                if (totalDiscountEl) totalDiscountEl.textContent = `- ${Number(data.totalDiscount).toFixed(2)} ₼`;

                updateBasketCount(data.count);

                if (data.isEmpty) {
                    location.reload();
                }

                return;
            } catch {
                alert("Xəta baş verdi.");
                return;
            }
        }
    });
});

// Special Offer Filter
document.addEventListener("click", async function (e) {
    const filterItem = e.target.closest(".filter-item");
    if (!filterItem) return;

    const categoryId = filterItem.dataset.categoryId;
    const container = document.getElementById("specialOfferProductsContainer");
    if (!container) return;

    document.querySelectorAll(".filter-item").forEach(item => item.classList.remove("active"));
    document.querySelectorAll(".offer-tabs .nav-link").forEach(link => link.classList.remove("active"));

    filterItem.classList.add("active");
    const btn = filterItem.querySelector(".nav-link");
    if (btn) btn.classList.add("active");

    try {
        const response = await fetch(`/SpecialOffer/Filter?categoryId=${encodeURIComponent(categoryId || "")}`);
        if (!response.ok) throw new Error("Filter failed.");

        const html = await response.text();
        container.innerHTML = html;
    } catch (error) {
        console.error(error);
    }
});

// Footer Subscribe
document.addEventListener("DOMContentLoaded", function () {
    const subscribeForm = document.getElementById("subscribeForm");
    const subscribeEmail = document.getElementById("subscribeEmail");

    if (!subscribeForm || !subscribeEmail) return;

    subscribeForm.addEventListener("submit", async function (e) {
        e.preventDefault();

        const submitBtn = subscribeForm.querySelector(".form-submit");
        const token = subscribeForm.querySelector('input[name="__RequestVerificationToken"]')?.value ?? "";
        const email = subscribeEmail.value.trim();

        if (!email) {
            alert("Email daxil edin.");
            return;
        }

        try {
            if (submitBtn) submitBtn.disabled = true;

            const response = await fetch("/Subscriber/Subscribe", {
                method: "POST",
                headers: {
                    "Content-Type": "application/x-www-form-urlencoded",
                    "X-Requested-With": "XMLHttpRequest"
                },
                body: `__RequestVerificationToken=${encodeURIComponent(token)}&Email=${encodeURIComponent(email)}`
            });

            const result = await response.json();

            if (!response.ok) {
                alert(result.message || "Abunəlik alınmadı.");
                return;
            }

            if (result.success) {
                alert("Abunəliyiniz uğurla qeydə alındı.");
                subscribeForm.reset();
            }
        } catch {
            alert("Xəta baş verdi.");
        } finally {
            if (submitBtn) submitBtn.disabled = false;
        }
    });
});