"use strict";

document.addEventListener("DOMContentLoaded", function () {
    const partnerModal = document.getElementById("partnerModal");

    if (partnerModal) {
        partnerModal.addEventListener("show.bs.modal", function (event) {
            const button = event.relatedTarget;
            const logoSrc = button.getAttribute("data-logo");
            const title = button.getAttribute("data-title");
            const desc = button.getAttribute("data-desc");
            const details = button.getAttribute("data-details") ?? "";

            const modalLogo = partnerModal.querySelector("#modalPartnerLogo");
            const modalTitle = partnerModal.querySelector("#modalPartnerTitle");
            const modalDesc = partnerModal.querySelector("#modalPartnerDesc");
            const modalDetails = partnerModal.querySelector("#modalPartnerDetails");

            modalLogo.src = logoSrc;
            modalTitle.textContent = title;
            modalDesc.textContent = desc;
            modalDetails.innerHTML = details.replace(/\n/g, "<br>");
        });
    }
});