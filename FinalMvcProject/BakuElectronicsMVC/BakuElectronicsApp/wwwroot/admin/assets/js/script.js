"use strict";

console.log("admin script loaded");

// Slider Delete
document.addEventListener("click", function (e) {
    const btn = e.target.closest(".js-slider-delete");
    if (!btn) return;

    const id = btn.dataset.id;
    const token = document.querySelector('input[name="__RequestVerificationToken"]')?.value ?? "";

    Swal.fire({
        title: "Are you sure?",
        text: "You won't be able to revert this!",
        icon: "warning",
        showCancelButton: true,
        confirmButtonText: "Yes, delete it!"
    }).then(async (result) => {
        if (!result.isConfirmed) return;

        try {
            const response = await fetch(`/Admin/Slider/Delete/${id}`, {
                method: "POST",
                headers: { "Content-Type": "application/x-www-form-urlencoded" },
                body: `__RequestVerificationToken=${encodeURIComponent(token)}`
            });

            if (!response.ok) throw new Error("Delete failed.");

            document.getElementById(`slider-row-${id}`)?.remove();

            Swal.fire({
                title: "Deleted!",
                text: "Slider has been deleted.",
                icon: "success",
                timer: 1000,
                showConfirmButton: false
            });
        } catch (err) {
            Swal.fire({
                title: "Error",
                text: err.message || "Something went wrong.",
                icon: "error"
            });
        }
    });
});

// InfoCard Delete
document.addEventListener("click", function (e) {
    const btn = e.target.closest(".js-infocard-delete");
    if (!btn) return;

    const id = btn.dataset.id;
    const token = document.querySelector('input[name="__RequestVerificationToken"]')?.value ?? "";

    Swal.fire({
        title: "Are you sure?",
        text: "You won't be able to revert this!",
        icon: "warning",
        showCancelButton: true,
        confirmButtonText: "Yes, delete it!"
    }).then(async (result) => {
        if (!result.isConfirmed) return;

        try {
            const response = await fetch(`/Admin/InfoCard/Delete/${id}`, {
                method: "POST",
                headers: { "Content-Type": "application/x-www-form-urlencoded" },
                body: `__RequestVerificationToken=${encodeURIComponent(token)}`
            });

            if (!response.ok) throw new Error("Delete failed.");

            document.getElementById(`infocard-row-${id}`)?.remove();

            Swal.fire({
                title: "Deleted!",
                icon: "success",
                timer: 900,
                showConfirmButton: false
            });
        } catch {
            Swal.fire({
                title: "Error",
                text: "Delete failed.",
                icon: "error"
            });
        }
    });
});

// News Delete
document.addEventListener("click", function (e) {
    const btn = e.target.closest(".js-news-delete");
    if (!btn) return;

    const id = btn.dataset.id;
    const token = document.querySelector('input[name="__RequestVerificationToken"]')?.value ?? "";

    Swal.fire({
        title: "Delete news?",
        text: "This action cannot be undone.",
        icon: "warning",
        showCancelButton: true,
        confirmButtonText: "Yes, delete it!"
    }).then(async (result) => {
        if (!result.isConfirmed) return;

        try {
            const response = await fetch(`/Admin/News/Delete/${id}`, {
                method: "POST",
                headers: {
                    "Content-Type": "application/x-www-form-urlencoded"
                },
                body: `__RequestVerificationToken=${encodeURIComponent(token)}`
            });

            if (!response.ok) {
                const message = await response.text();
                throw new Error(message || "Delete failed.");
            }

            document.getElementById(`news-row-${id}`)?.remove();

            const tbody = document.querySelector("table tbody");
            if (tbody && !tbody.querySelector('[id^="news-row-"]')) {
                tbody.innerHTML = `
                    <tr id="news-empty-row">
                        <td colspan="7" class="text-center text-muted py-4">No news found.</td>
                    </tr>`;
            }

            Swal.fire({
                title: "Deleted!",
                text: "News has been deleted.",
                icon: "success",
                timer: 900,
                showConfirmButton: false
            });
        } catch (err) {
            Swal.fire({
                title: "Error",
                text: err.message || "Delete failed.",
                icon: "error"
            });
        }
    });
});

// Brand Delete
document.addEventListener("click", function (e) {
    const btn = e.target.closest(".js-brand-delete");
    if (!btn) return;

    const id = btn.dataset.id;
    const token = document.querySelector('input[name="__RequestVerificationToken"]')?.value ?? "";

    Swal.fire({
        title: "Delete brand?",
        text: "This action cannot be undone.",
        icon: "warning",
        showCancelButton: true,
        confirmButtonText: "Yes, delete it!"
    }).then(async (result) => {
        if (!result.isConfirmed) return;

        try {
            const response = await fetch(`/Admin/Brand/Delete/${id}`, {
                method: "POST",
                headers: { "Content-Type": "application/x-www-form-urlencoded" },
                body: `__RequestVerificationToken=${encodeURIComponent(token)}`
            });

            if (!response.ok) throw new Error("Delete failed.");

            document.getElementById(`brand-row-${id}`)?.remove();

            Swal.fire({
                title: "Deleted!",
                icon: "success",
                timer: 900,
                showConfirmButton: false
            });
        } catch {
            Swal.fire({
                title: "Error",
                text: "Delete failed.",
                icon: "error"
            });
        }
    });
});

