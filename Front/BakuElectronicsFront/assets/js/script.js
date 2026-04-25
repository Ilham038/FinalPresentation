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

    // Filter logic(special offers)
    document.querySelectorAll('.filter-item').forEach(item => {
        item.addEventListener('click', function () {
            document.querySelectorAll('.filter-item, .nav-link').forEach(el => el.classList.remove('active'));
            this.classList.add('active');
            this.querySelector('.nav-link').classList.add('active');
            const category = this.getAttribute('data-filter');
            console.log("Chosed:", category);
        });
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