// YoutubeReview Delete
document.addEventListener("click", function (e) {
    const btn = e.target.closest(".js-youtube-delete");
    if (!btn) return;

    const id = btn.dataset.id;
    const token = document.querySelector('input[name="__RequestVerificationToken"]')?.value ?? "";

    Swal.fire({
        title: "Delete video?",
        text: "This action cannot be undone.",
        icon: "warning",
        showCancelButton: true,
        confirmButtonText: "Yes, delete it!"
    }).then(async (result) => {
        if (!result.isConfirmed) return;

        try {
            const response = await fetch(`/Admin/YoutubeReview/Delete/${id}`, {
                method: "POST",
                headers: { "Content-Type": "application/x-www-form-urlencoded" },
                body: `__RequestVerificationToken=${encodeURIComponent(token)}`
            });

            if (!response.ok) throw new Error("Delete failed.");

            document.getElementById(`youtube-row-${id}`)?.remove();

            Swal.fire({
                title: "Deleted!",
                icon: "success",
                timer: 900,
                showConfirmButton: false
            });
        } catch {
            Swal.fire({
                title: "Error",
                text: "Delete failed.",
                icon: "error"
            });
        }
    });
});

// Campaign Delete
document.addEventListener("click", function (e) {
    const btn = e.target.closest(".js-campaign-delete");
    if (!btn) return;

    const id = btn.dataset.id;
    const token = document.querySelector('input[name="__RequestVerificationToken"]')?.value ?? "";

    Swal.fire({
        title: "Delete campaign?",
        text: "This action cannot be undone.",
        icon: "warning",
        showCancelButton: true,
        confirmButtonText: "Yes, delete it!"
    }).then(async (result) => {
        if (!result.isConfirmed) return;

        try {
            const response = await fetch(`/Admin/Campaign/Delete/${id}`, {
                method: "POST",
                headers: { "Content-Type": "application/x-www-form-urlencoded" },
                body: `__RequestVerificationToken=${encodeURIComponent(token)}`
            });

            if (!response.ok) throw new Error("Delete failed.");

            document.getElementById(`campaign-row-${id}`)?.remove();

            const tbody = document.getElementById("expired-campaigns-body");
            if (tbody && !tbody.querySelector("tr")) {
                tbody.innerHTML = `
                    <tr id="expired-empty-row">
                        <td colspan="6" class="text-center text-muted py-4">
                            No expired campaign found.
                        </td>
                    </tr>`;
            }

            Swal.fire({
                title: "Deleted!",
                text: "Campaign has been deleted.",
                icon: "success",
                timer: 900,
                showConfirmButton: false
            });
        } catch {
            Swal.fire({
                title: "Error",
                text: "Delete failed.",
                icon: "error"
            });
        }
    });
});

// DeliveryPayment Delete
document.addEventListener("click", function (e) {
    const btn = e.target.closest(".js-deliverypayment-delete");
    if (!btn) return;

    const id = btn.dataset.id;
    const token = document.querySelector('input[name="__RequestVerificationToken"]')?.value ?? "";

    Swal.fire({
        title: "Delete item?",
        text: "This action cannot be undone.",
        icon: "warning",
        showCancelButton: true,
        confirmButtonText: "Yes, delete it!"
    }).then(async (result) => {
        if (!result.isConfirmed) return;

        try {
            const response = await fetch(`/Admin/DeliveryPayment/Delete/${id}`, {
                method: "POST",
                headers: {
                    "Content-Type": "application/x-www-form-urlencoded"
                },
                body: `__RequestVerificationToken=${encodeURIComponent(token)}`
            });

            if (!response.ok) throw new Error("Delete failed.");

            document.getElementById(`deliverypayment-row-${id}`)?.remove();

            const tbody = document.querySelector("table tbody");
            if (tbody && !tbody.querySelector('[id^="deliverypayment-row-"]')) {
                tbody.innerHTML = `
                    <tr id="deliverypayment-empty-row">
                        <td colspan="5" class="text-center text-muted py-4">No delivery & payment items found.</td>
                    </tr>
                `;
            }

            Swal.fire({
                title: "Deleted!",
                icon: "success",
                timer: 900,
                showConfirmButton: false
            });
        } catch {
            Swal.fire({
                title: "Error",
                text: "Delete failed.",
                icon: "error"
            });
        }
    });
});

// Delete All Expired Campaigns
document.addEventListener("click", function (e) {
    const btn = e.target.closest(".js-delete-all-expired-campaigns");
    if (!btn) return;

    const token = document.querySelector('input[name="__RequestVerificationToken"]')?.value ?? "";

    Swal.fire({
        title: "Delete all expired campaigns?",
        text: "All expired campaigns will be permanently deleted.",
        icon: "warning",
        showCancelButton: true,
        confirmButtonText: "Yes, delete all"
    }).then(async (result) => {
        if (!result.isConfirmed) return;

        try {
            const response = await fetch(`/Admin/Campaign/DeleteAllExpired`, {
                method: "POST",
                headers: { "Content-Type": "application/x-www-form-urlencoded" },
                body: `__RequestVerificationToken=${encodeURIComponent(token)}`
            });

            if (!response.ok) throw new Error("Delete all failed.");

            const tbody = document.getElementById("expired-campaigns-body");
            if (tbody) {
                tbody.innerHTML = `
                    <tr id="expired-empty-row">
                        <td colspan="6" class="text-center text-muted py-4">
                            No expired campaign found.
                        </td>
                    </tr>`;
            }

            btn.remove();

            Swal.fire({
                title: "Deleted!",
                text: "All expired campaigns have been deleted.",
                icon: "success",
                timer: 1000,
                showConfirmButton: false
            });
        } catch {
            Swal.fire({
                title: "Error",
                text: "Delete all operation failed.",
                icon: "error"
            });
        }
    });
});

// CorporateSales Delete
document.addEventListener("click", function (e) {
    const btn = e.target.closest(".js-corporatesales-delete");
    if (!btn) return;

    const id = btn.dataset.id;
    const token = document.querySelector('input[name="__RequestVerificationToken"]')?.value ?? "";

    Swal.fire({
        title: "Delete corporate sales content?",
        text: "This action cannot be undone.",
        icon: "warning",
        showCancelButton: true,
        confirmButtonText: "Yes, delete it!"
    }).then(async (result) => {
        if (!result.isConfirmed) return;

        try {
            const response = await fetch(`/Admin/CorporateSales/Delete/${id}`, {
                method: "POST",
                headers: { "Content-Type": "application/x-www-form-urlencoded" },
                body: `__RequestVerificationToken=${encodeURIComponent(token)}`
            });

            if (!response.ok) throw new Error("Delete failed.");

            document.getElementById(`corporatesales-row-${id}`)?.remove();

            const tableBody = document.querySelector("table tbody");
            if (tableBody && !tableBody.querySelector('[id^="corporatesales-row-"]')) {
                tableBody.innerHTML = `
                    <tr id="corporatesales-empty-row">
                        <td colspan="5" class="text-center text-muted py-4">
                            No corporate sales content found.
                        </td>
                    </tr>`;
            }

            Swal.fire({
                title: "Deleted!",
                text: "Corporate sales content has been deleted.",
                icon: "success",
                timer: 900,
                showConfirmButton: false
            });
        } catch {
            Swal.fire({
                title: "Error",
                text: "Delete failed.",
                icon: "error"
            });
        }
    });
});

// CorporateSales Phone Delete
document.addEventListener("click", function (e) {
    const btn = e.target.closest(".js-corporatesales-phone-delete");
    if (!btn) return;

    const id = btn.dataset.id;
    const token = document.querySelector('input[name="__RequestVerificationToken"]')?.value ?? "";

    Swal.fire({
        title: "Delete phone?",
        text: "This action cannot be undone.",
        icon: "warning",
        showCancelButton: true,
        confirmButtonText: "Yes, delete it!"
    }).then(async (result) => {
        if (!result.isConfirmed) return;

        try {
            const response = await fetch(`/Admin/CorporateSales/DeletePhone/${id}`, {
                method: "POST",
                headers: { "Content-Type": "application/x-www-form-urlencoded" },
                body: `__RequestVerificationToken=${encodeURIComponent(token)}`
            });

            if (!response.ok) throw new Error("Delete failed.");

            document.getElementById(`corporatesales-phone-row-${id}`)?.remove();

            const tbody = document.getElementById("corporatesales-phones-body");
            const emptyText = document.getElementById("corporatesales-phones-empty");

            if (tbody && !tbody.querySelector("tr") && !emptyText) {
                tbody.closest(".table-responsive")?.insertAdjacentHTML(
                    "afterend",
                    `<p id="corporatesales-phones-empty" class="text-muted mb-0 mt-3">No phone number found.</p>`
                );
            }

            Swal.fire({
                title: "Deleted!",
                text: "Phone has been deleted.",
                icon: "success",
                timer: 900,
                showConfirmButton: false
            });
        } catch {
            Swal.fire({
                title: "Error",
                text: "Delete failed.",
                icon: "error"
            });
        }
    });
});

// CorporateSales Email Delete
document.addEventListener("click", function (e) {
    const btn = e.target.closest(".js-corporatesales-email-delete");
    if (!btn) return;

    const id = btn.dataset.id;
    const token = document.querySelector('input[name="__RequestVerificationToken"]')?.value ?? "";

    Swal.fire({
        title: "Delete email?",
        text: "This action cannot be undone.",
        icon: "warning",
        showCancelButton: true,
        confirmButtonText: "Yes, delete it!"
    }).then(async (result) => {
        if (!result.isConfirmed) return;

        try {
            const response = await fetch(`/Admin/CorporateSales/DeleteEmail/${id}`, {
                method: "POST",
                headers: { "Content-Type": "application/x-www-form-urlencoded" },
                body: `__RequestVerificationToken=${encodeURIComponent(token)}`
            });

            if (!response.ok) throw new Error("Delete failed.");

            document.getElementById(`corporatesales-email-row-${id}`)?.remove();

            const tbody = document.getElementById("corporatesales-emails-body");
            const emptyText = document.getElementById("corporatesales-emails-empty");

            if (tbody && !tbody.querySelector("tr") && !emptyText) {
                tbody.closest(".table-responsive")?.insertAdjacentHTML(
                    "afterend",
                    `<p id="corporatesales-emails-empty" class="text-muted mb-0 mt-3">No email found.</p>`
                );
            }

            Swal.fire({
                title: "Deleted!",
                text: "Email has been deleted.",
                icon: "success",
                timer: 900,
                showConfirmButton: false
            });
        } catch {
            Swal.fire({
                title: "Error",
                text: "Delete failed.",
                icon: "error"
            });
        }
    });
});

// Shop Delete
document.addEventListener("click", function (e) {
    const btn = e.target.closest(".js-shop-delete");
    if (!btn) return;

    const id = btn.dataset.id;
    const token = document.querySelector('input[name="__RequestVerificationToken"]')?.value ?? "";

    Swal.fire({
        title: "Delete shop?",
        text: "This action cannot be undone.",
        icon: "warning",
        showCancelButton: true,
        confirmButtonText: "Yes, delete it!"
    }).then(async (result) => {
        if (!result.isConfirmed) return;

        try {
            const response = await fetch(`/Admin/Shop/Delete/${id}`, {
                method: "POST",
                headers: { "Content-Type": "application/x-www-form-urlencoded" },
                body: `__RequestVerificationToken=${encodeURIComponent(token)}`
            });

            if (!response.ok) throw new Error("Delete failed.");

            document.getElementById(`shop-row-${id}`)?.remove();

            const tableBody = document.querySelector("table tbody");
            if (tableBody && !tableBody.querySelector('[id^="shop-row-"]')) {
                tableBody.innerHTML = `
                    <tr>
                        <td colspan="5" class="text-center text-muted py-4">
                            No shop found.
                        </td>
                    </tr>`;
            }

            Swal.fire({
                title: "Deleted!",
                text: "Shop has been deleted.",
                icon: "success",
                timer: 900,
                showConfirmButton: false
            });
        } catch {
            Swal.fire({
                title: "Error",
                text: "Delete failed.",
                icon: "error"
            });
        }
    });
});

// Partner Delete
document.addEventListener("click", function (e) {
    const btn = e.target.closest(".js-partner-delete");
    if (!btn) return;

    const id = btn.dataset.id;
    const token = document.querySelector('input[name="__RequestVerificationToken"]')?.value ?? "";

    Swal.fire({
        title: "Delete partner?",
        text: "This action cannot be undone.",
        icon: "warning",
        showCancelButton: true,
        confirmButtonText: "Yes, delete it!"
    }).then(async (result) => {
        if (!result.isConfirmed) return;

        try {
            const response = await fetch(`/Admin/Partner/Delete/${id}`, {
                method: "POST",
                headers: { "Content-Type": "application/x-www-form-urlencoded" },
                body: `__RequestVerificationToken=${encodeURIComponent(token)}`
            });

            if (!response.ok) throw new Error("Delete failed.");

            document.getElementById(`partner-row-${id}`)?.remove();

            const tableBody = document.querySelector("table tbody");
            if (tableBody && !tableBody.querySelector('[id^="partner-row-"]')) {
                tableBody.innerHTML = `
                    <tr>
                        <td colspan="4" class="text-center text-muted py-4">
                            No partner found.
                        </td>
                    </tr>`;
            }

            Swal.fire({
                title: "Deleted!",
                text: "Partner has been deleted.",
                icon: "success",
                timer: 900,
                showConfirmButton: false
            });
        } catch {
            Swal.fire({
                title: "Error",
                text: "Delete failed.",
                icon: "error"
            });
        }
    });
});

// BuyerProtection Delete
document.addEventListener("click", function (e) {
    const btn = e.target.closest(".js-buyerprotection-delete");
    if (!btn) return;

    const id = btn.dataset.id;
    const token = document.querySelector('input[name="__RequestVerificationToken"]')?.value ?? "";

    Swal.fire({
        title: "Delete buyer protection content?",
        text: "This action cannot be undone.",
        icon: "warning",
        showCancelButton: true,
        confirmButtonText: "Yes, delete it!"
    }).then(async (result) => {
        if (!result.isConfirmed) return;

        try {
            const response = await fetch(`/Admin/BuyerProtection/Delete/${id}`, {
                method: "POST",
                headers: { "Content-Type": "application/x-www-form-urlencoded" },
                body: `__RequestVerificationToken=${encodeURIComponent(token)}`
            });

            if (!response.ok) throw new Error("Delete failed.");

            document.getElementById(`buyerprotection-row-${id}`)?.remove();

            const tableBody = document.querySelector("table tbody");
            if (tableBody && !tableBody.querySelector('[id^="buyerprotection-row-"]')) {
                tableBody.innerHTML = `
                    <tr>
                        <td colspan="3" class="text-center text-muted py-4">
                            No buyer protection content found.
                        </td>
                    </tr>`;
            }

            Swal.fire({
                title: "Deleted!",
                text: "Buyer protection content has been deleted.",
                icon: "success",
                timer: 900,
                showConfirmButton: false
            });
        } catch {
            Swal.fire({
                title: "Error",
                text: "Delete failed.",
                icon: "error"
            });
        }
    });
});

// CustomerCard Delete
document.addEventListener("click", function (e) {
    const btn = e.target.closest(".js-customercard-delete");
    if (!btn) return;

    const id = btn.dataset.id;
    const token = document.querySelector('input[name="__RequestVerificationToken"]')?.value ?? "";

    Swal.fire({
        title: "Delete customer card content?",
        text: "This action cannot be undone.",
        icon: "warning",
        showCancelButton: true,
        confirmButtonText: "Yes, delete it!"
    }).then(async (result) => {
        if (!result.isConfirmed) return;

        try {
            const response = await fetch(`/Admin/CustomerCard/Delete/${id}`, {
                method: "POST",
                headers: { "Content-Type": "application/x-www-form-urlencoded" },
                body: `__RequestVerificationToken=${encodeURIComponent(token)}`
            });

            if (!response.ok) throw new Error("Delete failed.");

            document.getElementById(`customercard-row-${id}`)?.remove();

            const tableBody = document.querySelector("table tbody");
            if (tableBody && !tableBody.querySelector('[id^="customercard-row-"]')) {
                tableBody.innerHTML = `
                    <tr>
                        <td colspan="2" class="text-center text-muted py-4">
                            No customer card content found.
                        </td>
                    </tr>`;
            }

            Swal.fire({
                title: "Deleted!",
                text: "Customer card content has been deleted.",
                icon: "success",
                timer: 900,
                showConfirmButton: false
            });
        } catch {
            Swal.fire({
                title: "Error",
                text: "Delete failed.",
                icon: "error"
            });
        }
    });
});

// Guarantee Delete
document.addEventListener("click", function (e) {
    const btn = e.target.closest(".js-guarantee-delete");
    if (!btn) return;

    const id = btn.dataset.id;
    const token = document.querySelector('input[name="__RequestVerificationToken"]')?.value ?? "";

    Swal.fire({
        title: "Delete guarantee page?",
        text: "This action cannot be undone.",
        icon: "warning",
        showCancelButton: true,
        confirmButtonText: "Yes, delete it!"
    }).then(async (result) => {
        if (!result.isConfirmed) return;

        try {
            const response = await fetch(`/Admin/Guarantee/Delete/${id}`, {
                method: "POST",
                headers: { "Content-Type": "application/x-www-form-urlencoded" },
                body: `__RequestVerificationToken=${encodeURIComponent(token)}`
            });

            if (!response.ok) throw new Error("Delete failed.");

            document.getElementById(`guarantee-row-${id}`)?.remove();

            const tableBody = document.querySelector("table tbody");
            if (tableBody && !tableBody.querySelector('[id^="guarantee-row-"]')) {
                tableBody.innerHTML = `
                    <tr>
                        <td colspan="2" class="text-center text-muted py-4">
                            No guarantee content found.
                        </td>
                    </tr>`;
            }

            Swal.fire({
                title: "Deleted!",
                text: "Guarantee page has been deleted.",
                icon: "success",
                timer: 900,
                showConfirmButton: false
            });
        } catch {
            Swal.fire({
                title: "Error",
                text: "Delete failed.",
                icon: "error"
            });
        }
    });
});

// Guarantee Item Delete
document.addEventListener("click", function (e) {
    const btn = e.target.closest(".js-guarantee-item-delete");
    if (!btn) return;

    const id = btn.dataset.id;
    const token = document.querySelector('input[name="__RequestVerificationToken"]')?.value ?? "";

    Swal.fire({
        title: "Delete accordion item?",
        text: "This action cannot be undone.",
        icon: "warning",
        showCancelButton: true,
        confirmButtonText: "Yes, delete it!"
    }).then(async (result) => {
        if (!result.isConfirmed) return;

        try {
            const response = await fetch(`/Admin/Guarantee/DeleteItem/${id}`, {
                method: "POST",
                headers: { "Content-Type": "application/x-www-form-urlencoded" },
                body: `__RequestVerificationToken=${encodeURIComponent(token)}`
            });

            if (!response.ok) throw new Error("Delete failed.");

            document.getElementById(`guarantee-item-row-${id}`)?.remove();

            const tbody = document.getElementById("guarantee-items-body");
            const emptyText = document.getElementById("guarantee-items-empty");

            if (tbody && !tbody.querySelector("tr") && !emptyText) {
                tbody.closest(".table-responsive")?.insertAdjacentHTML(
                    "afterend",
                    `<p id="guarantee-items-empty" class="text-muted mb-0 mt-3">No accordion item found.</p>`
                );
            }

            Swal.fire({
                title: "Deleted!",
                text: "Accordion item has been deleted.",
                icon: "success",
                timer: 900,
                showConfirmButton: false
            });
        } catch {
            Swal.fire({
                title: "Error",
                text: "Delete failed.",
                icon: "error"
            });
        }
    });
});

// Installment Delete
document.addEventListener("click", function (e) {
    const btn = e.target.closest(".js-installment-delete");
    if (!btn) return;

    const id = btn.dataset.id;
    const token = document.querySelector('input[name="__RequestVerificationToken"]')?.value ?? "";

    Swal.fire({
        title: "Delete installment content?",
        text: "This action cannot be undone.",
        icon: "warning",
        showCancelButton: true,
        confirmButtonText: "Yes, delete it!"
    }).then(async (result) => {
        if (!result.isConfirmed) return;

        try {
            const response = await fetch(`/Admin/Installment/Delete/${id}`, {
                method: "POST",
                headers: { "Content-Type": "application/x-www-form-urlencoded" },
                body: `__RequestVerificationToken=${encodeURIComponent(token)}`
            });

            if (!response.ok) throw new Error("Delete failed.");

            document.getElementById(`installment-row-${id}`)?.remove();

            const tableBody = document.querySelector("table tbody");
            if (tableBody && !tableBody.querySelector('[id^="installment-row-"]')) {
                tableBody.innerHTML = `
                    <tr id="installment-empty-row">
                        <td colspan="4" class="text-center text-muted py-4">
                            No installment content found.
                        </td>
                    </tr>`;
            }

            Swal.fire({
                title: "Deleted!",
                text: "Installment content has been deleted.",
                icon: "success",
                timer: 900,
                showConfirmButton: false
            });
        } catch {
            Swal.fire({
                title: "Error",
                text: "Delete failed.",
                icon: "error"
            });
        }
    });
});

// Sidebar
document.addEventListener("DOMContentLoaded", function () {
    const sidebarToggle = document.getElementById("sidebarToggle");
    const closeSidebar = document.getElementById("closeSidebar");
    const sidebarOverlay = document.getElementById("sidebarOverlay");
    const body = document.body;

    if (sidebarToggle) {
        sidebarToggle.addEventListener("click", function (e) {
            e.preventDefault();

            if (window.innerWidth <= 992) {
                body.classList.toggle("sidebar-open");
            } else {
                body.classList.toggle("sidebar-collapsed");
            }
        });
    }

    if (closeSidebar) {
        closeSidebar.addEventListener("click", function () {
            body.classList.remove("sidebar-open");
        });
    }

    if (sidebarOverlay) {
        sidebarOverlay.addEventListener("click", function () {
            body.classList.remove("sidebar-open");
        });
    }
});

// User Role Toggle
document.addEventListener("click", function (e) {
    const btn = e.target.closest(".js-user-role-toggle");
    if (!btn) return;

    const id = btn.dataset.id;
    const token = document.querySelector('input[name="__RequestVerificationToken"]')?.value ?? "";

    Swal.fire({
        title: "Change role?",
        text: "The role of the user will change.",
        icon: "question",
        showCancelButton: true,
        confirmButtonText: "Yes"
    }).then(async (result) => {
        if (!result.isConfirmed) return;

        try {
            const response = await fetch(`/Admin/Users/ChangeRole?id=${id}`, {
                method: "POST",
                headers: { "Content-Type": "application/x-www-form-urlencoded" },
                body: `__RequestVerificationToken=${encodeURIComponent(token)}`
            });

            if (!response.ok) {
                const message = await response.text();
                throw new Error(message || "Role change failed.");
            }

            Swal.fire({
                title: "Updated!",
                text: "User role changed successfully.",
                icon: "success",
                timer: 900,
                showConfirmButton: false
            }).then(() => {
                location.reload();
            });
        } catch (err) {
            Swal.fire({
                title: "Error",
                text: err.message || "Role change failed.",
                icon: "error"
            });
        }
    });
});

// User Delete
document.addEventListener("click", function (e) {
    const btn = e.target.closest(".js-user-delete");
    if (!btn) return;

    const id = btn.dataset.id;
    const token = document.querySelector('input[name="__RequestVerificationToken"]')?.value ?? "";

    Swal.fire({
        title: "Delete user?",
        text: "This action cannot be undone.",
        icon: "warning",
        showCancelButton: true,
        confirmButtonText: "Yes, delete it!"
    }).then(async (result) => {
        if (!result.isConfirmed) return;

        try {
            const response = await fetch(`/Admin/Users/Delete?id=${id}`, {
                method: "POST",
                headers: { "Content-Type": "application/x-www-form-urlencoded" },
                body: `__RequestVerificationToken=${encodeURIComponent(token)}`
            });

            if (!response.ok) {
                const message = await response.text();
                throw new Error(message || "Delete failed.");
            }

            document.getElementById(`user-row-${id}`)?.remove();

            Swal.fire({
                title: "Deleted!",
                text: "User has been deleted.",
                icon: "success",
                timer: 900,
                showConfirmButton: false
            });
        } catch (err) {
            Swal.fire({
                title: "Error",
                text: err.message || "Delete failed.",
                icon: "error"
            });
        }
    });
});

// Category Delete
document.addEventListener("click", function (e) {
    const btn = e.target.closest(".js-category-delete");
    if (!btn) return;

    const id = btn.dataset.id;
    const token = document.querySelector('input[name="__RequestVerificationToken"]')?.value ?? "";

    Swal.fire({
        title: "Delete category?",
        text: "This action cannot be undone.",
        icon: "warning",
        showCancelButton: true,
        confirmButtonText: "Yes, delete it!"
    }).then(async (result) => {
        if (!result.isConfirmed) return;

        try {
            const response = await fetch(`/Admin/Category/Delete/${id}`, {
                method: "POST",
                headers: {
                    "Content-Type": "application/x-www-form-urlencoded"
                },
                body: `__RequestVerificationToken=${encodeURIComponent(token)}`
            });

            if (!response.ok) {
                const message = await response.text();
                throw new Error(message || "Delete failed.");
            }

            document.getElementById(`category-row-${id}`)?.remove();

            const tbody = document.querySelector("table tbody");
            if (tbody && !tbody.querySelector('[id^="category-row-"]')) {
                tbody.innerHTML = `
                    <tr id="category-empty-row">
                        <td colspan="5" class="text-center text-muted py-4">No categories found.</td>
                    </tr>`;
            }

            Swal.fire({
                title: "Deleted!",
                text: "Category has been deleted.",
                icon: "success",
                timer: 900,
                showConfirmButton: false
            });
        } catch (err) {
            Swal.fire({
                title: "Error",
                text: err.message || "Delete failed.",
                icon: "error"
            });
        }
    });
});

// SubCategory Delete
document.addEventListener("click", function (e) {
    const btn = e.target.closest(".js-subcategory-delete");
    if (!btn) return;

    const id = btn.dataset.id;
    const token = document.querySelector('input[name="__RequestVerificationToken"]')?.value ?? "";

    Swal.fire({
        title: "Delete subcategory?",
        text: "This action cannot be undone.",
        icon: "warning",
        showCancelButton: true,
        confirmButtonText: "Yes, delete it!"
    }).then(async (result) => {
        if (!result.isConfirmed) return;

        try {
            const response = await fetch(`/Admin/SubCategory/Delete/${id}`, {
                method: "POST",
                headers: {
                    "Content-Type": "application/x-www-form-urlencoded"
                },
                body: `__RequestVerificationToken=${encodeURIComponent(token)}`
            });

            if (!response.ok) {
                const message = await response.text();
                throw new Error(message || "Delete failed.");
            }

            document.getElementById(`subcategory-row-${id}`)?.remove();

            const tbody = document.querySelector("table tbody");
            if (tbody && !tbody.querySelector('[id^="subcategory-row-"]')) {
                tbody.innerHTML = `
                    <tr id="subcategory-empty-row">
                        <td colspan="6" class="text-center text-muted py-4">No subcategories found.</td>
                    </tr>`;
            }

            Swal.fire({
                title: "Deleted!",
                text: "SubCategory has been deleted.",
                icon: "success",
                timer: 900,
                showConfirmButton: false
            });
        } catch (err) {
            Swal.fire({
                title: "Error",
                text: err.message || "Delete failed.",
                icon: "error"
            });
        }
    });
});

// Product Delete
document.addEventListener("click", function (e) {
    const btn = e.target.closest(".js-product-delete");
    if (!btn) return;

    const id = btn.dataset.id;
    const token = document.querySelector('input[name="__RequestVerificationToken"]')?.value ?? "";

    Swal.fire({
        title: "Delete product?",
        text: "This action cannot be undone.",
        icon: "warning",
        showCancelButton: true,
        confirmButtonText: "Yes, delete it!"
    }).then(async (result) => {
        if (!result.isConfirmed) return;

        try {
            const response = await fetch(`/Admin/Product/Delete/${id}`, {
                method: "POST",
                headers: {
                    "Content-Type": "application/x-www-form-urlencoded"
                },
                body: `__RequestVerificationToken=${encodeURIComponent(token)}`
            });

            if (!response.ok) {
                const message = await response.text();
                throw new Error(message || "Delete failed.");
            }

            document.getElementById(`product-row-${id}`)?.remove();

            const tbody = document.querySelector("table tbody");
            if (tbody && !tbody.querySelector('[id^="product-row-"]')) {
                tbody.innerHTML = `
                    <tr id="product-empty-row">
                        <td colspan="8" class="text-center text-muted py-4">No products found.</td>
                    </tr>`;
            }

            Swal.fire({
                title: "Deleted!",
                text: "Product has been deleted.",
                icon: "success",
                timer: 900,
                showConfirmButton: false
            });
        } catch (err) {
            Swal.fire({
                title: "Error",
                text: err.message || "Delete failed.",
                icon: "error"
            });
        }
    });
});

// Product Additional Image Delete
document.addEventListener("click", function (e) {
    const btn = e.target.closest(".js-product-image-delete");
    if (!btn) return;

    const id = btn.dataset.id;
    const token = document.querySelector('input[name="__RequestVerificationToken"]')?.value ?? "";

    Swal.fire({
        title: "Delete image?",
        text: "This image will be permanently deleted.",
        icon: "warning",
        showCancelButton: true,
        confirmButtonText: "Yes, delete it!"
    }).then(async (result) => {
        if (!result.isConfirmed) return;

        try {
            const response = await fetch(`/Admin/Product/DeleteImage/${id}`, {
                method: "POST",
                headers: {
                    "Content-Type": "application/x-www-form-urlencoded"
                },
                body: `__RequestVerificationToken=${encodeURIComponent(token)}`
            });

            if (!response.ok) {
                const message = await response.text();
                throw new Error(message || "Delete failed.");
            }

            document.getElementById(`product-image-box-${id}`)?.remove();

            Swal.fire({
                title: "Deleted!",
                text: "Image has been deleted.",
                icon: "success",
                timer: 900,
                showConfirmButton: false
            });
        } catch (err) {
            Swal.fire({
                title: "Error",
                text: err.message || "Delete failed.",
                icon: "error"
            });
        }
    });
});

// Subscriber Delete
document.addEventListener("click", function (e) {
    const btn = e.target.closest(".js-subscriber-delete");
    if (!btn) return;

    const id = btn.dataset.id;
    const token = document.querySelector('input[name="__RequestVerificationToken"]')?.value ?? "";

    Swal.fire({
        title: "Delete subscriber?",
        text: "This action cannot be undone.",
        icon: "warning",
        showCancelButton: true,
        confirmButtonText: "Yes, delete it!"
    }).then(async (result) => {
        if (!result.isConfirmed) return;

        try {
            const response = await fetch(`/Admin/Subscriber/Delete/${id}`, {
                method: "POST",
                headers: {
                    "Content-Type": "application/x-www-form-urlencoded"
                },
                body: `__RequestVerificationToken=${encodeURIComponent(token)}`
            });

            if (!response.ok) throw new Error("Delete failed.");

            document.getElementById(`subscriber-row-${id}`)?.remove();

            const tbody = document.querySelector("table tbody");
            if (tbody && !tbody.querySelector('[id^="subscriber-row-"]')) {
                tbody.innerHTML = `
                    <tr id="subscriber-empty-row">
                        <td colspan="3" class="text-center text-muted py-4">No subscribers found.</td>
                    </tr>
                `;
            }

            Swal.fire({
                title: "Deleted!",
                text: "Subscriber has been deleted.",
                icon: "success",
                timer: 900,
                showConfirmButton: false
            });
        } catch {
            Swal.fire({
                title: "Error",
                text: "Delete failed.",
                icon: "error"
            });
        }
    });
});